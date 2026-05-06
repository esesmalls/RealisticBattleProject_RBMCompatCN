using HarmonyLib;
using Helpers;
using SandBox.GameComponents;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMAI
{
    /// <summary>
    /// Compat build: the full AgentAi file is not included in this project; this class replaces
    /// SandboxAgentStatCalculateModel.SetWeaponSkillEffectsOnAgent for RBM melee ready-speed skill scaling.
    /// </summary>
    [HarmonyPatch(typeof(SandboxAgentStatCalculateModel))]
    [HarmonyPatch("SetWeaponSkillEffectsOnAgent")]
    internal static class SetWeaponSkillEffectsOnAgentPatch
    {
        private static int _lastMainAgentSpeedLogSecond = -1;

        private static void AddToStat(ref ExplainedNumber stat, EffectIncrementType effectIncrementType, float number, TextObject text)
        {
            switch (effectIncrementType)
            {
                case EffectIncrementType.Add:
                    stat.Add(number, text);
                    break;

                case EffectIncrementType.AddFactor:
                    stat.AddFactor(number, text);
                    break;
            }
        }

        private static void AddBowReadySpeedBonus(CharacterObject characterObject, ref ExplainedNumber stat)
        {
            string[] names = { "BowDrawingSpeed", "BowDrawSpeed", "BowSpeed" };
            foreach (string name in names)
            {
                PropertyInfo p = typeof(DefaultSkillEffects).GetProperty(name, BindingFlags.Public | BindingFlags.Static);
                if (p?.GetValue(null, null) is SkillEffect effect)
                {
                    SkillHelper.AddSkillBonusForCharacter(effect, characterObject, ref stat);
                    return;
                }
            }
        }

        private static bool Prefix(ref SandboxAgentStatCalculateModel __instance, ref Agent agent, ref AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
        {
            CharacterObject characterObject = agent.Character as CharacterObject;
            float swingSpeedMultiplier = agentDrivenProperties.SwingSpeedMultiplier;
            float thrustOrRangedReadySpeedMultiplier = agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier;
            float reloadSpeed = agentDrivenProperties.ReloadSpeed;
            if (characterObject != null && equippedWeaponComponent != null)
            {
                int effectiveSkill = __instance.GetEffectiveSkill(agent, equippedWeaponComponent.RelevantSkill);
                ExplainedNumber stat = new ExplainedNumber(swingSpeedMultiplier);
                ExplainedNumber stat2 = new ExplainedNumber(thrustOrRangedReadySpeedMultiplier);
                ExplainedNumber stat3 = new ExplainedNumber(reloadSpeed);
                if (equippedWeaponComponent.RelevantSkill == DefaultSkills.OneHanded)
                {
                    if (effectiveSkill > 150)
                    {
                        effectiveSkill = 150;
                    }
                    float skillEffectValue = DefaultSkillEffects.OneHandedSpeed.GetSkillEffectValue(effectiveSkill);
                    AddToStat(ref stat, DefaultSkillEffects.OneHandedSpeed.IncrementType, skillEffectValue, stat.IncludeDescriptions ? GameTexts.FindText("role", DefaultSkillEffects.OneHandedSpeed.Role.ToString()) : null);
                    AddToStat(ref stat2, DefaultSkillEffects.OneHandedSpeed.IncrementType, skillEffectValue, stat2.IncludeDescriptions ? GameTexts.FindText("role", DefaultSkillEffects.OneHandedSpeed.Role.ToString()) : null);
                }
                else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.TwoHanded)
                {
                    if (effectiveSkill > 150)
                    {
                        effectiveSkill = 150;
                    }
                    float skillEffectValue = DefaultSkillEffects.TwoHandedSpeed.GetSkillEffectValue(effectiveSkill);
                    AddToStat(ref stat, DefaultSkillEffects.TwoHandedSpeed.IncrementType, skillEffectValue, stat.IncludeDescriptions ? GameTexts.FindText("role", DefaultSkillEffects.TwoHandedSpeed.Role.ToString()) : null);
                    AddToStat(ref stat2, DefaultSkillEffects.TwoHandedSpeed.IncrementType, skillEffectValue, stat2.IncludeDescriptions ? GameTexts.FindText("role", DefaultSkillEffects.TwoHandedSpeed.Role.ToString()) : null);
                }
                else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Polearm)
                {
                    if (effectiveSkill > 150)
                    {
                        effectiveSkill = 150;
                    }
                    float skillEffectValue = DefaultSkillEffects.PolearmSpeed.GetSkillEffectValue(effectiveSkill);
                    AddToStat(ref stat, DefaultSkillEffects.PolearmSpeed.IncrementType, skillEffectValue, stat.IncludeDescriptions ? GameTexts.FindText("role", DefaultSkillEffects.OneHandedSpeed.Role.ToString()) : null);
                    AddToStat(ref stat2, DefaultSkillEffects.PolearmSpeed.IncrementType, skillEffectValue, stat2.IncludeDescriptions ? GameTexts.FindText("role", DefaultSkillEffects.OneHandedSpeed.Role.ToString()) : null);
                }
                else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Crossbow)
                {
                    SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.CrossbowReloadSpeed, characterObject, ref stat3);
                }
                else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Bow)
                {
                    AddBowReadySpeedBonus(characterObject, ref stat2);
                }
                else if (equippedWeaponComponent.RelevantSkill == DefaultSkills.Throwing)
                {
                    SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.ThrowingSpeed, characterObject, ref stat2);
                }
                agentDrivenProperties.SwingSpeedMultiplier = stat.ResultNumber;
                agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = stat2.ResultNumber;
                agentDrivenProperties.ReloadSpeed = stat3.ResultNumber;

                if (RBMConfig.RBMConfig.developerMeleeDebug && agent != null && agent.IsMainAgent)
                {
                    int currentSecond = Mission.Current != null ? (int)Mission.Current.CurrentTime : -1;
                    if (currentSecond != _lastMainAgentSpeedLogSecond)
                    {
                        _lastMainAgentSpeedLogSecond = currentSecond;
                        RBMConfig.SelectiveDebug.Log(
                            "COMBAT_SPEED",
                            "MainAgent skillCurve: skill=" + effectiveSkill +
                            ", relevantSkill=" + equippedWeaponComponent.RelevantSkill +
                            ", weaponClass=" + equippedWeaponComponent.WeaponClass +
                            ", swingMul=" + agentDrivenProperties.SwingSpeedMultiplier.ToString("F3") +
                            ", thrustReadyMul=" + agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier.ToString("F3") +
                            ", reloadMul=" + agentDrivenProperties.ReloadSpeed.ToString("F3"));
                    }
                }
            }

            return false;
        }
    }
}
