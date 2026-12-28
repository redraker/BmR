namespace BossMod.Endwalker.Savage.P11SThemis;

sealed class Dike(BossModule module) : Components.CastCounter(module, (uint)AID.DikeSecond)
{
    private ulong _firstPrimaryTarget;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Module.PrimaryActor.TargetID == _firstPrimaryTarget && actor.Role == Role.Tank)
        {
            hints.Add(actor.InstanceID != _firstPrimaryTarget ? "도발하세요!" : "적개심을 넘기세요!");
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.DikeAOE1Primary)
        {
            _firstPrimaryTarget = spell.TargetID;
        }
    }
}
