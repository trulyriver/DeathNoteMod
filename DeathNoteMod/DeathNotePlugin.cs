using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using DeathNoteMod.DeathNote;
using DeathNoteMod.Patches;
using HarmonyLib;
using MiraAPI;
using MiraAPI.PluginLoading;
using MiraAPI.Translation;
using Reactor;
using Reactor.Localization;
using Reactor.Networking;
using Reactor.Networking.Attributes;

namespace DeathNoteMod;

[BepInAutoPlugin("com.deathnote.amongus", "Death Note")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class DeathNotePlugin : BasePlugin, IMiraPlugin
{
    public DeathNotePlugin()
    {
        // Loads Resources/Locale/en_US.xml (role names and descriptions).
        MiraLocaleManager.Register(Id, typeof(DeathNotePlugin).Assembly);
    }

    public Harmony Harmony { get; } = new(Id);

    public string OptionsTitleText => "Death Note";

#pragma warning disable CS0618 // Required by IMiraPlugin; false means "only scan classes marked for events".
    public bool ForceRegisterEvents => false;
#pragma warning restore CS0618

    public ConfigFile GetConfigFile() => Config;

    public override void Load()
    {
        // Renames vanilla "Crewmate" to "Innocent" (and "Impostor" to "Kira").
        LocalizationManager.Register(new DeathNoteNames());

        // Draws Kira's open Death Note on their screen.
        AddComponent<DeathNoteGui>();

        Harmony.PatchAll();
        Log.LogInfo("Death Note loaded.");
    }
}
