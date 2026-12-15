using System;
using MiraAPI.Roles;
using UnityEngine;

namespace DeathNoteMod.Roles;

/// <summary>
/// L is on the Innocent (crewmate) team. Once per round, L can Detect a nearby living player to learn their role.
/// </summary>
public sealed class LRole(IntPtr cppPtr) : CrewmateRole(cppPtr), ICustomRole
{
    public static readonly Color LColor = new Color32(150, 190, 255, 255);

    public string IdPart => "L";

    public string IdPrefix => "DeathNote.Role";

    public Color RoleColor => LColor;

    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new(this)
    {
        MaxRoleCount = 2,
        DefaultRoleCount = 1,
        DefaultChance = 100,
        Icon = DeathNoteAssets.DetectButton,
    };
}
