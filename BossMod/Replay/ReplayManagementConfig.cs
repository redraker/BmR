using Dalamud.Interface;

namespace BossMod;

[ConfigDisplay(Name = "리플레이", Order = 0)]
public sealed class ReplayManagementConfig : ConfigNode
{
    [SectionStart("Recording", icon: FontAwesomeIcon.Video)]
    [PropertyDisplay("리플레이 관리 창 표시")]
    public bool ShowUI = false;

    [PropertyDisplay("모듈이 없는 콘텐츠 진입 또는 기록 시 채팅 알림 표시")]
    public bool ImportantDutyAlert = true;

    [PropertyDisplay("Auto record duties, field operation combat and outdoor encounters")]
    public bool AutoRecord2 = true;

    [PropertyDisplay("임무 기록 재생 중 자동 녹화", depends: nameof(AutoRecord2))]
    public bool AutoARR = false;

    [PropertyDisplay("리플레이 익명화", tooltip: "끄면 리플레이에 기록 중 보이는 자신과 다른 플레이어의 이름 및 콘텐츠 ID가 포함됩니다.")]
    public bool Anonymize = false;

    [PropertyDisplay("삭제 전 보관할 최대 리플레이 수", tooltip: "0 keeps every replay.")]
    [PropertySlider(0, 1000)]
    public int MaxReplays = 0;

    [PropertyDisplay("Maximum extracted clears to keep", tooltip: "0 keeps every clear.")]
    [PropertySlider(0, 1000)]
    public int MaxClears = 0;

    [PropertyDisplay("Maximum recordings with errors to keep", tooltip: "0 keeps every error recording.")]
    [PropertySlider(0, 1000)]
    public int MaxErrors = 0;

    [PropertyDisplay("기록 로그 형식")]
    public ReplayLogFormat WorldLogFormat = ReplayLogFormat.BinaryCompressed;

    [SectionStart("Upload", icon: FontAwesomeIcon.CloudUploadAlt)]
    [PropertyDisplay("Anonymize replays before uploading", tooltip: "Uploads a copy with player names and content IDs replaced. Your own replay file is not changed.")]
    public bool AnonymizeUploads = true;

    public string ReplayFolder = "";
    public float ViewerSplit = 0.45f;
    public int ViewerLanes = 831;
}
