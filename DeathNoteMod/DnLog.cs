using BepInEx.Logging;

namespace DeathNoteMod;

/// <summary>Writes to BepInEx/LogOutput.log under the "Death Note" source.</summary>
public static class DnLog
{
    private static readonly ManualLogSource Source = BepInEx.Logging.Logger.CreateLogSource("Death Note");

    public static void Info(string message) => Source.LogInfo(message);

    public static void Error(string message) => Source.LogError(message);
}
