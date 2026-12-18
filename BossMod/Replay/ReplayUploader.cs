using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using Lumina.Excel.Sheets;
using RebornMaterial;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;

namespace BossMod;

public sealed class ReplayUploader : IDisposable
{
    public const string ServiceUrl = "https://bmr-replay-upload.bmr-replay-uploader.workers.dev";
    public const string UploadEndpoint = ServiceUrl + "/upload";
    public const long MaxUploadBytes = 95L * 1024 * 1024;
    private const int RecentCount = 5;
    private const int InfoMaxEntries = 20000;
    private const int MaxNameLength = 150;

    private enum UploadState
    {
        Ready,
        Queued,
        Validating,
        Uploading,
        Uploaded,
        Duplicate,
        Rejected,
        Failed
    }

    private sealed class Entry(FileInfo file)
    {
        public readonly string Path = file.FullName;
        public readonly long Length = file.Length;
        public readonly DateTime LastWriteUtc = file.LastWriteTimeUtc;
        public readonly DateTime FallbackTime = file.CreationTime;
        public ReplayIndex? Index;
        public float Progress;
        private readonly Lock _lock = new();
        private UploadState _state;
        private string _message = "";

        public bool Matches(FileInfo file) => Path == file.FullName && Length == file.Length && LastWriteUtc == file.LastWriteTimeUtc;

        public void Set(UploadState state, string message = "", float progress = 0f)
        {
            lock (_lock)
            {
                _state = state;
                _message = message;
                Volatile.Write(ref Progress, progress);
            }
        }

        public (UploadState State, string Message) Snapshot()
        {
            lock (_lock)
            {
                return (_state, _message);
            }
        }
    }

    private sealed class ProgressStream(Stream inner, Entry entry) : Stream
    {
        private readonly float _invLength = inner.Length > 0 ? 1f / inner.Length : 0f;

        public override bool CanRead => true;
        public override bool CanSeek => inner.CanSeek;
        public override bool CanWrite => false;
        public override long Length => inner.Length;
        public override long Position { get => inner.Position; set => inner.Position = value; }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override int Read(byte[] buffer, int offset, int count) => Report(inner.Read(buffer, offset, count));
        public override int Read(Span<byte> buffer) => Report(inner.Read(buffer));
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => Report(await inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(false));
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

