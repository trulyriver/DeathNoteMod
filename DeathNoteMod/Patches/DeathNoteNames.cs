using Reactor.Localization;
using Reactor.Utilities;

namespace DeathNoteMod.Patches;

/// <summary>
/// Renames the vanilla roles everywhere the game shows them:
/// Crewmate becomes Innocent, Impostor becomes Kira.
/// </summary>
public sealed class DeathNoteNames : LocalizationProvider
{
    public override int Priority => ReactorPriority.High;

    public override bool TryGetText(StringNames stringName, out string? result)
    {
        switch (stringName)
        {
            case StringNames.Crewmate:
                result = "Innocent";
                return true;
            case StringNames.Impostor:
                result = "Kira";
                return true;
            default:
                result = null;
                return false;
        }
    }
}
