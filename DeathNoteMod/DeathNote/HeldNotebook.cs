using System.Collections.Generic;
using Reactor.Networking.Attributes;
using UnityEngine;

namespace DeathNoteMod.DeathNote;

public enum DeathNoteRpc : uint
{
    SetNotebook = 0,
}

/// <summary>
/// Shows the Death Note in a Kira's hands, on every player's screen, while it is open.
/// </summary>
public static class HeldNotebook
{
    private static readonly Dictionary<byte, GameObject> Held = new();

    /// <summary>Sent by Kira to everyone (and run locally) when the notebook opens or closes.</summary>
    [MethodRpc((uint)DeathNoteRpc.SetNotebook)]
    public static void RpcSetNotebook(PlayerControl player, bool open)
    {
        Set(player, open);
    }

    public static void Set(PlayerControl player, bool open)
    {
        if (player == null)
        {
            return;
        }

        Held.TryGetValue(player.PlayerId, out var existing);

        if (!open)
        {
            if (existing != null)
            {
                Object.Destroy(existing);
            }

            Held.Remove(player.PlayerId);
            return;
        }

        if (existing != null)
        {
            return;
        }

        var go = new GameObject("DeathNoteHeld");
        go.transform.SetParent(player.transform, false);
        go.transform.localPosition = new Vector3(0f, -0.18f, -0.05f);
        go.layer = player.gameObject.layer;

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = DeathNoteAssets.HeldNotebook.LoadAsset();

        Held[player.PlayerId] = go;
    }

    /// <summary>Called every frame. Hides the notebook when its owner can't be seen.</summary>
    public static void Update()
    {
        if (Held.Count == 0)
        {
            return;
        }

        var stale = new List<byte>();

        foreach (var (playerId, go) in Held)
        {
            if (go == null)
            {
                stale.Add(playerId);
                continue;
            }

            var player = go.transform.parent != null ? go.transform.parent.GetComponent<PlayerControl>() : null;
            if (player == null || player.Data == null || player.Data.IsDead || player.Data.Disconnected)
            {
                Object.Destroy(go);
                stale.Add(playerId);
                continue;
            }

            go.SetActive(player.Visible && !player.inVent);
        }

        foreach (var id in stale)
        {
            Held.Remove(id);
        }
    }

    public static void Clear()
    {
        foreach (var go in Held.Values)
        {
            if (go != null)
            {
                Object.Destroy(go);
            }
        }

        Held.Clear();
    }
}
