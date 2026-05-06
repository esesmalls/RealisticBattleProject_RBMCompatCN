using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using TaleWorlds.Core;

namespace RBMFireArchersCompatCN
{
    /// <summary>
    /// User-editable ammo stat table. Primary file: Documents\Mount and Blade II Bannerlord\RBMFireArchersCompatCN\RbmFireArchers_ammo_config.xml
    /// </summary>
    internal static class RbmFireArchersAmmoConfig
    {
        public static readonly string UserConfigDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Personal),
            "Mount and Blade II Bannerlord", "RBMFireArchersCompatCN");

        public static readonly string UserConfigPath = Path.Combine(UserConfigDir, "RbmFireArchers_ammo_config.xml");

        private const string ConfigFileName = "RbmFireArchers_ammo_config.xml";
        private static IReadOnlyList<RbmFireArchersAmmoEntry> _entries;
        private static IReadOnlyDictionary<string, RbmFireArchersAmmoEntry> _entryById;
        private static HashSet<string> _idSet;
        private static readonly HashSet<string> LegacyEffectAmmoIds = new HashSet<string>(StringComparer.Ordinal)
        {
            "fire_arrows_t",
            "fire_bolt_t",
            "fire_signal_arrows_ahmettan",
            "whistling_signal_arrows_ahmettan",
            "smoke_bolt_t"
        };
        // 仅显式 RBM 火箭/信号/哨/烟弹药 ID 才允许在 ExtendToRbm 模式下被 FireArchers 视为
        // 对应 legacy 视觉桶。原先的 GreasedAmmoToLegacyEffect 把所有 GRE_* 涂蜡箭强制等同于
        // fire_arrows_t/fire_bolt_t，会让 RBM 普通弓弩兵被识别为火箭兵并被 FireArchers 替换 quiver
        // 模型，导致全场远程兵都有火焰特效以及人物贴图叠加错位，这是错误的设计，已彻底移除。
        private static readonly Dictionary<string, string> RbmCompatAlias = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rbm_fire_arrows_80g", "fire_arrows_t" },
            { "rbm_fire_arrows_100g", "fire_arrows_t" },
            { "rbm_fire_arrows_125g", "fire_arrows_t" },
            { "rbm_fire_bolt_150g", "fire_bolt_t" },
            { "rbm_smoke_bolt_150g", "smoke_bolt_t" }
        };
        private static readonly Dictionary<string, string> ExtendedSignalAlias = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rbm_signal_arrows_80g", "fire_signal_arrows_ahmettan" },
            { "rbm_whistling_arrows_80g", "whistling_signal_arrows_ahmettan" }
        };
        private static bool _userFilePrepared;

        public static IReadOnlyList<RbmFireArchersAmmoEntry> Entries
        {
            get
            {
                EnsureLoaded();
                return _entries;
            }
        }

        public static void PrepareUserFileIfMissing()
        {
            if (_userFilePrepared)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(UserConfigDir);
                if (!File.Exists(UserConfigPath))
                {
                    string moduleDataPath = GetBundledConfigPath();
                    if (moduleDataPath != null && File.Exists(moduleDataPath))
                    {
                        File.Copy(moduleDataPath, UserConfigPath);
                    }
                    else
                    {
                        File.WriteAllText(UserConfigPath, GetEmbeddedDefaultXml(), new UTF8Encoding(true));
                    }
                }
            }
            catch
            {
            }
            _userFilePrepared = true;
        }

        public static void EnsureLoaded()
        {
            if (_entries != null)
            {
                return;
            }

            PrepareUserFileIfMissing();

            var parsed = new List<RbmFireArchersAmmoEntry>();
            try
            {
                if (File.Exists(UserConfigPath))
                {
                    XDocument doc = XDocument.Load(UserConfigPath);
                    XElement root = doc.Root;
                    if (root != null)
                    {
                        foreach (XElement e in root.Elements("Ammo"))
                        {
                            if (TryParseEntry(e, out RbmFireArchersAmmoEntry entry))
                            {
                                parsed.Add(entry);
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            if (parsed.Count == 0)
            {
                parsed = BuiltInEntries().ToList();
            }

            Dictionary<string, RbmFireArchersAmmoEntry> byId = new Dictionary<string, RbmFireArchersAmmoEntry>(StringComparer.Ordinal);
            foreach (RbmFireArchersAmmoEntry e in parsed)
            {
                byId[e.StringId] = e;
            }

            _entryById = byId;
            _entries = byId.Values.ToList();
            _idSet = new HashSet<string>(byId.Keys, StringComparer.Ordinal);
        }

        public static bool IsFireArcherAmmoId(string stringId)
        {
            if (string.IsNullOrEmpty(stringId))
            {
                return false;
            }

            if (TryResolveLegacyEffectAlias(stringId, out _))
            {
                return true;
            }

            EnsureLoaded();
            return _idSet.Contains(stringId);
        }

        public static bool IsLegacyEffectAmmoId(string stringId)
        {
            return !string.IsNullOrEmpty(stringId) && LegacyEffectAmmoIds.Contains(stringId);
        }

        public static bool TryResolveLegacyEffectAlias(string stringId, out string legacyId)
        {
            legacyId = null;
            if (string.IsNullOrEmpty(stringId))
            {
                return false;
            }

            // 关键：所有“RBM 侧 ID -> FireArchers legacy 视觉桶”的别名都受 ExtendToRbm 控制。
            // StpOnly 模式下任何 RBM 弹药都不会被 FireArchers 视为火箭，否则会扰乱 quiver mesh。
            // ExtendToRbm 模式下只放行明确的 7 个 RBM 火箭/信号/哨/烟弹药 ID（rbm_fire_* / rbm_signal_*
            // / rbm_whistling_* / rbm_fire_bolt_* / rbm_smoke_bolt_*）。
            if (!SubModuleRuntimeFlags.ExtendEffectToRbmAmmoIds)
            {
                return false;
            }

            if (RbmCompatAlias.TryGetValue(stringId, out legacyId) || ExtendedSignalAlias.TryGetValue(stringId, out legacyId))
            {
                return true;
            }

            return false;
        }

        public static float ResolveMinMagnitudeForItem(ItemObject item)
        {
            if (item == null)
            {
                return 1.5f;
            }

            EnsureLoaded();
            if (item.StringId != null)
            {
                RbmFireArchersAmmoEntry e;
                if (_entryById.TryGetValue(item.StringId, out e) && e.HasMinMagnitude)
                {
                    return e.MinMagnitude;
                }
            }

            return item.Type == ItemObject.ItemTypeEnum.Bolts ? 12f : 8f;
        }

        private static string GetBundledConfigPath()
        {
            string ass = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (string.IsNullOrEmpty(ass))
            {
                return null;
            }

            return Path.GetFullPath(Path.Combine(ass, "..", "..", "ModuleData", ConfigFileName));
        }

        private static bool TryParseEntry(XElement e, out RbmFireArchersAmmoEntry entry)
        {
            entry = null;
            string id = (string)e.Attribute("id");
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            float w = (float?)e.Attribute("weight") ?? 0.08f;
            int td = (int?)e.Attribute("thrustDamage") ?? 135;
            string dts = (string)e.Attribute("thrustDamageType") ?? "Cut";
            if (!Enum.TryParse(dts, true, out DamageTypes damageType))
            {
                damageType = DamageTypes.Cut;
            }

            int ms = (int?)e.Attribute("missileSpeed") ?? 80;
            int len = (int?)e.Attribute("weaponLength") ?? 97;
            string name = (string)e.Attribute("name") ?? "";
            string troops = (string)e.Attribute("troopsNote") ?? "";

            XAttribute minAttr = e.Attribute("minMagnitude");
            bool hasMin = false;
            float minVal = 0f;
            if (minAttr != null && float.TryParse(minAttr.Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out minVal))
            {
                hasMin = true;
            }

            entry = new RbmFireArchersAmmoEntry(id, w, td, damageType, ms, len, name, troops, hasMin, minVal);
            return true;
        }

        private static IEnumerable<RbmFireArchersAmmoEntry> BuiltInEntries()
        {
            return new[]
            {
                new RbmFireArchersAmmoEntry("fire_arrows_t", 0.10f, 135, DamageTypes.Cut, 100, 97, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("rbm_fire_arrows_80g", 0.08f, 135, DamageTypes.Cut, 80, 97, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("rbm_fire_arrows_100g", 0.10f, 135, DamageTypes.Cut, 100, 97, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("rbm_fire_arrows_125g", 0.125f, 135, DamageTypes.Cut, 125, 97, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("fire_bolt_t", 0.15f, 135, DamageTypes.Cut, 95, 47, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("rbm_fire_bolt_150g", 0.15f, 135, DamageTypes.Cut, 95, 47, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("fire_signal_arrows_ahmettan", 0.08f, 135, DamageTypes.Cut, 80, 97, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("whistling_signal_arrows_ahmettan", 0.08f, 135, DamageTypes.Cut, 80, 97, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("smoke_bolt_t", 0.15f, 135, DamageTypes.Cut, 95, 47, "", "", false, 0f),
                new RbmFireArchersAmmoEntry("rbm_smoke_bolt_150g", 0.15f, 135, DamageTypes.Cut, 95, 47, "", "", false, 0f)
                ,new RbmFireArchersAmmoEntry("rbm_signal_arrows_80g", 0.08f, 135, DamageTypes.Cut, 80, 97, "", "", false, 0f)
                ,new RbmFireArchersAmmoEntry("rbm_whistling_arrows_80g", 0.08f, 135, DamageTypes.Cut, 80, 97, "", "", false, 0f)
            };
        }

        private static string GetEmbeddedDefaultXml()
        {
            return
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<RbmFireArchersAmmoConfig version=\"1\">\n" +
                "  <Ammo id=\"rbm_fire_arrows_80g\" weight=\"0.08\" thrustDamage=\"135\" thrustDamageType=\"Cut\" missileSpeed=\"80\" weaponLength=\"97\" />\n" +
                "</RbmFireArchersAmmoConfig>\n";
        }
    }

    internal sealed class RbmFireArchersAmmoEntry
    {
        public RbmFireArchersAmmoEntry(
            string stringId,
            float weight,
            int thrustDamage,
            DamageTypes thrustDamageType,
            int missileSpeed,
            int weaponLength,
            string displayName,
            string troopsNote,
            bool hasMinMagnitude,
            float minMagnitude)
        {
            StringId = stringId;
            Weight = weight;
            ThrustDamage = thrustDamage;
            ThrustDamageType = thrustDamageType;
            MissileSpeed = missileSpeed;
            WeaponLength = weaponLength;
            DisplayName = displayName ?? "";
            TroopsNote = troopsNote ?? "";
            HasMinMagnitude = hasMinMagnitude;
            MinMagnitude = minMagnitude;
        }

        public string StringId { get; }
        public string DisplayName { get; }
        public string TroopsNote { get; }
        public float Weight { get; }
        public int ThrustDamage { get; }
        public DamageTypes ThrustDamageType { get; }
        public int MissileSpeed { get; }
        public int WeaponLength { get; }
        public bool HasMinMagnitude { get; }
        public float MinMagnitude { get; }
    }
}
