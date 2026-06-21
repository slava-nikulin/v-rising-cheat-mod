using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using VampireCommandFramework;
using BepInEx.Logging;

namespace SlavaTweaks;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("gg.deca.VampireCommandFramework")]
public class Plugin : BasePlugin
{
    public static ManualLogSource Logger { get; private set; }

    Harmony _harmony;

    public override void Load()
    {
        Logger = Log;

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} version {MyPluginInfo.PLUGIN_VERSION} is loaded!");

        try
        {
            _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            _harmony.PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
            Log.LogInfo("Harmony PatchAll completed.");
        }
        catch (System.Exception ex)
        {
            Log.LogError($"Harmony PatchAll failed: {ex}");
            throw;
        }

        Log.LogInfo("Harmony PatchAll completed.");

        CommandRegistry.RegisterAll();
    }
}
