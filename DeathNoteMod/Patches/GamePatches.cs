using System;
using DeathNoteMod.Buttons;
using DeathNoteMod.DeathNote;
using HarmonyLib;
using UnityEngine;

namespace DeathNoteMod.Patches;

[HarmonyPatch]
public static class GamePatches
{
    /// <summary>Every frame: auto-close the notebook when needed, update held notebooks, show L's findings.</summary>
    [HarmonyPostfix]
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public static void HudUpdatePostfix()
    {
        try
        {
            DeathNoteState.Tick();
            HeldNotebook.Update();
            LDetections.Update();
        }
        catch (Exception e)
        {
            Debug.LogError("[DeathNote] Update error: " + e);
        }
    }

    /// <summary>Start of each game: wipe anything left over from the last one.</summary>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginCrewmate))]
    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginImpostor))]
    public static void NewGamePrefix()
    {
        DeathNoteState.Reset();
        HeldNotebook.Clear();
        LDetections.Clear();
    }
}
