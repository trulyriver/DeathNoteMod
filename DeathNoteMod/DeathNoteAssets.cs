using System.Reflection;
using MiraAPI.Utilities.Assets;

namespace DeathNoteMod;

public static class DeathNoteAssets
{
    private static readonly Assembly Asm = typeof(DeathNoteAssets).Assembly;

    // Replaces the kill button for Kira.
    public static LoadableResourceAsset DeathNoteButton { get; } = new("DeathNoteMod.Resources.DeathNoteButton.png", Asm);

    // L's ability button.
    public static LoadableResourceAsset DetectButton { get; } = new("DeathNoteMod.Resources.DetectButton.png", Asm);

    // The notebook everyone sees in Kira's hands while it is open (higher pixels-per-unit = smaller in game).
    public static LoadableResourceAsset HeldNotebook { get; } = new("DeathNoteMod.Resources.DeathNoteHeld.png", Asm, 160f);

    // Plain white square (16px at 16 pixels-per-unit = exactly 1 unit), tinted for swatches and buttons.
    public static LoadableResourceAsset White { get; } = new("DeathNoteMod.Resources.White.png", Asm, 16f);

    // The open notebook that covers Kira's screen.
    public static LoadableResourceAsset NotebookPage { get; } = new("DeathNoteMod.Resources.NotebookPage.png", Asm);
}
