using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;

namespace BossMod;

// Read-only IPC. WrathCombo does not require a lease for upcoming positional hints.
sealed class WrathComboPositionalSource(IDalamudPluginInterface pluginInterface)
{
    private readonly ICallGateSubscriber<uint[]?> _getHint = pluginInterface.GetIpcSubscriber<uint[]?>("WrathCombo.GetUpcomingPositionalHint");

    public Positional GetDesiredPositional(ulong targetId)
    {
        try
        {
            return _getHint.HasFunction ? Decode(_getHint.InvokeFunc(), targetId) : Positional.Any;
        }
        catch
        {
            // The provider may be unloaded or an older WrathCombo may lack this IPC.
            return Positional.Any;
        }
    }

    internal static Positional Decode(uint[]? hint, ulong targetId)
    {
        // Wire fields: direction, action, GCDs until action, target, remaining ms,
        // current angle, and whether the player is already in the correct position.
        // Earlier predictions can change when a combo chooses its finisher based on
        // the player's current angle. Only move for the next confirmed positional.
        if (hint is not { Length: >= 7 } || hint[1] == 0 || hint[2] != 1 || targetId == 0 || hint[3] != targetId || hint[4] is 0 or > int.MaxValue)
            return Positional.Any;

        return hint[0] switch
        {
            1 => Positional.Rear,
            2 => Positional.Flank,
            _ => Positional.Any,
        };
    }
}
