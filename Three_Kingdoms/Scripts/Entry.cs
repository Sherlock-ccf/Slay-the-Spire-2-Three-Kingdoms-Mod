using BaseLib.Config;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
namespace Three_Kingdoms.Scripts;
[ModInitializer("Init")]
public class Entry
{
    private const string ModId = "Three_Kingdoms";

    public static void Init()
    {
        var harmony = new Harmony("sts2.reme.ThreeKingdomsMod");
        harmony.PatchAll();
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(Entry).Assembly);
        ModConfigRegistry.Register(ModId, new ThreeKingdomsConfig());
        Log.Info("Mod initialized!");
    }
}
