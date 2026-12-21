using System;
using System.Collections.Generic;
using System.Linq;
using AmongUs.GameOptions;
using DeathNoteMod.Roles;
using HarmonyLib;
using MiraAPI.Roles;

namespace DeathNoteMod.Patches;

/// <summary>
/// Safety net (runs on the host): after roles are handed out, make sure L was actually given
/// to someone when L is enabled. If not, a random Innocent becomes L. Also logs who got what.
/// </summary>
[HarmonyPatch]
public static class EnsureLAssigned
{
    private static readonly Random Rng = new();

    [HarmonyPostfix]
    [HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
    public static void AfterSelectRoles()
    {
        try
        {
            if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost)
            {
                return;
            }

            var lType = (RoleTypes)RoleId.Get<LRole>();
            var roleOptions = GameOptionsManager.Instance.CurrentGameOptions.RoleOptions;
            var wanted = roleOptions.GetNumPerGame(lType);
            var chance = roleOptions.GetChancePerGame(lType);

            var players = GameData.Instance.AllPlayers.ToArray()
                .Where(p => p != null && p.Object != null && !p.Disconnected)
                .ToList();

            DnLog.Info($"Roles handed out to {players.Count} players. L setting: {wanted} at {chance}%.");
            foreach (var p in players)
            {
                DnLog.Info($"  {p.PlayerName}: {RoleName(p.RoleType)}");
            }

            var haveL = players.Count(p => p.RoleType == lType);
            var innocents = players.Where(p => p.RoleType == RoleTypes.Crewmate).ToList();

            for (var i = haveL; i < wanted && innocents.Count > 0; i++)
            {
                if (chance < 100 && Rng.Next(100) >= chance)
                {
                    continue;
                }

                var pick = innocents[Rng.Next(innocents.Count)];
                innocents.Remove(pick);
                pick.Object.RpcSetRole(lType, true); // true = allowed to replace the role already given
                DnLog.Info($"No L was assigned, so {pick.PlayerName} is now L.");
            }
        }
        catch (Exception e)
        {
            DnLog.Error("L safety check failed: " + e);
        }
    }

    private static string RoleName(RoleTypes type)
    {
        if (type == (RoleTypes)RoleId.Get<LRole>())
        {
            return "L";
        }

        if (type == (RoleTypes)RoleId.Get<KiraRole>())
        {
            return "Kira";
        }

        return type == RoleTypes.Crewmate ? "Innocent" : type.ToString();
    }
}
