using AmongUs.GameOptions;
using DeathNoteMod.DeathNote;
using DeathNoteMod.Roles;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace DeathNoteMod.Buttons;

/// <summary>
/// Kira's replacement for the kill button. Click to open the Death Note, click again to put it away.
/// The cooldown (same as the lobby's Kill Cooldown) only starts after Kira writes a guess.
/// </summary>
public sealed class DeathNoteButton : CustomActionButton
{
    public override string Name => "Death Note";

    public override float Cooldown =>
        GameOptionsManager.Instance.CurrentGameOptions.GetFloat(FloatOptionNames.KillCooldown);

    // Like vanilla, the first kill is available 10 seconds into the game.
    public override float InitialCooldown => 10f;

    public override LoadableAsset<Sprite> Sprite => DeathNoteAssets.DeathNoteButton;

    public override ButtonLocation Location => ButtonLocation.BottomRight;

    // The game's own Kill key (Q by default, follows the player's key settings).
    public override BaseKeybind? Keybind => VanillaKeybinding<KillButton>.Instance;

    public override bool Enabled(RoleBehaviour? role) => role is KiraRole;

    public override bool CanUse()
    {
        var me = PlayerControl.LocalPlayer;
        if (me == null || me.Data == null || me.Data.IsDead || me.inVent)
        {
            return false;
        }

        return DeathNoteState.IsOpen || base.CanUse();
    }

    public override void ClickHandler()
    {
        DnLog.Info($"Death Note clicked (open={DeathNoteState.IsOpen}, timer={Timer:0.0}, canUse={CanUse()}).");
        if (DeathNoteState.IsOpen)
        {
            DeathNoteState.Close();
            return;
        }

        if (!CanClick())
        {
            return;
        }

        OnClick();
    }

    protected override void OnClick()
    {
        DeathNoteState.Open();
    }
}
