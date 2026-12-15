using System.Collections.Generic;
using DeathNoteMod.Roles;
using UnityEngine;

namespace DeathNoteMod.Buttons;

/// <summary>
/// Remembers what L has found out, and shows it under those players' names (only on L's screen).
/// </summary>
public static class LDetections
{
    private static readonly Dictionary<byte, string> Found = new();

    public static void Record(byte playerId, string roleName, Color roleColor)
    {
        Found[playerId] = $"<size=70%><color=#{Hex(roleColor)}>{roleName}</color></size>";
    }

    public static void Update()
    {
        if (Found.Count == 0)
        {
            return;
        }

        var me = PlayerControl.LocalPlayer;
        if (me == null || me.Data == null || me.Data.Role is not LRole)
        {
            return;
        }

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data == null || !Found.TryGetValue(player.PlayerId, out var tag))
            {
                continue;
            }

            var label = player.cosmetics.nameText;
            var wanted = $"{player.Data.PlayerName}\n{tag}";
            if (label.text != wanted)
            {
                label.text = wanted;
            }
        }
    }

    public static void Clear() => Found.Clear();

    public static string Hex(Color color)
    {
        Color32 c = color;
        return $"{c.r:X2}{c.g:X2}{c.b:X2}";
    }
}
