using Comfort.Common;
using EFT.UI;
using SPTCultistCircleValuator.Utils;
using SPTushonka.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SPTCultistCircleValuator.Patches
{
    internal class ShowScreenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            MethodInfo? targetMethod = typeof(HideoutCircleOfCultistsScreen).GetMethod(
                nameof(HideoutCircleOfCultistsScreen.Show),
                BindingFlags.Public | BindingFlags.Instance,
                null,
                [typeof(HideoutCircleOfCultistsScreen.HideoutCircleOfCultistsScreenController)],
                null);
            if (targetMethod == null)
            {
                throw new MissingMethodException("Cannot find target method");
            }

            return targetMethod;
        }

        [PatchPostfix]
        protected static void PatchPostfix(HideoutCircleOfCultistsScreen __instance)
        {
            if (Singleton<CultistCircleTextLabelUtil>.Instance.TryFindCultistCircleTextLabel() == false)
            {
                return;
            }

            Singleton<CultistCircleTextLabelUtil>.Instance.UpdateStashValue(__instance);
        }
    }
}
