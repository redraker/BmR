using Dalamud.Interface;

namespace BossMod;

[ConfigDisplay(Name = "리플레이", Order = 0)]
public sealed class ReplayManagementConfig : ConfigNode
{
    [SectionStart("녹화", icon: FontAwesomeIcon.Video)]
    [PropertyDisplay("리플레이 관리 창 표시")]
    public bool ShowUI = false;

    [PropertyDisplay("모듈이 없는 콘텐츠 진입 또는 기록 시 채팅 알림 표시")]
    public bool ImportantDutyAlert = true;

    [PropertyDisplay("임무, 필드 탐사 전투 및 야외 교전 자동 녹화")]
    public bool AutoRecord2 = true;

    [PropertyDisplay("임무 기록 재생 중 자동 녹화", depends: nameof(AutoRecord2))]
    public bool AutoARR = false;

    [PropertyDisplay("리플레이 익명화", tooltip: "끄면 리플레이에 기록 중 보이는 자신과 다른 플레이어의 이름 및 콘텐츠 ID가 포함됩니다.")]
    public bool Anonymize = false;

    [PropertyDisplay("삭제 전 보관할 최대 리플레이 수", tooltip: "0 keeps every replay.")]
    [PropertySlider(0, 1000)]
    public int MaxReplays = 0;

    [PropertyDisplay("보관할 최대 클리어 기록 수", tooltip: "0으로 설정하면 모든 클리어 기록을 보관합니다.")]
    [PropertySlider(0, 1000)]
    public int MaxClears = 0;

    [PropertyDisplay("보관할 최대 오류 기록 수", tooltip: "0으로 설정하면 모든 오류 기록을 보관합니다.")]
    [PropertySlider(0, 1000)]
    public int MaxErrors = 0;

    [PropertyDisplay("기록 로그 형식")]
    public ReplayLogFormat WorldLogFormat = ReplayLogFormat.BinaryCompressed;

    [SectionStart("업로드", icon: FontAwesomeIcon.CloudUploadAlt)]
    [PropertyDisplay("업로드 전 리플레이 익명화", tooltip: "플레이어 이름과 콘텐츠 ID를 대체한 사본을 업로드합니다. 원본 리플레이 파일은 유지됩니다.")]
    public bool AnonymizeUploads = true;

    public string ReplayFolder = "";
    public float ViewerSplit = 0.45f;
    public int ViewerLanes = 831;
}
