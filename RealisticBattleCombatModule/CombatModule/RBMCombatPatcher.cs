using HarmonyLib;
using System;
using System.Reflection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;

namespace RBMCombat
{
    public static class RBMCombatPatcher
    {
        public static void DoPatching(ref Harmony rbmcombatHarmony)
        {
            try
            {
                rbmcombatHarmony.PatchAll();
                RBMConfig.SelectiveDebug.Log("RBMCombat", "Applied automatic combat patch set.");
            }
            catch (Exception exception)
            {
                RBMConfig.SelectiveDebug.Log("RBMCombat", "Automatic combat patch set failed: " + exception);
            }

            PatchArmorTooltip(ref rbmcombatHarmony);
        }

        private static void PatchArmorTooltip(ref Harmony rbmcombatHarmony)
        {
            try
            {
                MethodInfo targetMethod = AccessTools.Method(typeof(ItemMenuVM), "SetArmorComponentTooltip");
                Type patchType = typeof(MagnitudeChanges).GetNestedType("SetArmorComponentTooltipPatch", BindingFlags.NonPublic);
                MethodInfo postfixMethod = AccessTools.Method(patchType, "Postfix");

                if (targetMethod == null || postfixMethod == null)
                {
                    RBMConfig.SelectiveDebug.Log("RBMCombat", "Skipped armor tooltip patch because target or postfix method was not found.");
                    return;
                }

                rbmcombatHarmony.Patch(targetMethod, postfix: new HarmonyMethod(postfixMethod));
                RBMConfig.SelectiveDebug.Log("RBMCombat", "Applied isolated armor tooltip patch.");
            }
            catch (Exception exception)
            {
                RBMConfig.SelectiveDebug.Log("RBMCombat", "Isolated armor tooltip patch failed: " + exception);
            }
        }
    }
}