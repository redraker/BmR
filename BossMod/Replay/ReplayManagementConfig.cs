namespace BossMod;

[ConfigDisplay(Name = "리플레이", Order = 0)]
public sealed class ReplayManagementConfig : ConfigNode
{
    [PropertyDisplay("리플레이 관리 창 표시")]
    public bool ShowUI = false;

    [PropertyDisplay("모듈이 없는 콘텐츠 진입 또는 기록 시 채팅 알림 표시")]
    public bool ImportantDutyAlert = true;

    [PropertyDisplay("임무 시작·종료 또는 야외 모듈 시작·종료 시 리플레이 자동 녹화")]
    public bool AutoRecord = false;

    [PropertyDisplay("임무 기록 재생 중 자동 녹화", depends: nameof(AutoRecord))]
    public bool AutoARR = false;

    [PropertyDisplay("리플레이 익명화", tooltip: "끄면 리플레이에 기록 중 보이는 자신과 다른 플레이어의 이름 및 콘텐츠 ID가 포함됩니다.")]
    public bool Anonymize = false;

    [PropertyDisplay("삭제 전 보관할 최대 리플레이 수")]
    [PropertySlider(0, 1000)]
    public int MaxReplays = 0;

    [PropertyDisplay("서버 패킷을 리플레이에 기록 및 저장")]
    public bool RecordServerPackets = false;

    [PropertyDisplay("녹화 중 불필요한 서버 패킷 필터링 (이동, HP/MP, 소지품)", depends: nameof(RecordServerPackets))]
    public bool FilterNoisyServerPackets = false;

    [PropertyDisplay("서버 패킷을 dalamud.log에 기록")]
    public bool DumpServerPackets = false;
    [PropertyDisplay("dalamud.log 기록 시 다른 플레이어의 패킷 무시")]
    public bool DumpServerPacketsPlayerOnly = false;

    [PropertyDisplay("클라이언트 패킷을 dalamud.log에 기록")]
    public bool DumpClientPackets = false;

    [PropertyDisplay("기록 로그 형식")]
    public ReplayLogFormat WorldLogFormat = ReplayLogFormat.BinaryCompressed;
    public string ReplayFolder = "";
}
