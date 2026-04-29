using HarmonyLib;
using System;
using System.Collections.Generic;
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

                int patched = 0;
                foreach (RbmAmmoTemplate template in RbmAmmoTemplate.All)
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

        private static bool TryPatchOne(RbmAmmoTemplate template)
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

            LogLine("  OK " + template.StringId + " -> thrust=" + template.ThrustDamage + " " + template.ThrustDamageType + ", missileSpeed=" + template.MissileSpeed + ", weight=" + template.Weight);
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

        private sealed class RbmAmmoTemplate
        {
            public RbmAmmoTemplate(string stringId, float weight, int thrustDamage, DamageTypes thrustDamageType, int missileSpeed, int weaponLength)
            {
                StringId = stringId;
                Weight = weight;
                ThrustDamage = thrustDamage;
                ThrustDamageType = thrustDamageType;
                MissileSpeed = missileSpeed;
                WeaponLength = weaponLength;
            }

            public string StringId { get; }
            public float Weight { get; }
            public int ThrustDamage { get; }
            public DamageTypes ThrustDamageType { get; }
            public int MissileSpeed { get; }
            public int WeaponLength { get; }

            public static readonly RbmAmmoTemplate[] All =
            {
                new RbmAmmoTemplate("fire_arrows_t", 0.10f, 135, DamageTypes.Cut, 100, 97),
                new RbmAmmoTemplate("rbm_fire_arrows_80g", 0.08f, 135, DamageTypes.Cut, 80, 97),
                new RbmAmmoTemplate("rbm_fire_arrows_100g", 0.10f, 135, DamageTypes.Cut, 100, 97),
                new RbmAmmoTemplate("rbm_fire_arrows_125g", 0.125f, 135, DamageTypes.Cut, 125, 97),
                new RbmAmmoTemplate("fire_bolt_t", 0.15f, 135, DamageTypes.Cut, 95, 47),
                new RbmAmmoTemplate("rbm_fire_bolt_150g", 0.15f, 135, DamageTypes.Cut, 95, 47),
                new RbmAmmoTemplate("fire_signal_arrows_ahmettan", 0.08f, 135, DamageTypes.Cut, 80, 97),
                new RbmAmmoTemplate("whistling_signal_arrows_ahmettan", 0.08f, 135, DamageTypes.Cut, 80, 97),
                new RbmAmmoTemplate("smoke_bolt_t", 0.15f, 135, DamageTypes.Cut, 95, 47),
                new RbmAmmoTemplate("rbm_smoke_bolt_150g", 0.15f, 135, DamageTypes.Cut, 95, 47)
            };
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
        private static readonly HashSet<string> FireArcherAmmoIds = new HashSet<string>
        {
            "fire_arrows_t",
            "fire_bolt_t",
            "fire_signal_arrows_ahmettan",
            "whistling_signal_arrows_ahmettan",
            "smoke_bolt_t",
            "rbm_fire_arrows_80g",
            "rbm_fire_arrows_100g",
            "rbm_fire_arrows_125g",
            "rbm_fire_bolt_150g",
            "rbm_smoke_bolt_150g"
        };

        public static bool IsFireArcherAmmo(ItemObject item)
        {
            return item != null && FireArcherAmmoIds.Contains(item.StringId);
        }

        public static float GetMinimumMagnitude(ItemObject item)
        {
            if (item == null)
            {
                return 1.5f;
            }

            return item.Type == ItemObject.ItemTypeEnum.Bolts ? 12f : 8f;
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
