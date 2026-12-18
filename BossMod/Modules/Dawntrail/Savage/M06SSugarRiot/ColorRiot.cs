namespace BossMod.Dawntrail.Savage.M06SSugarRiot;

sealed class ColorRiot(BossModule module) : Components.GenericBaitAway(module, default, true, true, true, damageType: AIHints.PredictedDamageType.Tankbuster)
{
    private static readonly AOEShapeCircle circle = new(4);
    private bool? warmClose;
    private DateTime activation;
    private BitMask warmPlayers;
    private BitMask coolPlayers;

    public override void Update()
    {
        CurrentBaits.Clear();
        if (warmClose == null)
        {
            return;
        }

        var (closest, furthest) = GetTargets();
        if (closest != null)
        {
            CurrentBaits.Add(new(Module.PrimaryActor, closest, circle, activation));
        }

        if (furthest != null)
        {
            CurrentBaits.Add(new(Module.PrimaryActor, furthest, circle, activation));
        }
    }

    public override void AddGlobalHints(Actor actor, GlobalHints hints)
    {
        if (warmClose != null)
        {
            hints.Add($"근접 탱크 버스터");
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (warmClose is not bool isWarmClose)
        {
            return;
        }

        var (closest, furthest) = GetTargets();
        base.AddHints(slot, actor, hints);

        if (actor.Role != Role.Tank)
        {
            if (actor == closest)
            {
                hints.Add("보스에게서 더 멀리 이동하세요!");
                return;
            }
            if (actor == furthest)
            {
                hints.Add("보스에게 더 가까이 이동하세요!");
                return;
            }
            return;
        }

        if (!warmPlayers.Any() && !coolPlayers.Any())
        {
            hints.Add("가깝거나 멀리 장판을 유도하세요!", actor != closest && actor != furthest);
            return;
        }

        var isWarm = warmPlayers[slot];
        var isCool = coolPlayers[slot];
        var isClosest = actor == closest;
        var isFurthest = actor == furthest;

        if (closest == null || furthest == null)
        {
            return;
        }

        if (isWarm)
        {
            hints.Add(isWarmClose ? "멀리 장판을 유도하세요!" : "가까이 장판을 유도하세요!", isWarmClose ? !isFurthest : !isClosest);
        }
        else if (isCool)
        {
            hints.Add(isWarmClose ? "가까이 장판을 유도하세요!" : "멀리 장판을 유도하세요!", isWarmClose ? !isClosest : !isFurthest);
        }
        else
        {
            hints.Add("서브 탱커와 반대 거리로 이동하세요!");
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.ColorRiot1 or (uint)AID.ColorRiot2)
        {
            warmClose = spell.Action.ID == (uint)AID.ColorRiot2;
            activation = WorldState.FutureTime(7.1d);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.WarmBomb or (uint)AID.CoolBomb)
        {
            warmClose = null;
            ++NumCasts;
        }
    }

    public override void OnStatusGain(Actor actor, ref ActorStatus status)
    {
        if (status.ID == (uint)SID.CoolTint)
        {
            coolPlayers[Raid.FindSlot(actor.InstanceID)] = true;
        }
        else if (status.ID == (uint)SID.WarmTint)
        {
            warmPlayers[Raid.FindSlot(actor.InstanceID)] = true;
        }
    }

    public override void OnStatusLose(Actor actor, ref ActorStatus status)
    {
        if (status.ID == (uint)SID.CoolTint)
        {
            coolPlayers[Raid.FindSlot(actor.InstanceID)] = false;
        }
        else if (status.ID == (uint)SID.WarmTint)
        {
            warmPlayers[Raid.FindSlot(actor.InstanceID)] = false;
        }
    }

    private (Actor?, Actor?) GetTargets()
    {
        var party = Raid.WithoutSlot(false, true, true);
        var source = Module.PrimaryActor;
        var len = party.Length;

        Actor? closest = null;
        Actor? furthest = null;
        var closestDistSq = float.MaxValue;
        var furthestDistSq = float.MinValue;

        for (var j = 0; j < len; ++j)
        {
            ref readonly var player = ref party[j];

            var distSq = (player.Position - source.Position).LengthSq();

            if (distSq < closestDistSq)
            {
                closestDistSq = distSq;
                closest = player;
            }

            if (distSq > furthestDistSq)
            {
                furthestDistSq = distSq;
                furthest = player;
            }
        }
        return (closest, furthest);
    }
}
