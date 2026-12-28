namespace BossMod.RealmReborn.Extreme.Ex3Titan;

abstract class Geocrush(BossModule module, float radius) : Components.CastCounter(module, (uint)AID.Geocrush)
{
    private readonly float _radius = radius;
    private const float _ringWidth = 2f;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (!actor.Position.InCircle(Arena.Center, _radius))
        {
            hints.Add("중앙에 더 가까이 이동하세요!");
        }
        else if (actor.Position.InCircle(Arena.Center, _radius - _ringWidth))
        {
            hints.Add("가장자리에 더 가까이 이동하세요!");
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        hints.AddForbiddenZone(new SDInvertedDonut(Arena.Center, _radius - _ringWidth, _radius));
        hints.AddPredictedDamage(Raid.WithSlot(false, true, true).Mask(), default);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        Arena.ZoneDonut(Arena.Center, _radius, 25f, Colors.AOE);
        Arena.ZoneDonut(Arena.Center, _radius - _ringWidth, _radius, Colors.SafeFromAOE);
    }
}

sealed class Geocrush1(BossModule module) : Geocrush(module, Radius)
{
    public const float Radius = 15f;
}

sealed class Geocrush2(BossModule module) : Geocrush(module, Radius)
{
    public const float Radius = 12f;
}
