namespace BossMod.Endwalker.Savage.P2SHippokampos;

sealed class OminousBubbling(BossModule module) : Components.CastCounter(module, (uint)AID.OminousBubblingAOE)
{
    private const float _radius = 6;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var healersInRange = Raid.WithoutSlot(false, true, true).CountInRadius(actor.Position, _radius, Role.Healer);
        if (healersInRange > 1)
        {
            hints.Add("장판 두 개에 맞습니다!");
        }
        else if (healersInRange == 0)
        {
            hints.Add("힐러와 쉐어하세요!");
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var player in Raid.WithoutSlot(false, true, true))
        {
            if (player.Role == Role.Healer)
            {
                Arena.Actor(player, Colors.Danger, drawWorld: true);
                Arena.ZoneCircleOutline(player.Position, _radius, Colors.Danger);
            }
            else
            {
                Arena.Actor(player, Colors.PlayerGeneric);
            }
        }
    }
}
