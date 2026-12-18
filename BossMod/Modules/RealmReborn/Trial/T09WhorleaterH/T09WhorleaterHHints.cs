namespace BossMod.RealmReborn.Trial.T09WhorleaterH;

class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(Actor actor, GlobalHints hints)
    {
        var converters = Module.Enemies((uint)OID.Converter);
        var converter = converters.Count != 0 ? converters[0] : null;
        if (converter != null && converter.IsTargetable)
        {
            hints.Add($"{converter.Name}를 작동시키세요. 실패하면 전멸합니다!");
        }

        var wavetooth = Module.Enemies((uint)OID.WavetoothSahagin);
        var countW = wavetooth.Count;
        for (var i = 0; i < countW; ++i)
        {
            var w = wavetooth[i];
            if (w.IsTargetable && !w.IsDead)
            {
                hints.Add("사하긴을 처치하지 않으면 통제력을 잃습니다!");
                break;
            }
        }

        var spumes = Module.Enemies((uint)OID.Spume);
        var countS = spumes.Count;
        for (var i = 0; i < countS; ++i)
        {
            var s = spumes[i];
            if (s.IsTargetable && !s.IsDead)
            {
                hints.Add("기포를 파괴하세요!");
                return;
            }
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var tails = Module.Enemies((uint)OID.Tail);
        var tail = tails.Count != 0 ? tails[0] : null;
        // the tail's Mantle reflects magic, the head's Veil reflects physical ranged attacks
        // SID 2124 = Bluemage Tank Mimikry
        if (tail != null && tail.FindStatus((uint)SID.Invincibility) == null && tail.FindStatus((uint)SID.MantleOfTheWhorl) != null
            && (actor.Class.GetClassCategory() is ClassCategory.Caster or ClassCategory.Healer || actor.Class is Class.BLU && actor.FindStatus(2124u) == null) && actor.TargetID == tail.InstanceID)
        {
            hints.Add("머리를 공격하세요! 꼬리를 공격하면 피해가 반사됩니다.");
        }
        else if (actor.Class.GetClassCategory() is ClassCategory.PhysRanged && actor.TargetID == Module.PrimaryActor.InstanceID && Module.PrimaryActor.FindStatus((uint)SID.VeilOfTheWhorl) != null)
        {
            hints.Add("꼬리를 공격하세요! 머리를 공격하면 피해가 반사됩니다.");
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var converters = Module.Enemies((uint)OID.Converter);
        var converter = converters.Count != 0 ? converters[0] : null;
        if (converter != null && converter.IsTargetable)
        {
            Arena.ZoneCircleOutline(converter.Position, 1.4f, Colors.Safe);
        }
    }
}
