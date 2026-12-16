using System;
using MiraAPI.Roles;
using UnityEngine;

namespace DeathNoteMod.Roles;

/// <summary>
/// Kira replaces the Impostor. No normal kill button: kills by writing a matching color + name in the Death Note.
/// Keeps vents and sabotage.
/// </summary>
public sealed class KiraRole(IntPtr cppPtr) : ImpostorRole(cppPtr), ICustomRole
{
    public static readonly Color KiraColor = new Color32(176, 18, 32, 255);

    public string IdPart => "Kira";

    public string IdPrefix => "DeathNote.Role";

    public Color RoleColor => KiraColor;

    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    // Shown when a Kira is voted out (with "Confirm Ejects" on).
    public string? GetCustomEjectionMessage(NetworkedPlayerInfo player) => $"{player.PlayerName} was Kira.";

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = false,
        CanUseVent = true,
        CanUseSabotage = true,

        // Every Impostor slot becomes Kira. The number of Kiras is the
        // normal "# Impostors" lobby setting.
        MaxRoleCount = 3,
        DefaultRoleCount = 3,
        DefaultChance = 100,
        CanModifyChance = false,

        Icon = DeathNoteAssets.DeathNoteButton,
    };
}
