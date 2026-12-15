using System.Collections.Generic;
using DeathNoteMod.Roles;
using UnityEngine;

namespace DeathNoteMod.Buttons;

/// <summary>
/// Shows what L just found out under that player's name for 10 seconds.
/// This only ever runs on L's own game, so nobody else sees it.
/// </summary>
public static class LDetections
{
    private const float ShowSeconds = 10f;

    private sealed record Tag(string Text, float ExpiresAt);

    private static readonly Dictionary<byte, Tag> Active = new();

    public static void Record(byte playerId, string roleName, Color roleColor)
    {
        Active[playerId] = new Tag(
            $"<size=70%><color=#{Hex(roleColor)}>{roleName}</color></size>",
            Time.time + ShowSeconds);
    }

    public static void Update()
    {
        if (Active.Count == 0)
        {
            return;
        }

        var me = PlayerControl.LocalPlayer;
        var amL = me != null && me.Data != null && me.Data.Role is LRole;
        var expired = new List<byte>();

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data == null || !Active.TryGetValue(player.PlayerId, out var tag))
            {
                continue;
            }

            var label = player.cosmetics.nameText;
            var plainName = player.Data.PlayerName;

            if (!amL || Time.time >= tag.ExpiresAt)
            {
                // Time's up (or no longer L): put the normal name back.
                if (label.text != plainName)
                {
                    label.text = plainName;
                }

                expired.Add(player.PlayerId);
                continue;
            }

            var wanted = $"{plainName}\n{tag.Text}";
            if (label.text != wanted)
            {
                label.text = wanted;
            }
        }

        foreach (var id in expired)
        {
            Active.Remove(id);
        }
    }

    public static void Clear() => Active.Clear();

    public static string Hex(Color color)
    {
        Color32 c = color;
        return $"{c.r:X2}{c.g:X2}{c.b:X2}";
    }
}
