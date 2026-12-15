using System.Collections.Generic;
using System.Linq;
using DeathNoteMod.Buttons;
using DeathNoteMod.Roles;
using MiraAPI.Hud;
using MiraAPI.Networking;
using MiraAPI.Utilities;
using UnityEngine;

namespace DeathNoteMod.DeathNote;

/// <summary>
/// The local Kira's open Death Note: which colors and names are listed, and what is selected.
/// </summary>
public static class DeathNoteState
{
    public sealed record ColorEntry(byte PlayerId, string ColorName, Color Color);

    public sealed record NameEntry(byte PlayerId, string Name);

    private static readonly System.Random Rng = new();

    public static bool IsOpen { get; private set; }

    public static List<ColorEntry> Colors { get; } = new();

    public static List<NameEntry> Names { get; } = new();

    public static int SelectedColor { get; private set; } = -1;

    public static int SelectedName { get; private set; } = -1;

    public static void ToggleColor(int index)
    {
        SelectedColor = SelectedColor == index ? -1 : index;
        NotebookUi.Refresh();
    }

    public static void ToggleName(int index)
    {
        SelectedName = SelectedName == index ? -1 : index;
        NotebookUi.Refresh();
    }

    public static bool CanWrite => IsOpen && SelectedColor >= 0 && SelectedName >= 0;

    public static void Open()
    {
        try
        {
            OpenInner();
        }
        catch (System.Exception e)
        {
            DnLog.Error("Could not open the Death Note: " + e);
            IsOpen = false;
        }
    }

    private static void OpenInner()
    {
        var me = PlayerControl.LocalPlayer;
        DnLog.Info("Death Note button pressed.");
        if (IsOpen || me == null || me.Data == null)
        {
            DnLog.Info("Not opening: already open or no local player.");
            return;
        }

        if (me.Data.Role is not KiraRole)
        {
            DnLog.Info("Not opening: local role is " + (me.Data.Role != null ? me.Data.Role.GetType().Name : "null"));
            return;
        }

        Colors.Clear();
        Names.Clear();
        SelectedColor = -1;
        SelectedName = -1;

        // Everyone alive except Kiras (you can't write a fellow Kira's name).
        var victims = MiraAPI.Utilities.Helpers.GetAlivePlayers()
            .Where(p => p != null && p.Data != null && p.PlayerId != me.PlayerId && !p.Data.Disconnected
                        && (p.Data.Role == null || !p.Data.Role.IsImpostor))
            .ToList();

        foreach (var p in victims)
        {
            try
            {
                int colorId = p.Data.DefaultOutfit.ColorId;
                var color = colorId >= 0 && colorId < Palette.PlayerColors.Length ? (Color)Palette.PlayerColors[colorId] : Color.gray;
                Colors.Add(new ColorEntry(p.PlayerId, NiceColorName(colorId), color));
                Names.Add(new NameEntry(p.PlayerId, string.IsNullOrEmpty(p.Data.PlayerName) ? "Player " + p.PlayerId : p.Data.PlayerName));
            }
            catch (System.Exception e)
            {
                DnLog.Error($"Skipping player {p.PlayerId}: {e.Message}");
            }
        }

        // Shuffle each list separately so the order gives nothing away.
        Shuffle(Colors);
        Shuffle(Names);

        IsOpen = true;
        DnLog.Info($"Death Note opened with {Colors.Count} names.");
        NotebookUi.Show();

        try
        {
            HeldNotebook.RpcSetNotebook(me, true);
        }
        catch (System.Exception e)
        {
            DnLog.Error("Could not show the notebook to other players: " + e);
            HeldNotebook.Set(me, true);
        }
    }

    public static void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;
        SelectedColor = -1;
        SelectedName = -1;
        NotebookUi.Hide();

        if (PlayerControl.LocalPlayer != null)
        {
            try
            {
                HeldNotebook.RpcSetNotebook(PlayerControl.LocalPlayer, false);
            }
            catch (System.Exception e)
            {
                DnLog.Error("Could not hide the notebook for other players: " + e);
                HeldNotebook.Set(PlayerControl.LocalPlayer, false);
            }
        }
    }

    /// <summary>Kira presses WRITE. Kills only if the color and the name belong to the same living player.</summary>
    public static void Write()
    {
        try
        {
            WriteInner();
        }
        catch (System.Exception e)
        {
            DnLog.Error("Writing in the Death Note failed: " + e);
            Close();
        }
    }

    private static void WriteInner()
    {
        if (!CanWrite)
        {
            return;
        }

        var me = PlayerControl.LocalPlayer;
        var color = Colors[SelectedColor];
        var name = Names[SelectedName];

        var target = MiraAPI.Utilities.Helpers.GetAlivePlayers().FirstOrDefault(p => p != null && p.PlayerId == name.PlayerId);
        var match = color.PlayerId == name.PlayerId && target != null && !target.Data.IsDead && !target.Data.Disconnected;

        DnLog.Info($"Wrote color of player {color.PlayerId} and name of player {name.PlayerId}: match={match}");

        if (match)
        {
            // Kill from anywhere: no teleport, and no kill animation (the victim doesn't see who did it).
            me.RpcCustomMurder(
                target!,
                didSucceed: true,
                resetKillTimer: false,
                createDeadBody: true,
                teleportMurderer: false,
                showKillAnim: false,
                playKillSound: true);

            MiraAPI.Utilities.Helpers.CreateAndShowNotification($"<b>{name.Name}</b> has died of a heart attack.", KiraRole.KiraColor);
        }
        else
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification("Nothing happened... the color and name didn't match.", Color.gray);
        }

        // Right or wrong, the cooldown starts.
        var button = CustomButtonSingleton<DeathNoteButton>.Instance;
        button.SetTimer(button.Cooldown);

        Close();
    }

    /// <summary>Runs every frame. Closes the notebook when Kira can no longer use it.</summary>
    public static void Tick()
    {
        if (!IsOpen)
        {
            return;
        }

        var me = PlayerControl.LocalPlayer;
        var mustClose = me == null || me.Data == null || me.Data.IsDead || me.inVent
                        || me.Data.Role is not KiraRole
                        || MeetingHud.Instance != null || ExileController.Instance != null;

        if (mustClose)
        {
            Close();
        }
    }

    /// <summary>Called at the start of each game.</summary>
    public static void Reset()
    {
        NotebookUi.Hide();
        IsOpen = false;
        SelectedColor = -1;
        SelectedName = -1;
        Colors.Clear();
        Names.Clear();
    }

    private static string NiceColorName(int colorId)
    {
        string raw;
        try
        {
            raw = Palette.GetColorName(colorId) ?? "?";
        }
        catch
        {
            raw = "Color " + colorId;
        }

        return raw.Length <= 1 ? raw.ToUpperInvariant() : char.ToUpperInvariant(raw[0]) + raw[1..].ToLowerInvariant();
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = Rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
