using BepInEx;
using BepInEx.Unity.IL2CPP;
using Comfort.Common;
using SPTCultistCircleValuator.Utils;
using System;

namespace SPTCultistCircleValuator
{
    [BepInPlugin("com.danw.cultistcirclevaluator", "CultistCircleValuator", "1.1.0")]
    public class CultistCircleValuatorPlugin : BasePlugin
    {
        internal static Components.LocalizedTextLocatorComponent LocalizedTextLocator = null!;

        public override void Load()
        {
            Log.LogInfo("Loading CultistCircleValuator...");

            Singleton<LoggingUtil>.Create(new LoggingUtil(Log));
            Singleton<CultistCircleTextLabelUtil>.Create(new CultistCircleTextLabelUtil());

            LocalizedTextLocator = this.AddComponent<Components.LocalizedTextLocatorComponent>();

            new Patches.ShowScreenPatch().Enable();
            new Patches.SetInteractivityAndFinishCraftPatch().Enable();

            Singleton<LoggingUtil>.Instance.LogInfo("Loading CultistCircleValuator...done.");
        }
    }
}
