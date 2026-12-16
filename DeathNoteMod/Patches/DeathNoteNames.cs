using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Reactor.Localization;
using Reactor.Utilities;

namespace DeathNoteMod.Patches;

/// <summary>
/// Swaps the game's wording everywhere it shows text:
/// "Impostor" becomes "Kira" and "Crewmate" becomes "Innocent"
/// (ejections, intro, win screen, settings, role names, and so on).
/// </summary>
public sealed class DeathNoteNames : LocalizationProvider
{
    // Order matters: longer phrases first, so "was not The Impostor" reads "was not Kira".
    private static readonly (string From, string To)[] Swaps =
    {
        ("The Impostors", "the Kiras"),
        ("the Impostors", "the Kiras"),
        ("The Impostor", "Kira"),
        ("the Impostor", "Kira"),
        ("An Impostor", "Kira"),
        ("an Impostor", "Kira"),
        ("IMPOSTORS", "KIRAS"),
        ("IMPOSTOR", "KIRA"),
        ("Impostors", "Kiras"),
        ("Impostor", "Kira"),
        ("impostors", "Kiras"),
        ("impostor", "Kira"),
        ("CREWMATES", "INNOCENTS"),
        ("CREWMATE", "INNOCENT"),
        ("Crewmates", "Innocents"),
        ("Crewmate", "Innocent"),
        ("crewmates", "innocents"),
        ("crewmate", "innocent"),
    };

    [ThreadStatic]
    private static bool _busy;

    public override int Priority => ReactorPriority.High;

    public override bool TryGetText(StringNames stringName, out string? result)
    {
        result = null;
        if (_busy || !TranslationController.InstanceExists)
        {
            return false;
        }

        try
        {
            _busy = true;
            var original = TranslationController.Instance.GetString(stringName);
            return TrySwap(original, out result);
        }
        catch
        {
            return false;
        }
        finally
        {
            _busy = false;
        }
    }

    public override bool TryGetTextFormatted(StringNames stringName, Il2CppReferenceArray<Il2CppSystem.Object> parts, out string? result)
    {
        result = null;
        if (_busy || !TranslationController.InstanceExists)
        {
            return false;
        }

        try
        {
            _busy = true;
            var original = TranslationController.Instance.GetString(stringName, parts);
            return TrySwap(original, out result);
        }
        catch
        {
            return false;
        }
        finally
        {
            _busy = false;
        }
    }

    private static bool TrySwap(string? original, out string? result)
    {
        result = null;
        if (string.IsNullOrEmpty(original))
        {
            return false;
        }

        var text = original;
        foreach (var (from, to) in Swaps)
        {
            if (text.Contains(from, StringComparison.Ordinal))
            {
                text = text.Replace(from, to, StringComparison.Ordinal);
            }
        }

        if (text == original)
        {
            return false;
        }

        result = text;
        return true;
    }
}
