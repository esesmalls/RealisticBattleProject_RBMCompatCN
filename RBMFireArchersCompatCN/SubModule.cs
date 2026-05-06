using HarmonyLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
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
            SubModuleRuntimeFlags.LoadFromRbmConfig();
            FireArcherLog.WriteStartupBanner();
            RbmFireArchersAmmoConfig.PrepareUserFileIfMissing();
            Harmony.PatchAll(Assembly.GetExecutingAssembly());
            FireArchersEligibilityCompatPatches.TryApply(Harmony);
            FireArchersInstallWarnings.LogModuleWarnings();
        }

        public override void OnGameInitializationFinished(Game game)
        {
            if (SubModuleRuntimeFlags.EnableRuntimeAmmoMutation)
            {
                FireArcherItemRuntimePatcher.TryApply("OnGameInitializationFinished");
            }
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
            if (!SubModuleRuntimeFlags.EnableRuntimeAmmoMutation)
            {
                LogLine(reason + ": skipped (runtime ammo mutation disabled).");
                return;
            }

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
            if (!SubModuleRuntimeFlags.ExtendEffectToRbmAmmoIds && RbmFireArchersAmmoConfig.IsLegacyEffectAmmoId(template.StringId))
            {
                LogLine("  Skip legacy effect ammo id " + template.StringId + " in StpOnly mode.");
                return false;
            }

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

    internal static class SubModuleRuntimeFlags
    {
        public static bool EnableRuntimeAmmoMutation = false;
        public static bool EnableDebugLog = false;
        public static bool ExtendEffectToRbmAmmoIds = false;

        public static void LoadFromRbmConfig()
        {
            try
            {
                string configPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                    "Mount and Blade II Bannerlord",
                    "Configs",
                    "RBM",
                    "config.xml");
                if (!File.Exists(configPath))
                {
                    return;
                }

                XmlDocument doc = new XmlDocument();
                doc.Load(configPath);
                string mode = doc.SelectSingleNode("/Config/FireArchersCompatMode")?.InnerText ?? "0";
                ExtendEffectToRbmAmmoIds = mode == "1";
                EnableDebugLog = (doc.SelectSingleNode("/Config/FireArchersDebugLog")?.InnerText ?? "0") == "1";
                EnableRuntimeAmmoMutation = (doc.SelectSingleNode("/Config/RbmCombatRangedMissileBackingFieldRewrite")?.InnerText ?? "0") == "1";
            }
            catch (Exception ex)
            {
                Debug.Print("[RBMFireArchersCompatCN] Failed loading RBM config: " + ex.Message);
            }
        }
    }

    internal static class FireArchersEligibilityCompatPatches
    {
        private static bool _applied;
        private static readonly HashSet<string> LoggedKeys = new HashSet<string>(StringComparer.Ordinal);

        public static void TryApply(Harmony harmony)
        {
            if (_applied || harmony == null)
            {
                return;
            }

            // 关键：StpOnly 模式下完全不挂 FireArchers 资格 postfix，base 行为保持不变。
            // 这样 RBM 普通弓弩兵不会再因为装备 GRE_* 通用箭被 FireArchers 误识别为火箭兵，
            // 既避免“全场远程兵都有火箭特效”，也避免 quiver mesh 被替换导致的人物贴图错乱。
            if (!SubModuleRuntimeFlags.ExtendEffectToRbmAmmoIds)
            {
                FireArcherItemRuntimePatcher.TryApply("FireArchersEligibilityCompat: skipped (StpOnly mode)");
                return;
            }

            try
            {
                Type missionLogicType = AccessTools.TypeByName("FireArchers.FireArchersMissionLogic");
                if (missionLogicType == null)
                {
                    FireArcherItemRuntimePatcher.TryApply("FireArchersEligibilityCompat: mission logic type not found");
                    return;
                }

                // 勿对 IsAgentEligibleToBeActiveFireArcher 打 postfix：会把不满足 FireArchers 原生条件的 agent 强行标成“活动火箭兵”，
                // 触发整套 quiver/特效管线导致人物 mesh 错乱。原生是否具备火箭资格应由 FireArchers 自行判断。
                PatchMethod(harmony, FindMethodByParamCount(missionLogicType, "HasAnyFireAmmoInEquipment", 1), nameof(HasAnyFireAmmoInEquipmentPostfix));
                PatchMethod(harmony, FindMethodByParamCount(missionLogicType, "HasWieldedFireAmmo", 1), nameof(HasWieldedFireAmmoPostfix));
                PatchMethod(harmony, FindMethodByParamCount(missionLogicType, "HasSpecificAmmoInEquipment", 2), nameof(HasSpecificAmmoInEquipmentPostfix));

                _applied = true;
                FireArcherItemRuntimePatcher.TryApply("FireArchersEligibilityCompat: patched mission eligibility methods");
            }
            catch (Exception ex)
            {
                FireArcherItemRuntimePatcher.TryApply("FireArchersEligibilityCompat: patch failed: " + ex.Message);
            }
        }

        private static MethodInfo FindMethodByParamCount(Type targetType, string methodName, int parameterCount)
        {
            if (targetType == null)
            {
                return null;
            }

            MethodInfo[] methods = targetType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (MethodInfo m in methods)
            {
                if (m.Name == methodName && m.GetParameters().Length == parameterCount)
                {
                    return m;
                }
            }

            return null;
        }

        private static void PatchMethod(Harmony harmony, MethodInfo original, string postfixName)
        {
            if (original == null)
            {
                return;
            }

            harmony.Patch(original, postfix: new HarmonyMethod(typeof(FireArchersEligibilityCompatPatches), postfixName));
        }

        private static void HasAnyFireAmmoInEquipmentPostfix(object agent, ref bool __result)
        {
            if (!__result && HasAnyCompatAmmo(agent))
            {
                __result = true;
                LogOnce("HasAnyFireAmmoInEquipment", agent);
            }
        }

        private static void HasWieldedFireAmmoPostfix(object agent, ref bool __result)
        {
            if (!__result && IsCompatWieldedAmmo(agent))
            {
                __result = true;
                LogOnce("HasWieldedFireAmmo", agent);
            }
        }

        private static void HasSpecificAmmoInEquipmentPostfix(object agent, string ammoId, ref bool __result)
        {
            if (__result || string.IsNullOrEmpty(ammoId))
            {
                return;
            }

            if (MatchesLegacyByCompatAmmo(agent, ammoId))
            {
                __result = true;
                LogOnce("HasSpecificAmmoInEquipment:" + ammoId, agent);
            }
        }

        /// <summary>
        /// ExtendToRbm 下仅扩展识别 rbm_* 弹药。Legacy 火箭弹由 FireArchers 原生处理，勿再叠加 IsLegacy 判断。
        /// </summary>
        private static bool HasAnyCompatAmmo(object agent)
        {
            foreach (string id in EnumerateAgentAmmoItemIds(agent))
            {
                if (RbmFireArchersAmmoConfig.TryResolveLegacyEffectAlias(id, out _))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool MatchesLegacyByCompatAmmo(object agent, string ammoId)
        {
            foreach (string id in EnumerateAgentAmmoItemIds(agent))
            {
                if (id == ammoId)
                {
                    return true;
                }

                if (RbmFireArchersAmmoConfig.TryResolveLegacyEffectAlias(id, out string mapped) && mapped == ammoId)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsCompatWieldedAmmo(object agent)
        {
            string mainId = ResolveAmmoIdFromWeaponObject(GetPropertyValue(agent, "WieldedWeapon"));
            string offId = ResolveAmmoIdFromWeaponObject(GetPropertyValue(agent, "WieldedOffhandWeapon"));
            return IsCompatAmmoId(mainId) || IsCompatAmmoId(offId);
        }

        private static bool IsCompatAmmoId(string id)
        {
            return !string.IsNullOrEmpty(id) && RbmFireArchersAmmoConfig.TryResolveLegacyEffectAlias(id, out _);
        }

        private static IEnumerable<string> EnumerateAgentAmmoItemIds(object agent)
        {
            if (agent is Agent missionAgent && missionAgent.Equipment != null)
            {
                for (EquipmentIndex i = EquipmentIndex.WeaponItemBeginSlot; i < EquipmentIndex.NumAllWeaponSlots; i++)
                {
                    MissionWeapon mw = missionAgent.Equipment[i];
                    ItemObject item = mw.Item;
                    if (item == null || item.WeaponComponent == null || item.WeaponComponent.Weapons == null)
                    {
                        continue;
                    }

                    bool isAmmo = false;
                    for (int j = 0; j < item.WeaponComponent.Weapons.Count; j++)
                    {
                        WeaponComponentData wcd = item.WeaponComponent.Weapons[j];
                        if (wcd.WeaponClass == WeaponClass.Arrow || wcd.WeaponClass == WeaponClass.Bolt)
                        {
                            isAmmo = true;
                            break;
                        }
                    }

                    if (isAmmo && !string.IsNullOrEmpty(item.StringId))
                    {
                        yield return item.StringId;
                    }
                }

                yield break;
            }

            object equipment = GetPropertyValue(agent, "Equipment");
            if (equipment == null)
            {
                yield break;
            }

            MethodInfo getter = equipment.GetType().GetMethod("get_Item", new[] { typeof(EquipmentIndex) });
            if (getter == null)
            {
                yield break;
            }

            for (EquipmentIndex i = EquipmentIndex.WeaponItemBeginSlot; i < EquipmentIndex.NumAllWeaponSlots; i++)
            {
                object slot = getter.Invoke(equipment, new object[] { i });
                object itemObj = GetPropertyValue(slot, "Item");
                if (itemObj is ItemObject item && item.WeaponComponent != null && item.WeaponComponent.Weapons != null)
                {
                    bool isAmmo = false;
                    for (int j = 0; j < item.WeaponComponent.Weapons.Count; j++)
                    {
                        WeaponComponentData wcd = item.WeaponComponent.Weapons[j];
                        if (wcd.WeaponClass == WeaponClass.Arrow || wcd.WeaponClass == WeaponClass.Bolt)
                        {
                            isAmmo = true;
                            break;
                        }
                    }

                    if (isAmmo && !string.IsNullOrEmpty(item.StringId))
                    {
                        yield return item.StringId;
                    }
                }
            }
        }

        private static string ResolveAmmoIdFromWeaponObject(object weaponObject)
        {
            if (weaponObject == null)
            {
                return null;
            }

            object ammoWeapon = GetPropertyValue(weaponObject, "AmmoWeapon");
            object ammoItem = GetPropertyValue(ammoWeapon, "Item");
            string ammoId = GetStringProperty(ammoItem, "StringId");
            if (!string.IsNullOrEmpty(ammoId))
            {
                return ammoId;
            }

            object item = GetPropertyValue(weaponObject, "Item");
            return GetStringProperty(item, "StringId");
        }

        private static object GetPropertyValue(object obj, string propertyName)
        {
            if (obj == null)
            {
                return null;
            }

            PropertyInfo prop = obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return prop?.GetValue(obj, null);
        }

        private static string GetStringProperty(object obj, string propertyName)
        {
            object value = GetPropertyValue(obj, propertyName);
            return value as string;
        }

        private static int GetAgentIndex(object agent)
        {
            object idx = GetPropertyValue(agent, "Index");
            return idx is int i ? i : -1;
        }

        private static void LogOnce(string tag, object agent)
        {
            int idx = GetAgentIndex(agent);
            string key = tag + "#" + idx;
            if (LoggedKeys.Contains(key))
            {
                return;
            }

            LoggedKeys.Add(key);
            Debug.Print("[RBMFireArchersCompatCN] Eligibility " + tag + " matched for agent #" + idx);
            if (SubModuleRuntimeFlags.EnableDebugLog)
            {
                string ids = string.Join(",", EnumerateAgentAmmoItemIds(agent));
                Debug.Print("[RBMFireArchersCompatCN] FIRE_AGENT_BUILD mode=" + (SubModuleRuntimeFlags.ExtendEffectToRbmAmmoIds ? "ExtendToRbm" : "StpOnly") + ", agent=" + idx + ", tag=" + tag + ", ammo=[" + ids + "]");
            }
        }
    }

    internal static class FireArcherLog
    {
        private static readonly string LogDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Mount and Blade II Bannerlord", "RBMFireArchersCompatCN");
        private static readonly string LogPath = Path.Combine(LogDirectory, "fire_ammo_runtime.log");

        public static void Append(string line)
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + line + Environment.NewLine);
            }
            catch
            {
            }
            Debug.Print("[RBMFireArchersCompatCN] " + line);
        }

        public static void WriteStartupBanner()
        {
            string mode = SubModuleRuntimeFlags.ExtendEffectToRbmAmmoIds ? "ExtendToRbm" : "StpOnly";
            string mutation = SubModuleRuntimeFlags.EnableRuntimeAmmoMutation ? "on" : "off";
            string dbg = SubModuleRuntimeFlags.EnableDebugLog ? "on" : "off";
            Append("=== RBMFireArchersCompatCN startup === mode=" + mode + ", runtimeAmmoMutation=" + mutation + ", debugLog=" + dbg);
        }
    }

    internal static class FireArchersInstallWarnings
    {
        public static void LogModuleWarnings()
        {
            try
            {
                string modulesRoot = Path.GetFullPath(Path.Combine(BasePath.Name, "..", "Modules"));
                string perfectPath = Path.Combine(modulesRoot, "PerfectFireArrows", "SubModule.xml");
                if (File.Exists(perfectPath))
                {
                    FireArcherLog.Append("WARNING PerfectFireArrows detected. Use either FireArchers or PerfectFireArrows for stable visuals.");
                }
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
            if (!SubModuleRuntimeFlags.EnableRuntimeAmmoMutation)
            {
                return;
            }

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

            if (SubModuleRuntimeFlags.EnableDebugLog)
            {
                Debug.Print("[RBMFireArchersCompatCN] FIRE_AGENT_VISUAL ammo=" + ammo.StringId + ", minMag=" + minimumMagnitude.ToString("F2"));
            }
        }
    }
}
