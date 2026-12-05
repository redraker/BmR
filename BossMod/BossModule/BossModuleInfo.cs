namespace BossMod;

public static class BossModuleInfo
{
    public enum Maturity
    {
        [PropertyDisplay("더미 모듈입니다. 개발 용도로만 사용합니다.")]
        Dummy,

        [PropertyDisplay("개발 중이며 기능이 불완전하거나 심각한 오류가 있을 수 있습니다.")]
        WIP,

        [PropertyDisplay("외부 기여 모듈이며 플러그인 제작자가 검증하지 않았습니다. 정상 작동할 수도 있지만 다른 모듈과 충돌하거나 일관성 문제가 있을 수 있습니다.")]
        Contributed,

        [PropertyDisplay("플러그인 제작자가 만들었거나 충분한 검증을 거친 외부 기여 모듈입니다.")]
        Verified,

        [PropertyDisplay("AI를 켠 상태에서도 잘 작동하는 것으로 검증된 모듈입니다.")]
        AISupport
    }

    public enum Expansion
    {
        RealmReborn,
        Heavensward,
        Stormblood,
        Shadowbringers,
        Endwalker,
        Dawntrail,
        Global,

        Count
    }

    public enum Category
    {
        Uncategorized,
        Dungeon,
        Trial,
        Extreme,
        Raid,
        Savage,
        Ultimate,
        Unreal,
        Alliance,
        Chaotic,
        Foray,
        VariantCriterion,
        DeepDungeon,
        FATE,
        Hunt,
        Quest,
        TreasureHunt,
        PVP,
        MaskedCarnivale,
        GoldSaucer,
        HallOfTheNovice,
        Quantum,
        CrucibleOfTheUnbroken,
        Count
    }

    public enum GroupType
    {
        None,
        CFC, // group id is ContentFinderCondition row
        MaskedCarnivale, // group id is ContentFinderCondition row
        RemovedUnreal, // group id is ContentFinderCondition row
        BaldesionArsenal, // group id is ContentFinderCondition row
        CastrumLacusLitore, // group id is ContentFinderCondition row
        TheDalriada, // group id is ContentFinderCondition row
        TheForkedTowerBlood, // group id is ContentFinderCondition row
        TheForkedTowerMagicNormal, // group id is ContentFinderCondition row
        TheForkedTowerMagicExtreme, // group id is ContentFinderCondition row
        ForayFATE, // group id is Fate row
        Quest, // group id is Quest row
        Fate, // group id is Fate row
        Hunt, // group id is HuntRank
        CriticalEngagement, // group id is ContentFinderCondition row, name id is DynamicEvent row
        BozjaDuel, // group id is ContentFinderCondition row, name id is DynamicEvent row
        EurekaNM, // group id is ContentFinderCondition row, name id is Fate row
        GoldSaucer, // group id is GoldSaucerTextData row
        CrucibleOfTheUnbroken
    }

    public enum HuntRank : uint { B, A, S, SS }

    // shorthand expansion names
    public static string ShortName(this Expansion e) => e switch
    {
        Expansion.RealmReborn => "ARR",
        Expansion.Heavensward => "HW",
        Expansion.Stormblood => "SB",
        Expansion.Shadowbringers => "ShB",
        Expansion.Endwalker => "EW",
        Expansion.Dawntrail => "DT",
        _ => e.ToString()
    };
}

// attribute that allows customizing boss module's metadata; it is optional, each field has some defaults that are fine in most cases
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModuleInfoAttribute(BossModuleInfo.Maturity maturity) : Attribute
{
    public Type? StatesType { get; set; } // default: ns.xxxStates
    public Type? ConfigType { get; set; } // default: ns.xxxConfig
    public Type? ObjectIDType { get; set; } // default: ns.OID
    public Type? ActionIDType { get; set; } // default: ns.AID
    public Type? StatusIDType { get; set; } // default: ns.SID
    public Type? TetherIDType { get; set; } // default: ns.TetherID
    public Type? IconIDType { get; set; } // default: ns.IconID
    public uint PrimaryActorOID { get; set; } // default: OID.Boss
    public BossModuleInfo.Maturity Maturity { get; } = maturity;
    public string Contributors { get; set; } = "";
    public BossModuleInfo.Expansion Expansion { get; set; } = BossModuleInfo.Expansion.Count; // default: second namespace level
    public BossModuleInfo.Category Category { get; set; } = BossModuleInfo.Category.Count; // default: third namespace level
    public BossModuleInfo.GroupType GroupType { get; set; } = BossModuleInfo.GroupType.None;
    public uint GroupID { get; set; }
    public uint NameID { get; set; } // usually BNpcName row, unless GroupType uses it differently
    public int SortOrder { get; set; } // default: first number in type name
    public int PlanLevel { get; set; } // if > 0, module supports plans for this level
}

