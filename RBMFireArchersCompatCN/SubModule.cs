using HarmonyLib;
using System;
using System.IO;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMFireArchersCompatCN
{
    public class SubModule : MBSubModuleBase
    {
        private static readonly Harmony Harmony = new Harmony("rbm.compatcn.firearchers.patch");

        protected override void OnSubModuleLoad()
        {
            RbmFireArchersAmmoConfig.PrepareUserFileIfMissing();
            Harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        public override void OnGameInitializationFinished(Game game)
        {
            FireArcherItemRuntimePatcher.TryApply("OnGameInitializationFinished");
            base.OnGameInitializationFinished(game);
        }

        protected override void OnSubModuleUnloaded()
        {
            Harmony.UnpatchAll(Harmony.Id);
        }
    }

    /// <summary>
    /// After all modules load, FireArchers XML can still win the merge and keep very low thrust/missile stats.
    /// This reapplies the same RBM numbers as RBMFireArchersCompat_items.xml in memory so the encyclopedia and all systems match.
    /// </summary>
    internal static class FireArcherItemRuntimePatcher
    {
        private static readonly FieldInfo ItemWeightBacking = typeof(ItemObject).GetField("<Weight>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo ThrustDamageBacking = typeof(WeaponComponentData).GetField("<ThrustDamage>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo ThrustDamageTypeBacking = typeof(WeaponComponentData).GetField("<ThrustDamageType>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo MissileSpeedBacking = typeof(WeaponComponentData).GetField("<MissileSpeed>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo WeaponLengthBacking = typeof(WeaponComponentData).GetField("<WeaponLength>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);

        private static readonly string LogDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Mount and Blade II Bannerlord", "RBMFireArchersCompatCN");
        private static readonly string LogPath = Path.Combine(LogDirectory, "fire_ammo_runtime.log");

        public static void TryApply(string reason)
        {
            try
            {
                if (Game.Current == null || Game.Current.ObjectManager == null)
                {
                    LogLine(reason + ": skipped (Game or ObjectManager not ready).");
                    return;
                }

                RbmFireArchersAmmoConfig.EnsureLoaded();
                int patched = 0;
                foreach (RbmFireArchersAmmoEntry template in RbmFireArchersAmmoConfig.Entries)
                {
                    if (TryPatchOne(template))
                    {
                        patched++;
                    }
                }

                LogLine(reason + ": applied RBM stats to " + patched + " ammo item(s).");
            }
            catch (Exception ex)
            {
                LogLine(reason + ": failed: " + ex);
            }
        }

        private static bool TryPatchOne(RbmFireArchersAmmoEntry template)
        {
            ItemObject item = Game.Current.ObjectManager.GetObject<ItemObject>(template.StringId);
            if (item == null)
            {
                LogLine("  No ItemObject for id " + template.StringId);
                return false;
            }

            if (item.WeaponComponent == null || item.WeaponComponent.Weapons == null || item.WeaponComponent.Weapons.Count == 0)
            {
                LogLine("  " + template.StringId + " has no weapon usages.");
                return false;
            }

            if (ItemWeightBacking != null)
            {
                ItemWeightBacking.SetValue(item, template.Weight);
            }

            for (int i = 0; i < item.WeaponComponent.Weapons.Count; i++)
            {
                WeaponComponentData w = item.WeaponComponent.Weapons[i];
                ThrustDamageBacking?.SetValue(w, template.ThrustDamage);
                ThrustDamageTypeBacking?.SetValue(w, template.ThrustDamageType);
                MissileSpeedBacking?.SetValue(w, template.MissileSpeed);
                WeaponLengthBacking?.SetValue(w, template.WeaponLength);
            }

            string label = string.IsNullOrEmpty(template.DisplayName) ? template.StringId : (template.StringId + " / " + template.DisplayName);
            if (!string.IsNullOrEmpty(template.TroopsNote))
            {
                label += " [" + template.TroopsNote + "]";
            }

            LogLine("  OK " + label + " -> thrust=" + template.ThrustDamage + " " + template.ThrustDamageType + ", missileSpeed=" + template.MissileSpeed + ", weight=" + template.Weight);
            return true;
        }

        private static void LogLine(string line)
        {
            string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + line;
            Debug.Print("[RBMFireArchersCompatCN] " + line);
            try
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(LogPath, text + Environment.NewLine);
            }
            catch
            {
            }
        }

    }

    [HarmonyPatch(typeof(Campaign), "Tick")]
    internal static class FireArcherItemCampaignRetickPatch
    {
        private static int _retickIndex;

        private static void Postfix()
        {
            if (_retickIndex >= 3)
            {
                return;
            }

            int index = _retickIndex++;
            FireArcherItemRuntimePatcher.TryApply("Campaign.Tick[" + index + "]");
        }
    }

    internal static class FireArcherAmmoRules
    {
        public static bool IsFireArcherAmmo(ItemObject item)
        {
            return item != null && RbmFireArchersAmmoConfig.IsFireArcherAmmoId(item.StringId);
        }

        public static float GetMinimumMagnitude(ItemObject item)
        {
            return RbmFireArchersAmmoConfig.ResolveMinMagnitudeForItem(item);
        }
    }

    [HarmonyPatch(typeof(MissionCombatMechanicsHelper), "ComputeBlowMagnitudeMissile")]
    internal static class ComputeBlowMagnitudeMissilePatch
    {
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(in AttackInformation attackInformation, ref float baseMagnitude, ref float specialMagnitude)
        {
            MissionWeapon weapon = attackInformation.AttackerWeapon;
            ItemObject ammo = weapon.AmmoWeapon.Item ?? weapon.Item;
            if (!FireArcherAmmoRules.IsFireArcherAmmo(ammo))
            {
                return;
            }

            float minimumMagnitude = FireArcherAmmoRules.GetMinimumMagnitude(ammo);
            if (baseMagnitude < minimumMagnitude)
            {
                baseMagnitude = minimumMagnitude;
                specialMagnitude = minimumMagnitude;
            }
        }
    }
}