        private int Report(int read)
        {
            Volatile.Write(ref entry.Progress, inner.Position * _invLength);
            return read;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                inner.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    private static readonly ReplayManagementConfig _config = Service.Config.Get<ReplayManagementConfig>();
    private readonly Func<DirectoryInfo> _logDir;
    private readonly Func<string?> _activeRecording;
    private readonly DirectoryInfo _tempDir;
    private readonly HttpClient _http;
    private readonly CancellationTokenSource _cancel = new();
    private readonly SemaphoreSlim _uploadThrottle = new(1);
    private readonly List<Entry> _entries = [];
    private string? _scanDirectory;
    private string? _scanTarget;
    private bool _scanAll;
    private bool _scanned;
    private bool _scannedAll;

    public ReplayUploader(Func<DirectoryInfo> logDir, Func<string?> activeRecording)
    {
        _logDir = logDir;
        _activeRecording = activeRecording;
        _tempDir = new(Path.Combine(Service.PluginInterface.ConfigDirectory.FullName, "upload-temp"));
        _http = new() { Timeout = TimeSpan.FromMinutes(15) };
        _http.DefaultRequestHeaders.UserAgent.Add(new("BossModReborn", typeof(ReplayUploader).Assembly.GetName().Version?.ToString() ?? "0"));
        try
        {
            if (_tempDir.Exists)
            {
                foreach (var f in _tempDir.EnumerateFiles("*.log"))
                {
                    f.Delete();
                }
            }
        }
        catch (Exception ex)
        {
            Service.Log($"[ReplayUploader] Failed to clean temporary files: {ex.Message}");
        }
    }

    public void Dispose()
    {
        _cancel.Cancel();
        _http.Dispose();
        _uploadThrottle.Dispose();
        _scanCancel?.Dispose();
        _cancel.Dispose();
    }

    public void Draw()
    {
        ApplyDelete();
        Refresh();

        M3Text.Draw("개발 지원을 위해 절, 최신 고난도, 미지원 콘텐츠 또는 모듈 오류의 녹화 기록을 제출할 수 있습니다. 업로드 버튼을 누르면 각 리플레이를 검사한 뒤 전송합니다.", M3TextStyle.Muted, wrap: true);
        if (_config.AnonymizeUploads)
        {
            M3Text.Draw("업로드 사본은 플레이어 이름과 콘텐츠 ID를 대체하고 원시 네트워크 패킷 및 사용자 마커를 제거합니다. 원본 파일은 유지됩니다. BMR 모듈 개발자가 업로드 기록을 다운로드할 수 있습니다.", M3TextStyle.Muted, wrap: true);
        }
        else
        {
            M3Text.Draw("익명화하지 않은 업로드에는 플레이어 이름이 포함됩니다. 프로젝트 관리자만 열람할 수 있습니다.", M3TextStyle.Warning, wrap: true);
        }

        var flow = new M3Flow();
        for (var i = 0; i < Sections.Length; ++i)
        {
            flow.Next(M3Widgets.ChipWidth(Sections[i]));
            if (M3Widgets.Chip($"##section{i}", Sections[i], _section == i))
            {
                _section = i;
                Rebuild();
            }
        }
        var needsAll = _section != 0;
        var scanning = _scan != null && (_scanAll || !needsAll);
        var scanned = needsAll ? _scannedAll : _scanned;
        if (scanning)
        {
            var stopping = _scanCancel is not { IsCancellationRequested: false };
            if (M3Widgets.Button("##scan", stopping ? "중지 중…" : "검색 중지", M3ButtonStyle.Tonal, FontAwesomeIcon.Stop, enabled: !stopping,
                tooltip: "검색을 중지합니다. 이미 발견한 기록은 목록에 남습니다."))
            {
                StopScan();
            }
        }
        else if (M3Widgets.Button("##scan", scanned ? "다시 검색" : "검색", M3ButtonStyle.Tonal, FontAwesomeIcon.Search,
            tooltip: needsAll ? "전체 기록 폴더를 검색합니다. 기록이 많으면 시간이 걸릴 수 있습니다." : "최근 녹화 기록을 검색합니다."))
        {
            RequestScan(needsAll);
        }
        if (_indexing && (_scanAll || !needsAll))
            M3Text.Draw("이전 녹화 기록 정리 중…", M3TextStyle.Muted);
        if (!scanned && !scanning)
        {
            M3Text.Draw("녹화 기록을 찾으려면 검색 버튼을 누르세요.", M3TextStyle.Muted);
            return;
        }
        if (_section == 0)
        {
            foreach (var entry in _recent)
                DrawEntry(entry);
        }
        else
        {
            foreach (var (id, group) in _groups)
            {
                var title = DutyName(id, group[0].Index!.Summary!.Zone);
                var collapsed = _collapsed.Contains(id);
                if (M3Widgets.Button($"##group{id}", $"{title} ({Math.Min(10, group.Count)})", M3ButtonStyle.Text, collapsed ? FontAwesomeIcon.ChevronRight : FontAwesomeIcon.ChevronDown))
                {
                    if (!_collapsed.Remove(id))
                        _collapsed.Add(id);
                }
                if (!collapsed)
                    for (var i = 0; i < Math.Min(10, group.Count); ++i)
                        DrawEntry(group[i]);
            }
        }
        if (_section == 0 ? _recent.Count == 0 : _groups.Count == 0)
            M3Text.Draw(_scan != null || _indexing ? "녹화 기록 확인 중…" : "이 항목에는 녹화 기록이 없습니다.", M3TextStyle.Muted);
    }

    private void DrawEntry(Entry entry)
    {
        using var id = ImRaii.PushId(entry.Path);
        M3Widgets.Divider();
        var summary = entry.Index?.Summary;
        var loading = entry.Index == null;
        var start = summary == null ? entry.FallbackTime : new DateTime(summary.Start);
        M3Text.Draw(summary == null ? loading ? "리플레이 읽는 중…" : "읽을 수 없는 리플레이" : DutyName(summary.Duty, summary.Zone), M3TextStyle.Label);
        M3Text.Draw($"{start:yyyy-MM-dd HH:mm} · {FormatSize(entry.Length)}", M3TextStyle.Muted);
        if (summary != null)
        {
            if (summary.Fate != 0 && Service.LuminaRow<Fate>(summary.Fate) is { } fate)
                M3Text.Draw(fate.Name.ToString(), M3TextStyle.Label);
            var kind = summary.Clip ? "클리어 전투" : summary.Clear > 0 ? "클리어 · 전체 녹화" :
                summary.Wipes > 0 ? "공략 진행" : "전체 녹화";
            var duration = TimeSpan.FromTicks(summary.End - summary.Start);
            var pulls = summary.Pulls == 1 ? "1회 전투" : $"{summary.Pulls} pulls";
            M3Text.Draw($"{kind} · {duration:hh\\:mm\\:ss} · {pulls}", M3TextStyle.Muted);
            if (entry.Index?.Damaged == true)
                M3Text.Draw("손상된 녹화 기록입니다. 읽을 수 있는 부분만 전송할 수 있습니다.", M3TextStyle.Warning, wrap: true);
            if (summary.HasErrors)
            {
                M3Text.Draw($"{summary.Errors} module errors · {summary.Crashes} crashes", M3TextStyle.Warning);
                if (summary.Faults.Length > 0)
                    M3Text.Draw($"{summary.Faults[0].Module} · {summary.Faults[0].Component}", M3TextStyle.Muted);
            }
        }
        if (entry.Index?.Uploaded == true)
        {
            M3Text.Draw("이미 업로드되었습니다.", M3TextStyle.Success);
            DrawDelete(entry);
            return;
        }
        var (state, message) = entry.Snapshot();
        switch (state)
        {
            case UploadState.Queued:
                M3Text.Draw("다른 업로드가 끝나기를 기다리는 중…", M3TextStyle.Muted);
                break;
            case UploadState.Validating:
                M3Text.Draw(message, M3TextStyle.Muted);
                M3Widgets.LinearProgress(new(ContentWidth(), 4f * M3.Scale), Math.Clamp(Volatile.Read(ref entry.Progress), 0f, 1f));
                break;
            case UploadState.Uploading:
                var progress = Math.Clamp(Volatile.Read(ref entry.Progress), 0f, 1f);
                M3Text.Draw($"Uploading ({progress:P0})", M3TextStyle.Muted);
                M3Widgets.LinearProgress(new(ContentWidth(), 4f * M3.Scale), progress);
                break;
            case UploadState.Uploaded:
                M3Text.Draw(message, M3TextStyle.Success, wrap: true);
                break;
            case UploadState.Duplicate:
                M3Text.Draw("이 리플레이는 이미 업로드되었습니다.", M3TextStyle.Success);
                break;
            case UploadState.Rejected:
                M3Text.Draw(message, M3TextStyle.Error, wrap: true);
                break;
            case UploadState.Failed:
                M3Text.Draw(message, M3TextStyle.Warning, wrap: true);
                break;
        }

        if (state is UploadState.Ready or UploadState.Failed)
        {
            var reason = loading ? "리플레이 읽는 중…" : Blocked(summary);
            var canUpload = reason == null;
            if (M3Widgets.Button("##upload", state == UploadState.Failed ? "다시 시도" : "업로드", M3ButtonStyle.Tonal, FontAwesomeIcon.CloudUploadAlt, enabled: canUpload,
                tooltip: reason))
            {
                StartUpload(entry);
            }
        }
        else if (state is UploadState.Uploaded or UploadState.Duplicate)
        {
            DrawDelete(entry);
        }
    }

    private void DrawDelete(Entry entry)
    {
        if (_deleteErrors.TryGetValue(entry.Path, out var error))
            M3Text.Draw(error, M3TextStyle.Warning, wrap: true);
        if (M3Widgets.HoldButton("##delete", "로컬 사본 삭제", icon: FontAwesomeIcon.TrashAlt, enabled: !ReplayArchive.Busy(entry.Path),
            tooltip: "길게 눌러 기록 폴더에서 해당 파일을 삭제합니다. 업로드 사본은 유지됩니다."))
        {
            _pendingDelete = entry;
        }
    }

    private void ApplyDelete()
    {
        if (_pendingDelete is not { } entry)
            return;
        _pendingDelete = null;
        try
        {
            File.Delete(entry.Path);
            ReplayIndex.Forget(entry.Path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Service.Log($"[ReplayUploader] Failed to delete {entry.Path}: {ex.Message}");
            _deleteErrors[entry.Path] = "녹화 기록을 삭제할 수 없습니다. 다른 창에서 열려 있을 수 있습니다.";
            return;
        }
        _deleteErrors.Remove(entry.Path);
        _deleted.Add(entry.Path);
        _entries.Remove(entry);
        Rebuild();
    }

    private static float ContentWidth() => MathF.Max(1f, ImGui.GetContentRegionAvail().X - M3Card.RightInset);

    internal static string FormatSize(long bytes) => bytes >= 1024 * 1024 ? $"{bytes / (1024f * 1024f):f1} MB" : $"{Math.Max(1, bytes / 1024)} KB";

    private static readonly string[] Sections = ["최근", "절", "고난도", "미지원 모듈", "오류"];
    private int _section;
    private readonly Dictionary<uint, List<Entry>> _groups = [];
    private readonly HashSet<uint> _collapsed = [];
    private readonly ConcurrentDictionary<Guid, byte> _clips = new();
    private readonly List<Entry> _recent = [];
    private Task<List<Entry>>? _scan;
    private CancellationTokenSource? _scanCancel;
    private bool _indexing;
    private Entry? _pendingDelete;
    private readonly HashSet<string> _deleted = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _deleteErrors = new(StringComparer.OrdinalIgnoreCase);

    private void RequestScan(bool all)
    {
        if (_scan != null)
        {
            _scanAll |= all;
            return;
        }
        var dir = _logDir();
        var active = _activeRecording();
        _scanAll = all;
        _scanTarget = dir.FullName;
        _scanCancel?.Dispose();
        _scanCancel = CancellationTokenSource.CreateLinkedTokenSource(_cancel.Token);
        var cancel = _scanCancel.Token;
        var previous = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in _entries)
            previous[e.Path] = e;
        _scan = Task.Run(() => Scan(dir, active, previous, cancel), cancel);
    }

    private void Refresh()
    {
        var dir = _logDir().FullName;
        if (_scanDirectory != dir)
        {
            _scanDirectory = dir;
            _entries.Clear();
            _scanned = _scannedAll = _indexing = false;
            Rebuild();
        }
        if (_scan is not { IsCompleted: true })
            return;
        var valid = _scanTarget == dir && _scan.IsCompletedSuccessfully;
        if (valid)
        {
            _entries.Clear();
            foreach (var e in _scan.Result)
                if (!_deleted.Contains(e.Path))
                    _entries.Add(e);
            Rebuild();
            _scanned = true;
            _scannedAll |= _scanAll;
        }
        _scan = null;
        _indexing = valid && _scanCancel is { IsCancellationRequested: false } && (_scanAll ? _entries.Exists(e => e.Index == null) : _recent.Exists(e => e.Index == null));
        if (_indexing)
        {
            var batch = new List<Entry>(_entries);
            var cancel = _scanCancel!.Token;
            _scan = Task.Run(() => IndexBatch(batch, cancel), cancel);
        }
        else
        {
            _scanCancel?.Dispose();
            _scanCancel = null;
        }
    }

    private void StopScan() => _scanCancel?.Cancel();

    private static List<Entry> Scan(DirectoryInfo dir, string? active, Dictionary<string, Entry> previous, CancellationToken cancel)
    {
        List<Entry> entries = [];
        foreach (var folder in new[] { dir, new(Path.Combine(dir.FullName, "Clears")), new(Path.Combine(dir.FullName, "Errors")) })
        {
            try
            {
                if (!folder.Exists)
                    continue;
                foreach (var file in folder.EnumerateFiles("*.log"))
                {
                    cancel.ThrowIfCancellationRequested();
                    if (ReplayIndex.Excluded(file.Name) || ReplayArchive.Busy(file.FullName) || string.Equals(file.FullName, active, StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (previous.TryGetValue(file.FullName, out var old) && old.Matches(file))
                        entries.Add(old);
                    else
                        entries.Add(new(file) { Index = ReplayIndex.Load(file) });
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Service.Log($"Unable to list replays: {ex.Message}");
            }
        }
        entries.Sort(static (a, b) => b.LastWriteUtc.CompareTo(a.LastWriteUtc));
        return entries;
    }

    private static List<Entry> IndexBatch(List<Entry> entries, CancellationToken cancel)
    {
        var budget = 3;
        for (var i = 0; i < entries.Count && budget > 0; ++i)
        {
            var e = entries[i];
            if (e.Index != null)
                continue;
            --budget;
            try
            {
                cancel.ThrowIfCancellationRequested();
                var file = new FileInfo(e.Path);
                var info = ReplayParserLog.ReadInfo(e.Path, InfoMaxEntries);
                ReplaySummary? summary = null;
                string? error = null;
                if (info != null)
                {
                    float progress = 0;
                    var replay = ReplayParserLog.Parse(e.Path, ref progress, cancel, out error);
                    if (replay.Ops.Count > 0)
                        summary = ReplaySummary.Analyze(replay, info);
                }
                cancel.ThrowIfCancellationRequested();
                file.Refresh();
                if (file.Exists && e.Matches(file))
                    entries[i] = new(file) { Index = ReplayIndex.Save(file, summary, false, error != null) };
                else
                    entries.RemoveAt(i--);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Service.Log($"Replay indexing failed: {ex.Message}");
                entries.RemoveAt(i--);
            }
        }
        return entries;
    }

    private void Rebuild()
    {
        _recent.Clear();
        _groups.Clear();
        _clips.Clear();
        foreach (var e in _entries)
            if (e.Index?.Summary is { Clip: true } clip)
                _clips[clip.Session] = 1;
        foreach (var e in _entries)
        {
            var summary = e.Index?.Summary;
            if (summary is { Converted: true })
                continue;
            if (summary?.Clip != true && _recent.Count < RecentCount)
                _recent.Add(e);
            if (summary == null || _section == 0 || summary.Mixed)
                continue;
            var duty = ReplayDuty.Get(summary.Duty).ForFate(summary.Fate);
            if (!(_section switch { 1 => duty.Ultimate, 2 => duty.HighEnd, 3 => duty.Missing, 4 => summary.HasErrors, _ => false }))
                continue;
            if (Redundant(summary))
                continue;
            if (!_groups.TryGetValue(summary.Duty, out var list))
                _groups[summary.Duty] = list = [];
            list.Add(e);
        }
        foreach (var group in _groups.Values)
            group.Sort(static (a, b) =>
            {
                var order = Priority(b).CompareTo(Priority(a));
                return order != 0 ? order : b.LastWriteUtc.CompareTo(a.LastWriteUtc);
            });

        static int Priority(Entry entry) => entry.Index?.Summary is { } summary ? summary.Clip ? 3 : summary.Clear > 0 ? 2 : 1 : 0;
    }

    private bool Redundant(ReplaySummary s) => !s.Clip && !s.HasErrors && s.Pulls <= 1 && _clips.ContainsKey(s.Session);

    private string? Blocked(ReplaySummary? s)
    {
        if (s == null)
            return "리플레이 파일을 읽을 수 없습니다.";
        if (s.Mixed || s.Converted)
            return "단일 임무의 원본 녹화 기록만 제출할 수 있습니다.";
        if (!s.HasErrors && !ReplayDuty.Get(s.Duty).ForFate(s.Fate).Eligible)
            return "절, 최신 고난도, 미완성 모듈 및 모듈 오류 기록만 제출할 수 있습니다.";
        if (Redundant(s))
            return "이 녹화에서 추출한 클리어 기록을 사용하세요.";
        return null;
    }

    internal static string DutyName(uint cfcId, uint zone)
    {
        if (cfcId != 0 && Service.LuminaRow<ContentFinderCondition>(cfcId) is { } cfc && !cfc.Name.IsEmpty)
        {
            return ModuleViewer.FixCase(cfc.Name);
        }
        if (zone != 0 && Service.LuminaRow<TerritoryType>(zone)?.PlaceName.ValueNullable is { } place && !place.Name.IsEmpty)
        {
            return ModuleViewer.FixCase(place.Name);
        }
        return zone != 0 ? $"Zone {zone}" : "알 수 없는 위치";
    }

    private void StartUpload(Entry entry)
    {
        var anonymize = _config.AnonymizeUploads;
        entry.Set(UploadState.Queued);
        var cancel = _cancel.Token;
        _ = Task.Run(async () =>
        {
            try
            {
                await _uploadThrottle.WaitAsync(cancel).ConfigureAwait(false);
            }
            catch (Exception)
            {
                return;
            }

            try
            {
                await Upload(entry, anonymize, cancel).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                entry.Set(UploadState.Failed, "업로드가 취소되었습니다.");
            }
            catch (Exception ex)
            {
                Service.Log($"[ReplayUploader] Upload of {entry.Path} failed: {ex}");
                entry.Set(UploadState.Failed, "업로드에 실패했습니다. dalamud.log에서 상세 내용을 확인하세요.");
            }
            finally
            {
                try
                {
                    _uploadThrottle.Release();
                }
                catch (ObjectDisposedException)
                {
                }
            }
        }, cancel);
    }

    private sealed record class PreparedUpload(string UploadPath, TimeSpan Duration, bool Anonymized, bool Damaged);

    private PreparedUpload? Prepare(Entry entry, bool anonymize, CancellationToken cancel)
    {
        entry.Set(UploadState.Validating, "리플레이 확인 중…");
        var file = new FileInfo(entry.Path);
        if (!file.Exists || !entry.Matches(file) || ReplayArchive.Busy(entry.Path) || ReplayIndex.Excluded(file.Name) ||
            entry.Length < 64 || ReplayParserLog.ReadInfo(entry.Path, InfoMaxEntries) is not { } info)
        {
            entry.Set(UploadState.Rejected, "녹화 기록이 없거나 변경되었습니다. 목록을 새로 고치세요.");
            return null;
        }
        var replay = ReplayParserLog.Parse(entry.Path, ref entry.Progress, cancel, out var parseError);
        cancel.ThrowIfCancellationRequested();
        if (replay.Ops.Count == 0)
        {
            entry.Set(UploadState.Rejected, "이 리플레이에 읽을 수 있는 항목이 없습니다.");
            return null;
        }
        var summary = ReplaySummary.Analyze(replay, info);
        if (Blocked(summary) is { } reason)
        {
            entry.Set(UploadState.Rejected, reason);
            return null;
        }
        var duration = TimeSpan.FromTicks(summary.End - summary.Start);
        entry.Set(UploadState.Validating, anonymize ? "익명화 사본 생성 중…" : "리플레이 준비 중…", 0.5f);
        try
        {
            return new(Reencode(replay, _tempDir, anonymize, summary), duration, anonymize, parseError != null);
        }
        catch (Exception ex)
        {
            Service.Log($"[ReplayUploader] Converting {entry.Path} for upload failed: {ex}");
            entry.Set(UploadState.Rejected, "The replay could not be prepared for upload. Check dalamud.log for details.");
            return null;
        }
    }

    private async Task Upload(Entry entry, bool anonymize, CancellationToken cancel)
    {
        var prepared = Prepare(entry, anonymize, cancel);
        if (prepared == null)
        {
            return;
        }

        var uploadPath = prepared.UploadPath;
        var duration = prepared.Duration;
        var anonymized = prepared.Anonymized;
        try
        {
            var info = ReplayParserLog.ReadInfo(uploadPath, InfoMaxEntries);
            var uploadLength = new FileInfo(uploadPath).Length;
            if (info == null || ReadMagic(uploadPath) != ReplayLogFormatMagic.CompressedBinary)
            {
                entry.Set(UploadState.Rejected, "The replay could not be prepared for upload.");
                return;
            }
            if (uploadLength > MaxUploadBytes)
            {
                entry.Set(UploadState.Rejected, $"The replay is larger than {MaxUploadBytes / (1024 * 1024)} MB and can't be uploaded.");
                return;
            }

            string hash;
            using (var hashStream = new FileStream(uploadPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(hashStream, cancel).ConfigureAwait(false));
            }

            entry.Set(UploadState.Uploading);
            var file = new FileStream(uploadPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous);
            using var content = new StreamContent(new ProgressStream(file, entry), 81920);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Headers.ContentLength = uploadLength;
            using var request = new HttpRequestMessage(HttpMethod.Put, UploadEndpoint) { Content = content };
            request.Headers.Add("X-BMR-Sha256", hash);
            request.Headers.Add("X-BMR-Plugin-Version", typeof(ReplayUploader).Assembly.GetName().Version?.ToString() ?? "0");
            request.Headers.Add("X-BMR-Log-Version", info.Version.ToString(System.Globalization.CultureInfo.InvariantCulture));
            request.Headers.Add("X-BMR-Game-Version", info.GameVersion.Length > 0 ? info.GameVersion : "unknown");
            request.Headers.Add("X-BMR-CFC", info.CFCID.ToString(System.Globalization.CultureInfo.InvariantCulture));
            request.Headers.Add("X-BMR-Zone", info.Zone.ToString(System.Globalization.CultureInfo.InvariantCulture));
            request.Headers.Add("X-BMR-Start", info.Start.ToString("yyyy-MM-ddTHH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
            request.Headers.Add("X-BMR-Duration", ((int)duration.TotalSeconds).ToString(System.Globalization.CultureInfo.InvariantCulture));
            request.Headers.Add("X-BMR-Anonymized", anonymized ? "1" : "0");
            request.Headers.Add("X-BMR-Name", UploadName(entry.Path, anonymized, info));
            if (anonymized)
            {
                request.Headers.Add("X-BMR-Sanitized", "1");
            }
            request.Headers.Add("X-BMR-Damaged", prepared.Damaged ? "1" : "0");

            using var response = await _http.SendAsync(request, cancel).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancel).ConfigureAwait(false);
            if (response.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK && entry.Index is { } index)
            {
                var original = new FileInfo(entry.Path);
                if (original.Exists && entry.Matches(original))
                    ReplayIndex.Save(original, index.Summary, true, index.Damaged);
            }
            switch (response.StatusCode)
            {
                case HttpStatusCode.Created:
                    entry.Set(UploadState.Uploaded, !prepared.Damaged ? "Uploaded. Thank you!"
                        : "Uploaded the readable part of this damaged log. Thank you!");
                    break;
                case HttpStatusCode.OK:
                    entry.Set(UploadState.Duplicate);
                    break;
                case HttpStatusCode.TooManyRequests:
                    entry.Set(UploadState.Failed, "Too many uploads right now. Try again in a minute.");
                    break;
                case HttpStatusCode.RequestTimeout:
                    entry.Set(UploadState.Failed, "The upload timed out. Try again later.");
                    break;
                case >= HttpStatusCode.BadRequest and < HttpStatusCode.InternalServerError:
                    entry.Set(UploadState.Rejected, $"The server refused the replay: {ServerError(body) ?? response.ReasonPhrase ?? "unknown reason"}.");
                    break;
                default:
                    entry.Set(UploadState.Failed, $"The upload server is unavailable ({(int)response.StatusCode}). Try again later.");
                    break;
            }
        }
        catch (HttpRequestException ex)
        {
            Service.Log($"[ReplayUploader] Upload of {entry.Path} failed: {ex.Message}");
            entry.Set(UploadState.Failed, "Could not reach the upload server. Check your connection and try again.");
        }
        catch (TaskCanceledException) when (!cancel.IsCancellationRequested)
        {
            entry.Set(UploadState.Failed, "The upload timed out. Try again later.");
        }
        finally
        {
            try
            {
                File.Delete(uploadPath);
            }
            catch (Exception ex)
            {
                Service.Log($"[ReplayUploader] Failed to delete {uploadPath}: {ex.Message}");
            }
        }
    }

    private static string UploadName(string path, bool anonymized, ReplayParserLog.LogInfo info)
    {
        var raw = Path.GetFileNameWithoutExtension(path);
        if (anonymized)
        {
            var match = System.Text.RegularExpressions.Regex.Match(raw,
                @"^(.*?_[A-Z]{2,4}[0-9]{1,3})(?:_[^_]+)*?((?:_(?:U|LS|MI|NE))*_[0-9]{4}(?:_[0-9]{2}){5})",
                System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
            raw = match.Success ? match.Groups[1].Value + match.Groups[2].Value
                : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{Utils.StringToIdentifier(DutyName(info.CFCID, info.Zone))}_{info.Start:yyyy_MM_dd_HH_mm_ss}");
        }
        var chars = new char[raw.Length];
        for (var i = 0; i < raw.Length; ++i)
        {
            var c = raw[i];
            chars[i] = char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or ' ' or '.' ? c : '_';
        }
        var name = new string(chars).Trim(' ', '.');

        if (name.Length == 0)
        {
            name = "Replay";
        }
        return name.Length > MaxNameLength ? name[^MaxNameLength..] : name;
    }

    internal static FourCC ReadMagic(string path)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            Span<byte> header = stackalloc byte[4];
            return fs.Read(header) == header.Length ? new(header) : default;
        }
        catch (Exception)
        {
            return default;
        }
    }

    private static string Reencode(Replay replay, DirectoryInfo dir, bool anonymize, ReplaySummary summary)
    {
        dir.Create();
        var player = new ReplayPlayer(replay);
        player.WorldState.Frame.Timestamp = replay.Ops[0].Timestamp;
        using var recorder = new ReplayRecorder(player.WorldState, ReplayLogFormat.BinaryCompressed, false, dir, $"Upload_{Guid.NewGuid():N}", anonymize);
        if (anonymize)
        {
            using var source = File.OpenRead(replay.Path);
            recorder.SetUploadIds(BitConverter.ToUInt64(SHA256.HashData(SHA256.HashData(source))));
        }
        recorder.WriteSummary(summary);
        var flushed = false;
        foreach (var op in replay.Ops)
        {
            if (anonymize && op is NetworkState.OpServerIPC or NetworkState.OpIDScramble or NetworkState.OpLegacyIDScramble or WorldState.OpUserMarker)
            {
                continue;
            }
            player.WorldState.Execute(op);
            if (!flushed && op is WorldState.OpZoneChange)
            {
                recorder.Flush();
                flushed = true;
            }
        }
        return recorder.LogPath;
    }

    internal static string? ServerError(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.String ? error.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
