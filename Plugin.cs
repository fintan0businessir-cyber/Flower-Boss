using BepInEx;

namespace FlowerBoss;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private static Plugin instance;

    private void Awake()
    {
        instance = this;
        Log("Loading modding template");

        new LoadPlayers.Properties().Init();
        new FlowerSetup().Init();
    }

    public static void Log(object data)
    {
        instance.Logger.LogInfo(data);
    }
}
