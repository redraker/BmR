namespace BossMod.Endwalker.Savage.P9SKokytos;

sealed class DualityOfDeath(BossModule module) : Components.GenericBaitAway(module, (uint)AID.DualityOfDeathFire, centerAtTarget: true)
{
    private ulong _firstFireTarget;

    private static readonly AOEShapeCircle _shape = new(6);

    private bool ClippedByAny(Actor actor)
    {
        var baits = ActiveBaits;
        for (var i = 0; i < baits.Count; ++i)
        {
            var b = baits[i];
            if (IsClippedBy(actor, ref b))
            {
                return true;
            }
        }
        return false;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (IsBaitTarget(actor))
        {
            if (Raid.WithoutSlot(false, true, true).AnyInRadiusExcluding(actor, _shape.Radius))
            {
                hints.Add("파티에서 멀리 떨어지세요!");
            }

            if (Module.PrimaryActor.TargetID == _firstFireTarget)
            {
                hints.Add(actor.InstanceID != _firstFireTarget ? "도발하세요!" : "적개심을 넘기세요!");
            }
        }
        else if (ClippedByAny(actor))
        {
            hints.Add("탱커들에게서 떨어지세요!");
        }
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.DualityOfDeath)
        {
            CurrentBaits.Add(new(Module.PrimaryActor, actor, _shape));
            _firstFireTarget = Module.PrimaryActor.TargetID;
        }
    }
}
