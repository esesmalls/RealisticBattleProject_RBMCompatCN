using System;
using System.IO;

namespace RBMConfig
{
    public static class SelectiveDebug
    {
        private static readonly object LockObject = new object();

        /// <summary>General mod log (patches, lifecycle, CONFIG). MISSION when any file-debug flag is on. Not COMBAT_* / PERF (those use their own toggles).</summary>
        public static void Log(string category, string message)
        {
            if (!ShouldWrite(category))
            {
                return;
            }

            try
            {
                string folder = Utilities.GetConfigFolderPath();
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, "rbm_compat_debug.log");
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " [" + category + "] " + message + Environment.NewLine;
                lock (LockObject)
                {
                    File.AppendAllText(path, line);
                }
            }
            catch
            {
            }
        }

        private static bool ShouldWrite(string category)
        {
            if (category == "COMBAT_DMG" || category == "COMBAT_MAG" || category == "COMBAT_SPEED")
            {
                return RBMConfig.developerMeleeDebug;
            }

            if (category == "COMBAT_RANGED" || category == "COMBAT_RANGED_HIT")
            {
                return RBMConfig.developerRangedDebug;
            }

            if (category == "PERF")
            {
                return RBMConfig.battlePerfDebugEnabled;
            }

            if (category == "MISSION")
            {
                return RBMConfig.developerMode || RBMConfig.developerMeleeDebug || RBMConfig.developerRangedDebug || RBMConfig.battlePerfDebugEnabled;
            }

            return RBMConfig.developerMode;
        }
    }
}
