namespace BossMod.Endwalker.Savage.P10SPandaemonium;

sealed class EntanglingWebAOE(BossModule module) : Components.SimpleAOEs(module, (uint)AID.EntanglingWebAOE, 5);

sealed class EntanglingWebHints(BossModule module) : BossComponent(module)
{
    private readonly List<Actor> _pillars = module.Enemies((uint)OID.Pillar);
    private readonly List<Actor> _targets = [];

    private const float _radius = 5;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets.Contains(actor))
        {
            var overlapCount = _targets.CountInRadius(actor.Position, _radius * 2f) - 1; // minus self
            if (overlapCount < 2 && !_pillars.AnyInRadius(actor.Position, _radius))
            {
                hints.Add("기둥 근처에 서세요!");
            }

            if (overlapCount == 0)
            {
                hints.Add("다른 거미줄과 겹치세요!");
            }
        }
        else if (_targets.AnyInRadius(actor.Position, _radius))
        {
            hints.Add("거미줄에서 벗어나세요!");
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        Arena.Actors(_pillars, Colors.Object, true);
        for (var i = 0; i < _targets.Count; ++i)
        {
            Arena.ZoneCircleOutline(_targets[i].Position, _radius, Colors.Danger);
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.EntanglingWebAOE && _targets.Count > 0)
        {
            _targets.RemoveAt(0);
        }
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.EntanglingWeb)
        {
            _targets.Add(actor);
        }
    }
}
