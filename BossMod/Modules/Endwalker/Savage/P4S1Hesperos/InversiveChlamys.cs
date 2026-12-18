namespace BossMod.Endwalker.Savage.P4S1Hesperos;

// state related to inversive chlamys mechanic (tethers)
// note that forbidden targets are selected either from bloodrake tethers (first instance of mechanic) or from tower types (second instance of mechanic)
sealed class InversiveChlamys(BossModule module) : BossComponent(module)
{
    private bool _assigned;
    private BitMask _tetherForbidden;
    private BitMask _tetherTargets;
    private BitMask _tetherInAOE;

    private const float _aoeRange = 5f;

    public bool TethersActive => _tetherTargets.Any();

    public override void Update()
    {
        if (!_assigned)
        {
            var coils = Module.FindComponent<BeloneCoils>();
            if (coils == null)
            {
                // assign from bloodrake tethers
                _tetherForbidden = Raid.WithSlot(false, true, true).Tethered(TetherID.Bloodrake).Mask();
                _assigned = true;
            }
            else if (coils.ActiveSoakers != BeloneCoils.Soaker.Unknown)
            {
                // assign from coils (note that it happens with some delay)
                _tetherForbidden = Raid.WithSlot(false, true, true).WhereActor(coils.IsValidSoaker).Mask();
                _assigned = true;
            }
        }

        _tetherTargets = _tetherInAOE = default;
        if (_tetherForbidden.None())
        {
            return;
        }

        foreach ((var i, var player) in Raid.WithSlot(false, true, true))
        {
            if (player.Tether.ID != (uint)TetherID.Chlamys)
            {
                continue;
            }

            _tetherTargets.Set(i);
            _tetherInAOE |= Raid.WithSlot(false, true, true).MaskInRadiusExcluding(player, _aoeRange);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_tetherForbidden.None())
        {
            return;
        }

        if (!_tetherForbidden[slot])
        {
            // we should be grabbing tethers
            if (_tetherTargets.None())
            {
                hints.Add("연결선: 가로막을 준비", false);
            }
            else if (!_tetherTargets[slot])
            {
                hints.Add("연결선: 가로채세요!");
            }
            else if (Raid.WithoutSlot(false, true, true).AnyInRadiusExcluding(actor, _aoeRange))
            {
                hints.Add("연결선: 다른 대상에게서 떨어지세요!");
            }
            else
            {
                hints.Add("연결선: 완료", false);
            }
        }
        else
        {
            // we should be passing tethers
            if (_tetherTargets.None())
            {
                hints.Add("연결선: 넘길 준비", false);
            }
            else if (_tetherTargets[slot])
            {
                hints.Add("연결선: 넘기세요!");
            }
            else if (_tetherInAOE[slot])
            {
                hints.Add("연결선: 장판에서 벗어나세요!");
            }
            else
            {
                hints.Add("연결선: 피하세요", false);
            }
        }
    }

    public override void AddGlobalHints(Actor actor, GlobalHints hints)
    {
        var forbidden = _tetherForbidden.Any() ? Raid[_tetherForbidden.LowestSetBit()] : null;
        if (forbidden != null)
        {
            hints.Add($"Intercept: {(forbidden.Role is Role.Tank or Role.Healer ? "딜러" : "탱커/힐러")}");
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_tetherTargets.None())
        {
            return;
        }

        var failingPlayers = _tetherForbidden & _tetherTargets;
        foreach ((var i, var player) in Raid.WithSlot(false, true, true))
        {
            var failing = failingPlayers[i];
            var inAOE = _tetherInAOE[i];
            Arena.Actor(player, failing ? Colors.Danger : (inAOE ? Colors.PlayerInteresting : Colors.PlayerGeneric), drawWorld: failing || inAOE ? true : null);

            if (player.Tether.ID == (uint)TetherID.Chlamys)
            {
                Arena.AddLine(player.Position, Module.PrimaryActor.Position, failing ? Colors.Danger : Colors.Safe);
                Arena.ZoneCircleOutline(player.Position, _aoeRange, Colors.Danger);
            }
        }
    }
}
