using System;
using System.Collections.Generic;
using AmongUs.GameOptions;
using DeathNoteMod.Roles;
using HarmonyLib;
using MiraAPI.Patches.Roles;
using MiraAPI.Roles;

namespace DeathNoteMod.Patches;

/// <summary>
/// Only Kira, L and Innocent exist in a Death Note game. The game's normal roles
/// (Engineer, Scientist, Detective, Tracker, Noisemaker, Shapeshifter, Phantom, Viper,
/// Guardian Angel...) are never handed out, whatever the lobby's Roles Settings say.
/// </summary>
[HarmonyPatch]
public static class OnlyDeathNoteRoles
{
    /// <summary>Role selection skips every role that isn't one of ours.</summary>
    [HarmonyPostfix]
    [HarmonyPatch(typeof(CustomRoleUtils), nameof(CustomRoleUtils.CanSpawnOnCurrentMode))]
    public static void OnlyCustomRolesSpawn(RoleBehaviour role, ref bool __result)
    {
        // The game's own roles all have a built-in RoleTypes value; modded roles (Kira, L) don't.
        // (Checking "is ICustomRole" here wrongly blocked L, so go by the role's id instead.)
        if (role != null && Enum.IsDefined(typeof(RoleTypes), role.Role))
        {
            __result = false;
        }
    }

    /// <summary>Any Kira slot left over is filled with Kira (never the plain Impostor).</summary>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(SelectRolesPatch), nameof(SelectRolesPatch.AssignRolesForTeam))]
    public static void KiraIsTheDefaultImpostor(List<NetworkedPlayerInfo> players, RoleTeamTypes team, ref RoleTypes defaultRole)
    {
        if (team == RoleTeamTypes.Impostor)
        {
            defaultRole = (RoleTypes)RoleId.Get<KiraRole>();
        }
    }

    /// <summary>Dead players become plain ghosts (no Guardian Angel).</summary>
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Last)]
    [HarmonyPatch(typeof(RoleManager), nameof(RoleManager.AssignRoleOnDeath))]
    public static bool PlainGhostsOnly([HarmonyArgument(0)] PlayerControl plr)
    {
        if (plr == null || plr.Data == null || !plr.Data.IsDead || plr.Data.Role == null)
        {
            return true;
        }

        // Leave any custom ghost role a modded role asks for alone.
        if (plr.Data.Role is ICustomRole custom &&
            custom.Configuration.GhostRole is not (RoleTypes.CrewmateGhost or RoleTypes.ImpostorGhost))
        {
            return true;
        }

        plr.RpcSetRole(plr.Data.Role.IsImpostor ? RoleTypes.ImpostorGhost : RoleTypes.CrewmateGhost);
        return false;
    }
}
