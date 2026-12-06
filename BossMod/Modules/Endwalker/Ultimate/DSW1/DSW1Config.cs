namespace BossMod.Endwalker.Ultimate.DSW1;

[ConfigDisplay(Order = 0x200, Parent = typeof(EndwalkerConfig))]
public sealed class DSW1Config() : ConfigNode()
{
    public enum HeavensflameHints
    {
        [PropertyDisplay("안내 표시 안 함")]
        None,

        [PropertyDisplay("징 색상 일치: 원 빨강, 삼각형 초록, 십자 파랑, 사각형 보라")]
        Waymarks,

        [PropertyDisplay("LPDU 정방위/대각선: 십자 북/남, 사각형 북동/남서, 원 동/서, 삼각형 남동/북서")]
        LPDU,
    }

    [PropertyDisplay("천국의 불꽃 처리 안내")]
    public HeavensflameHints Heavensflame = HeavensflameHints.None;
}

