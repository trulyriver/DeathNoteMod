using DeathNoteMod.Roles;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace DeathNoteMod.Buttons;

/// <summary>
/// L's Detect: once per round, reveal the role of the closest living player who isn't in a vent.
/// Recharges after every meeting.
/// </summary>
public sealed class DetectButton : CustomActionButton<PlayerControl>
{
    public override string Name => "Detect";

    // L must wait this long after each meeting (and at the start of the game) before Detecting.
    // Detect is still limited to one use per round.
    public const float WaitSeconds = 25f;

    public override float Cooldown => WaitSeconds;

    public override float InitialCooldown => WaitSeconds;

    public override int MaxUses => 1;

    public override ButtonUsesMode UsesMode => ButtonUsesMode.PerRound;

    public override LoadableAsset<Sprite> Sprite => DeathNoteAssets.DetectButton;

    public override ButtonLocation Location => ButtonLocation.BottomRight;

    // The game's own role-ability key (F by default, follows the player's key settings).
    public override BaseKeybind? Keybind => VanillaKeybinding<AbilityButton>.Instance;

    public override bool Enabled(RoleBehaviour? role) => role is LRole;

    public override PlayerControl? GetTarget()
    {
        // Closest living player in range. Dead players and players inside vents can't be detected.
        return PlayerControl.LocalPlayer.GetClosestPlayer(
            includeImpostors: true,
            distance: Distance,
            predicate: p => !p.inVent);
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        return target != null && target.Data != null && !target.Data.IsDead && !target.Data.Disconnected && !target.inVent;
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LRole.LColor));
    }

    public override void ClickHandler()
    {
        base.ClickHandler();

        // No countdown after using it: there are no uses left until the next meeting anyway.
        // The 25 second wait only runs at the start of the game and after each meeting.
        if (UsesLeft <= 0)
        {
            SetTimer(0f);
        }
    }

    protected override void OnClick()
    {
        var target = Target;
        if (target == null || target.Data == null || target.Data.Role == null)
        {
            return;
        }

        var role = target.Data.Role;
        var roleName = role.GetRoleName();
        var roleColor = role is ICustomRole custom ? custom.RoleColor : role.TeamColor;
        var playerName = target.Data.PlayerName;

        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            $"<b>{playerName}</b> is <b><color=#{LDetections.Hex(roleColor)}>{roleName}</color></b>",
            Color.white);

        LDetections.Record(target.PlayerId, roleName, roleColor);
    }
}
