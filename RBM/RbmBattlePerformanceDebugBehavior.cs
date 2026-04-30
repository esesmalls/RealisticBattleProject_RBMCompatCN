using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBM
{
    /// <summary>
    /// When battle performance diagnostics are enabled in config, periodically appends battle performance and context lines to rbm_compat_debug.log (category PERF).
    /// </summary>
    public sealed class RbmBattlePerformanceDebugBehavior : MissionLogic
    {
        private const float LogIntervalSeconds = 5f;
        private const float ApplicationFrameSmoothing = 0.06f;

        private float _untilNextLog;
        private float _missionDtAccumulator;
        private int _missionTickCount;
        private TimeSpan _lastProcessCpu;
        private DateTime _lastWallUtc;
        private bool _haveCpuBaseline;

        private static string _cachedDeclaredVersion;

        public static float SmoothedApplicationFrameSeconds { get; private set; }

        public static void RecordApplicationFrame(float dt)
        {
            if (!RBMConfig.RBMConfig.battlePerfDebugEnabled || dt <= 0f || dt > 0.5f)
            {
                return;
            }

            float a = ApplicationFrameSmoothing;
            if (SmoothedApplicationFrameSeconds <= 0f)
            {
                SmoothedApplicationFrameSeconds = dt;
            }
            else
            {
                SmoothedApplicationFrameSeconds = SmoothedApplicationFrameSeconds * (1f - a) + dt * a;
            }
        }

        public static void ResetStatics()
        {
            SmoothedApplicationFrameSeconds = 0f;
            _cachedDeclaredVersion = null;
        }

        public override void OnBehaviorInitialize()
        {
            base.OnBehaviorInitialize();
            _untilNextLog = 1f;
            _missionDtAccumulator = 0f;
            _missionTickCount = 0;
            _haveCpuBaseline = false;
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            if (!RBMConfig.RBMConfig.battlePerfDebugEnabled || Mission == null)
            {
                return;
            }

            _missionDtAccumulator += dt;
            _missionTickCount++;

            _untilNextLog -= dt;
            if (_untilNextLog > 0f)
            {
                return;
            }

            _untilNextLog = LogIntervalSeconds;
            FlushPerfLog();
        }

        protected override void OnEndMission()
        {
            ResetStatics();
            base.OnEndMission();
        }

        private void FlushPerfLog()
        {
            Mission m = Mission;
            if (m == null)
            {
                return;
            }

            float missionAvgDt = _missionTickCount > 0 ? _missionDtAccumulator / _missionTickCount : 0f;
            float missionFpsEst = missionAvgDt > 1e-5f ? 1f / missionAvgDt : 0f;
            _missionDtAccumulator = 0f;
            _missionTickCount = 0;

            float appFpsEst = SmoothedApplicationFrameSeconds > 1e-5f ? 1f / SmoothedApplicationFrameSeconds : 0f;

            string cpuPart = SampleProcessCpu();

            int total = 0, active = 0, mounts = 0, humans = 0;
            int attacker = 0, defender = 0, noTeam = 0;
            Dictionary<string, int> cultureCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (Agent agent in m.Agents)
            {
                total++;
                if (!agent.IsActive())
                {
                    continue;
                }

                active++;
                if (agent.IsMount)
                {
                    mounts++;
                }
                else
                {
                    humans++;
                }

                Team t = agent.Team;
                if (t == null)
                {
                    noTeam++;
                }
                else if (t.Side == BattleSideEnum.Attacker)
                {
                    attacker++;
                }
                else if (t.Side == BattleSideEnum.Defender)
                {
                    defender++;
                }
                else
                {
                    noTeam++;
                }

                if (!agent.IsMount && agent.Character != null)
                {
                    string key = "?";
                    if (agent.Character is CharacterObject co)
                    {
                        key = co.Culture?.StringId;
                        if (string.IsNullOrEmpty(key))
                        {
                            key = co.StringId;
                        }
                    }
                    else
                    {
                        key = agent.Character.StringId;
                    }

                    if (string.IsNullOrEmpty(key))
                    {
                        key = "?";
                    }

                    if (!cultureCounts.TryGetValue(key, out int c))
                    {
                        cultureCounts[key] = 1;
                    }
                    else
                    {
                        cultureCounts[key] = c + 1;
                    }
                }
            }

            string cultureSummary = BuildCultureSummary(cultureCounts);

            string declaredVer = GetDeclaredModuleVersion();
            string asmVer = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "?";

            string sceneLower = m.SceneName?.ToLowerInvariant() ?? "";
            string battleFlags =
                "mode=" + m.Mode +
                ",field=" + m.IsFieldBattle +
                ",siege=" + m.IsSiegeBattle +
                ",naval=" + m.IsNavalBattle +
                ",sceneLikeHideout=" + (sceneLower.Contains("hideout") || sceneLower.Contains("bandit"));

            long heapMb = GC.GetTotalMemory(false) / (1024 * 1024);

            RBMConfig.SelectiveDebug.Log(
                "PERF",
                "battlePerf: moduleId=" + SubModule.ModuleId +
                ", declaredVersion=" + declaredVer +
                ", assemblyVersion=" + asmVer +
                ", rbmCombat=" + RBMConfig.RBMConfig.rbmCombatEnabled +
                ", rbmAi=" + RBMConfig.RBMConfig.rbmAiEnabled +
                ", missionTime=" + m.CurrentTime.ToString("F1") +
                ", scene=" + (m.SceneName ?? "?") +
                ", teamAI=" + m.MissionTeamAIType +
                ", battleFlags=" + battleFlags +
                ", agentsTotal=" + total +
                ", agentsActive=" + active +
                ", humans=" + humans +
                ", mounts=" + mounts +
                ", sideAttacker=" + attacker +
                ", sideDefender=" + defender +
                ", sideOther=" + noTeam +
                ", cultures=" + cultureSummary +
                ", missionTickAvgMs=" + (missionAvgDt * 1000f).ToString("F2") +
                ", missionFpsEst=" + missionFpsEst.ToString("F1") +
                ", appFrameSmoothMs=" + (SmoothedApplicationFrameSeconds * 1000f).ToString("F2") +
                ", appFpsEst=" + appFpsEst.ToString("F1") +
                ", " + cpuPart +
                ", managedHeapMB=" + heapMb +
                ", note=missionFps from Mission tick dt; appFps from MBSubModule OnApplicationTick dt (approximates UI thread frame pacing); GPU not exposed here");
        }

        private string SampleProcessCpu()
        {
            try
            {
                Process p = Process.GetCurrentProcess();
                p.Refresh();
                TimeSpan cpu = p.TotalProcessorTime;
                DateTime wall = DateTime.UtcNow;
                if (!_haveCpuBaseline)
                {
                    _lastProcessCpu = cpu;
                    _lastWallUtc = wall;
                    _haveCpuBaseline = true;
                    return "procCpu=n/a(firstSample)";
                }

                double wallSec = (wall - _lastWallUtc).TotalSeconds;
                double cpuSec = (cpu - _lastProcessCpu).TotalSeconds;
                _lastProcessCpu = cpu;
                _lastWallUtc = wall;
                if (wallSec < 0.05)
                {
                    return "procCpu=n/a";
                }

                double ratio = cpuSec / wallSec;
                double spreadPct = ratio / Math.Max(1, Environment.ProcessorCount) * 100.0;
                return "procCpuSecPerWallSec=" + ratio.ToString("F3") + ",procCpuSpreadPct=" + spreadPct.ToString("F1");
            }
            catch
            {
                return "procCpu=n/a";
            }
        }

        private static string BuildCultureSummary(Dictionary<string, int> cultureCounts)
        {
            if (cultureCounts.Count == 0)
            {
                return "-";
            }

            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(cultureCounts);
            list.Sort((a, b) => b.Value.CompareTo(a.Value));
            StringBuilder sb = new StringBuilder();
            int max = Math.Min(8, list.Count);
            for (int i = 0; i < max; i++)
            {
                if (i > 0)
                {
                    sb.Append('|');
                }

                sb.Append(list[i].Key);
                sb.Append(':');
                sb.Append(list[i].Value);
            }

            if (list.Count > max)
            {
                sb.Append("|+");
                sb.Append((list.Count - max).ToString());
            }

            return sb.ToString();
        }

        private static string GetDeclaredModuleVersion()
        {
            if (_cachedDeclaredVersion != null)
            {
                return _cachedDeclaredVersion;
            }

            try
            {
                string asmPath = Assembly.GetExecutingAssembly().Location;
                string clientDir = Path.GetDirectoryName(asmPath);
                if (string.IsNullOrEmpty(clientDir))
                {
                    _cachedDeclaredVersion = "?";
                    return _cachedDeclaredVersion;
                }

                DirectoryInfo client = new DirectoryInfo(clientDir);
                string moduleRoot = client.Parent?.Parent?.FullName;
                if (string.IsNullOrEmpty(moduleRoot))
                {
                    _cachedDeclaredVersion = "?";
                    return _cachedDeclaredVersion;
                }

                string xmlPath = Path.Combine(moduleRoot, "SubModule.xml");
                if (!File.Exists(xmlPath))
                {
                    _cachedDeclaredVersion = "?";
                    return _cachedDeclaredVersion;
                }

                XmlDocument doc = new XmlDocument();
                doc.Load(xmlPath);
                XmlNode ver = doc.SelectSingleNode("/Module/Version");
                string val = ver?.Attributes?["value"]?.Value;
                _cachedDeclaredVersion = string.IsNullOrEmpty(val) ? "?" : val.Trim();
            }
            catch
            {
                _cachedDeclaredVersion = "?";
            }

            return _cachedDeclaredVersion;
        }
    }
}
