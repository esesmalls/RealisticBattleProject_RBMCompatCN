// CunningLords.Interaction.CunningLordsMenuViewModel
using System.Collections.Generic;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace RBMConfig
{
    internal class RBMConfigViewModel : ViewModel
    {
        public TextViewModel ThrustModifierText { get; }
        public SelectorVM<SelectorItemVM> ThrustModifier { get; }

        public TextViewModel SneakAttackInstaKillText { get; }
        public SelectorVM<SelectorItemVM> SneakAttackInstaKill { get; }

        public TextViewModel ArmorStatusUIEnabledText { get; }
        public SelectorVM<SelectorItemVM> ArmorStatusUIEnabled { get; }

        public TextViewModel RealisticArrowArcText { get; }
        public SelectorVM<SelectorItemVM> RealisticArrowArc { get; }

        public TextViewModel RbmAiAimCompensateBowCrossbowText { get; }
        public SelectorVM<SelectorItemVM> RbmAiAimCompensateBowCrossbow { get; }

        public TextViewModel RbmAiAimCompensateThrowingText { get; }
        public SelectorVM<SelectorItemVM> RbmAiAimCompensateThrowing { get; }

        public TextViewModel BowCrossbowSkillDrawTuningText { get; }
        public SelectorVM<SelectorItemVM> BowCrossbowSkillDrawTuning { get; }

        public TextViewModel HitStopEnabledText { get; }
        public SelectorVM<SelectorItemVM> HitStopEnabled { get; }

        public TextViewModel PostureSystemEnabledText { get; }
        public SelectorVM<SelectorItemVM> PostureSystemEnabled { get; }

        public TextViewModel StaminaSystemEnabledText { get; }
        public SelectorVM<SelectorItemVM> StaminaSystemEnabled { get; }

        public TextViewModel PlayerPostureMultiplierText { get; }
        public SelectorVM<SelectorItemVM> PlayerPostureMultiplier { get; }

        public TextViewModel PostureGUIEnabledText { get; }
        public SelectorVM<SelectorItemVM> PostureGUIEnabled { get; }

        public TextViewModel VanillaCombatAiText { get; }
        public SelectorVM<SelectorItemVM> VanillaCombatAi { get; }

        public TextViewModel ActiveTroopOverhaulText { get; }
        public SelectorVM<SelectorItemVM> ActiveTroopOverhaul { get; }

        public TextViewModel RangedReloadSpeedText { get; }
        public SelectorVM<SelectorItemVM> RangedReloadSpeed { get; }

        public TextViewModel PassiveShoulderShieldsText { get; }
        public SelectorVM<SelectorItemVM> PassiveShoulderShields { get; }

        public TextViewModel BetterArrowVisualsText { get; }
        public SelectorVM<SelectorItemVM> BetterArrowVisuals { get; }

        public TextViewModel RBMCombatEnabledText { get; }
        public SelectorVM<SelectorItemVM> RBMCombatEnabled { get; }

        public TextViewModel RBMAIEnabledText { get; }
        public SelectorVM<SelectorItemVM> RBMAIEnabled { get; }

        public TextViewModel WeaponSkillSpeedOverrideText { get; }
        public SelectorVM<SelectorItemVM> WeaponSkillSpeedOverride { get; }

        public TextViewModel RBMTournamentEnabledText { get; }
        public SelectorVM<SelectorItemVM> RBMTournamentEnabled { get; }

        public TextViewModel DebugLoggingEnabledText { get; }
        public SelectorVM<SelectorItemVM> DebugLoggingEnabled { get; }

        public TextViewModel DebugMeleeLoggingEnabledText { get; }
        public SelectorVM<SelectorItemVM> DebugMeleeLoggingEnabled { get; }

        public TextViewModel DebugRangedLoggingEnabledText { get; }
        public SelectorVM<SelectorItemVM> DebugRangedLoggingEnabled { get; }

        public TextViewModel BattlePerfDebugEnabledText { get; }
        public SelectorVM<SelectorItemVM> BattlePerfDebugEnabled { get; }

        public TextViewModel FireArchersCompatModeText { get; }
        public SelectorVM<SelectorItemVM> FireArchersCompatMode { get; }

        public TextViewModel FireArchersDebugLogText { get; }
        public SelectorVM<SelectorItemVM> FireArchersDebugLog { get; }

        public TextViewModel FireArchersBackingFieldRewriteText { get; }
        public SelectorVM<SelectorItemVM> FireArchersBackingFieldRewrite { get; }

        [DataSourceProperty]
        public string ThrustModifiert
        {
            get
            {
                return new TextObject("{=RBM_CON_021}Thrust weapon preference for AI (default at 0.05)").ToString();
            }
        }

        [DataSourceProperty]
        public string CancelText
        {
            get
            {
                return new TextObject("{=3CpNUnVl}Cancel").ToString();
            }
        }

        [DataSourceProperty]
        public string DoneText
        {
            get
            {
                return new TextObject("{=WiNRdfsm}Done").ToString();
            }
        }

        [DataSourceProperty]
        public string RBMCombatt
        {
            get
            {
                return new TextObject("{=RBM_CON_016}RBM Combat").ToString();
            }
        }

        [DataSourceProperty]
        public string RBMConft
        {
            get
            {
                return new TextObject("{=RBM_CON_020}RBM Configuration").ToString();
            }
        }

        [DataSourceProperty]
        public string ModuleStatust
        {
            get
            {
                return new TextObject("{=RBM_CON_017}Module Status").ToString();
            }
        }

        [DataSourceProperty]
        public string DebugLoggingt
        {
            get
            {
                return new TextObject("{=RBM_CON_038}General debug logging").ToString();
            }
        }

        [DataSourceProperty]
        public string DebugMeleeLoggingt
        {
            get
            {
                return new TextObject("{=RBM_CON_039}Melee combat debug logging").ToString();
            }
        }

        [DataSourceProperty]
        public string DebugRangedLoggingt
        {
            get
            {
                return new TextObject("{=RBM_CON_040}Ranged combat debug logging").ToString();
            }
        }

        [DataSourceProperty]
        public string BattlePerfLoggingt
        {
            get
            {
                return new TextObject("{=RBM_CON_041}Battle performance diagnostics log").ToString();
            }
        }

        [DataSourceProperty]
        public string FireArchersCompatModet
        {
            get
            {
                return new TextObject("{=RBM_CON_042}FireArchers compatibility mode").ToString();
            }
        }

        [DataSourceProperty]
        public string FireArchersDebugLogt
        {
            get
            {
                return new TextObject("{=RBM_CON_043}FireArchers compat debug logging").ToString();
            }
        }

        [DataSourceProperty]
        public string FireArchersBackingFieldRewritet
        {
            get
            {
                return new TextObject("{=RBM_CON_044}Runtime ammo backing-field rewrite").ToString();
            }
        }

        [DataSourceProperty]
        public string TroopOverhault
        {
            get
            {
                return new TextObject("{=RBM_CON_003}Troop Overhaul").ToString();
            }
        }

        [DataSourceProperty]
        public string Rangedspeedt
        {
            get
            {
                return new TextObject("{=RBM_CON_007}Ranged fire-rate changes").ToString();
            }
        }

        [DataSourceProperty]
        public string PassiveShieldt
        {
            get
            {
                return new TextObject("{=RBM_CON_008}Passive Shoulder Shields").ToString();
            }
        }

        [DataSourceProperty]
        public string BetterArrowst
        {
            get
            {
                return new TextObject("{=RBM_CON_009}Better Arrow Visuals").ToString();
            }
        }

        [DataSourceProperty]
        public string ArmorGUIt
        {
            get
            {
                return new TextObject("{=RBM_CON_010}Armor Status GUI").ToString();
            }
        }

        [DataSourceProperty]
        public string SneakAttackt
        {
            get
            {
                return new TextObject("{=RBM_CON_023}Sneak Attack Insta-Kill").ToString();
            }
        }

        [DataSourceProperty]
        public string RealArrowt
        {
            get
            {
                return new TextObject("{=RBM_CON_011}Realistic Arrow Arc").ToString();
            }
        }

        [DataSourceProperty]
        public string AiAimCompBowCrossbowt
        {
            get
            {
                return new TextObject("{=RBM_CON_036}AI bow/crossbow aim compensation").ToString();
            }
        }

        [DataSourceProperty]
        public string AiAimCompThrowingt
        {
            get
            {
                return new TextObject("{=RBM_CON_037}AI throwing aim compensation").ToString();
            }
        }

        [DataSourceProperty]
        public string BowCrossbowSkillDrawTuningt
        {
            get
            {
                return new TextObject("{=RBM_CON_047}Bow/crossbow skill vs difficulty").ToString();
            }
        }

        [DataSourceProperty]
        public string RBMAIt
        {
            get
            {
                return new TextObject("{=RBM_CON_018}Posture / Stamina").ToString();
            }
        }

        [DataSourceProperty]
        public string WeaponSkillSpeedt
        {
            get
            {
                return new TextObject("{=RBM_CON_034}RBM weapon skill to attack speed").ToString();
            }
        }

        [DataSourceProperty]
        public string HitStopt
        {
            get
            {
                return new TextObject("{=RBM_CON_022}Slow Motion in Combat").ToString();
            }
        }

        [DataSourceProperty]
        public string PostureSyst
        {
            get
            {
                return new TextObject("{=RBM_CON_012}Posture System").ToString();
            }
        }

        [DataSourceProperty]
        public string StaminaSyst
        {
            get
            {
                return new TextObject("{=RBM_CON_030}Stamina System (requires Posture)").ToString();
            }
        }

        [DataSourceProperty]
        public bool IsStaminaSelectable => PostureSystemEnabled.SelectedIndex == 1;

        [DataSourceProperty]
        public bool IsWeaponSkillSpeedOverrideSelectable => RBMAIEnabled != null && RBMAIEnabled.SelectedIndex == 1;

        private void OnPostureSystemChanged(SelectorVM<SelectorItemVM> selector)
        {
            if (StaminaSystemEnabled == null)
            {
                return;
            }
            if (selector.SelectedIndex == 0)
            {
                StaminaSystemEnabled.SelectedIndex = 0;
            }
            OnPropertyChanged("IsStaminaSelectable");
        }

        private void OnRBMAIEnabledChanged(SelectorVM<SelectorItemVM> selector)
        {
            OnPropertyChanged("IsWeaponSkillSpeedOverrideSelectable");
        }

        [DataSourceProperty]
        public string Playpost
        {
            get
            {
                return new TextObject("{=RBM_CON_013}Player Posture Multiplier").ToString();
            }
        }

        [DataSourceProperty]
        public string PostureGUIt
        {
            get
            {
                return new TextObject("{=RBM_CON_014}Posture GUI").ToString();
            }
        }

        [DataSourceProperty]
        public string Vanillat
        {
            get
            {
                return new TextObject("{=RBM_CON_015}Battlefield AI tactics removed").ToString();
            }
        }

        [DataSourceProperty]
        public string RBMTournament
        {
            get
            {
                return new TextObject("{=RBM_CON_019}RBM Tournament").ToString();
            }
        }

        public List<string> thrustModifierList = new List<string> { new TextObject("0.01").ToString(), new TextObject("0.05").ToString(), new TextObject("0.10").ToString(), new TextObject("0.15").ToString(),
                                                                new TextObject("0.20").ToString(), new TextObject("0.25").ToString(), new TextObject("0.30").ToString(), new TextObject("0.35").ToString(),
                                                                new TextObject("0.40").ToString(), new TextObject("0.45").ToString(), new TextObject("0.50").ToString(), new TextObject("0.55").ToString(),
                                                                new TextObject("0.60").ToString(), new TextObject("0.65").ToString(), new TextObject("0.70").ToString(), new TextObject("0.75").ToString(),
                                                                new TextObject("0.80").ToString(), new TextObject("0.85").ToString(), new TextObject("0.90").ToString(), new TextObject("0.95").ToString(),
                                                                new TextObject("1.00").ToString()};

        public RBMConfigViewModel()
        {
            RefreshValues();
            //RbmConfigData data;
            List<string> troopOverhaulOnOff = new List<string> { new TextObject("{=RBM_CON_001}Inactive").ToString(), new TextObject("{=RBM_CON_002}Active (Recommended)").ToString(), };
            ActiveTroopOverhaulText = new TextViewModel(new TextObject("{=RBM_CON_003}Troop Overhaul"));
            ActiveTroopOverhaul = new SelectorVM<SelectorItemVM>(troopOverhaulOnOff, 0, null);

            List<string> rangedReloadSpeed = new List<string> { new TextObject("{=RBM_CON_004}Disabled: vanilla bow/crossbow fire rate").ToString() };
            RangedReloadSpeedText = new TextViewModel(new TextObject("{=RBM_CON_007}Ranged fire-rate changes"));
            RangedReloadSpeed = new SelectorVM<SelectorItemVM>(rangedReloadSpeed, 0, null);

            List<string> passiveShoulderShields = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            PassiveShoulderShieldsText = new TextViewModel(new TextObject("{=RBM_CON_008}Passive Shoulder Shields"));
            PassiveShoulderShields = new SelectorVM<SelectorItemVM>(passiveShoulderShields, 0, null);

            List<string> betterArrowVisuals = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            BetterArrowVisualsText = new TextViewModel(new TextObject("{=RBM_CON_009}Better Arrow Visuals"));
            BetterArrowVisuals = new SelectorVM<SelectorItemVM>(betterArrowVisuals, 0, null);

            List<string> sneakAttackInstaKill = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            SneakAttackInstaKillText = new TextViewModel(new TextObject("{=RBM_CON_023}Sneak Attack Insta-Kill"));
            SneakAttackInstaKill = new SelectorVM<SelectorItemVM>(sneakAttackInstaKill, 0, null);

            List<string> armorStatusUIEnabled = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", };
            ArmorStatusUIEnabledText = new TextViewModel(new TextObject("{=RBM_CON_010}Armor Status GUI"));
            ArmorStatusUIEnabled = new SelectorVM<SelectorItemVM>(armorStatusUIEnabled, 0, null);

            List<string> realisticArrowArc = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString(), };
            RealisticArrowArcText = new TextViewModel(new TextObject("{=RBM_CON_011}Realistic Arrow Arc"));
            RealisticArrowArc = new SelectorVM<SelectorItemVM>(realisticArrowArc, 0, null);

            List<string> aimCompBowOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            RbmAiAimCompensateBowCrossbowText = new TextViewModel(new TextObject("{=RBM_CON_036}AI bow/crossbow aim compensation"));
            RbmAiAimCompensateBowCrossbow = new SelectorVM<SelectorItemVM>(aimCompBowOptions, 0, null);

            List<string> aimCompThrowOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            RbmAiAimCompensateThrowingText = new TextViewModel(new TextObject("{=RBM_CON_037}AI throwing aim compensation"));
            RbmAiAimCompensateThrowing = new SelectorVM<SelectorItemVM>(aimCompThrowOptions, 0, null);

            List<string> bowSkillDrawOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            BowCrossbowSkillDrawTuningText = new TextViewModel(new TextObject("{=RBM_CON_047}Bow/crossbow skill vs difficulty (range & equip draw stats)"));
            BowCrossbowSkillDrawTuning = new SelectorVM<SelectorItemVM>(bowSkillDrawOptions, 0, null);

            ThrustModifierText = new TextViewModel(new TextObject("{=RBM_CON_021}Thrust weapon preference for AI (default at 0.05)"));
            ThrustModifier = new SelectorVM<SelectorItemVM>(thrustModifierList, 0, null);

            int i = 0;
            foreach (var item in thrustModifierList)
            {
                if(float.Parse(item) == RBMConfig.ThrustMagnitudeModifier)
                {
                    ThrustModifier.SelectedIndex = i;
                    break;
                }
                i++;
            }

            if (RBMConfig.troopOverhaulActive)
            {
                ActiveTroopOverhaul.SelectedIndex = 1;
            }
            else
            {
                ActiveTroopOverhaul.SelectedIndex = 0;
            }

            RangedReloadSpeed.SelectedIndex = 0;

            if (RBMConfig.passiveShoulderShields)
            {
                PassiveShoulderShields.SelectedIndex = 1;
            }
            else
            {
                PassiveShoulderShields.SelectedIndex = 0;
            }

            if (RBMConfig.betterArrowVisuals)
            {
                BetterArrowVisuals.SelectedIndex = 1;
            }
            else
            {
                BetterArrowVisuals.SelectedIndex = 0;
            }

            SneakAttackInstaKill.SelectedIndex = RBMConfig.sneakAttackInstaKill ? 1 : 0;

            if (RBMConfig.armorStatusUIEnabled)
            {
                ArmorStatusUIEnabled.SelectedIndex = 1;
            }
            else
            {
                ArmorStatusUIEnabled.SelectedIndex = 0;
            }

            if (RBMConfig.realisticArrowArc)
            {
                RealisticArrowArc.SelectedIndex = 1;
            }
            else
            {
                RealisticArrowArc.SelectedIndex = 0;
            }

            RbmAiAimCompensateBowCrossbow.SelectedIndex = RBMConfig.rbmAiAimCompensateBowCrossbow ? 1 : 0;
            RbmAiAimCompensateThrowing.SelectedIndex = RBMConfig.rbmAiAimCompensateThrowing ? 1 : 0;
            BowCrossbowSkillDrawTuning.SelectedIndex = RBMConfig.rbmBowCrossbowSkillDrawTuning ? 1 : 0;

            List<string> hitStopOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            HitStopEnabledText = new TextViewModel(new TextObject("{=RBM_CON_022}Slow Motion in Combat"));
            HitStopEnabled = new SelectorVM<SelectorItemVM>(hitStopOptions, 0, null);

            List<string> postureOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            PostureSystemEnabledText = new TextViewModel(new TextObject("{=RBM_CON_012}Posture System"));
            PostureSystemEnabled = new SelectorVM<SelectorItemVM>(postureOptions, 0, OnPostureSystemChanged);

            List<string> staminaOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            StaminaSystemEnabledText = new TextViewModel(new TextObject("{=RBM_CON_030}Stamina System (requires Posture)"));
            StaminaSystemEnabled = new SelectorVM<SelectorItemVM>(staminaOptions, 0, null);

            List<string> playerPostureMultiplierOptions = new List<string> { "1x (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", "1.5x", "2x" };
            PlayerPostureMultiplierText = new TextViewModel(new TextObject("{=RBM_CON_013}Player Posture Multiplier"));
            PlayerPostureMultiplier = new SelectorVM<SelectorItemVM>(playerPostureMultiplierOptions, 0, null);

            List<string> postureGUIOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            PostureGUIEnabledText = new TextViewModel(new TextObject("{=RBM_CON_014}Posture GUI"));
            PostureGUIEnabled = new SelectorVM<SelectorItemVM>(postureGUIOptions, 0, null);

            List<string> vanillaCombatAiOptions = new List<string> { new TextObject("{=RBM_CON_031}Removed; vanilla battlefield AI is always used").ToString() };
            VanillaCombatAiText = new TextViewModel(new TextObject("{=RBM_CON_015}Battlefield AI tactics removed"));
            VanillaCombatAi = new SelectorVM<SelectorItemVM>(vanillaCombatAiOptions, 0, null);

            if (RBMConfig.playerPostureMultiplier == 1f)
            {
                PlayerPostureMultiplier.SelectedIndex = 0;
            }
            else if (RBMConfig.playerPostureMultiplier == 1.5f)
            {
                PlayerPostureMultiplier.SelectedIndex = 1;
            }
            else if (RBMConfig.playerPostureMultiplier == 2f)
            {
                PlayerPostureMultiplier.SelectedIndex = 2;
            }

            HitStopEnabled.SelectedIndex = RBMConfig.hitStopEnabled ? 1 : 0;

            if (RBMConfig.postureEnabled)
            {
                PostureSystemEnabled.SelectedIndex = 1;
            }
            else
            {
                PostureSystemEnabled.SelectedIndex = 0;
            }

            StaminaSystemEnabled.SelectedIndex = RBMConfig.staminaEnabled ? 1 : 0;

            if (RBMConfig.postureGUIEnabled)
            {
                PostureGUIEnabled.SelectedIndex = 1;
            }
            else
            {
                PostureGUIEnabled.SelectedIndex = 0;
            }

            VanillaCombatAi.SelectedIndex = 0;

            List<string> rbmCombatEnabledOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            RBMCombatEnabledText = new TextViewModel(new TextObject("{=RBM_CON_016}RBM Combat"));
            RBMCombatEnabled = new SelectorVM<SelectorItemVM>(rbmCombatEnabledOptions, 0, null);

            List<string> weaponSkillSpeedOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            WeaponSkillSpeedOverrideText = new TextViewModel(new TextObject("{=RBM_CON_034}RBM weapon skill to attack speed"));
            WeaponSkillSpeedOverride = new SelectorVM<SelectorItemVM>(weaponSkillSpeedOptions, 0, null);

            List<string> rbmAiEnabledOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " " + new TextObject("{=RBM_CON_032}(Posture/Stamina only)").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            RBMAIEnabledText = new TextViewModel(new TextObject("{=RBM_CON_018}Posture / Stamina"));
            RBMAIEnabled = new SelectorVM<SelectorItemVM>(rbmAiEnabledOptions, 0, OnRBMAIEnabledChanged);

            List<string> rbmTournamentEnabledOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString(), new TextObject("{=tsPjK1Ke}Enabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")" };
            RBMTournamentEnabledText = new TextViewModel(new TextObject("{=RBM_CON_019}RBM Tournament"));
            RBMTournamentEnabled = new SelectorVM<SelectorItemVM>(rbmTournamentEnabledOptions, 0, null);

            List<string> debugLoggingOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            DebugLoggingEnabledText = new TextViewModel(new TextObject("{=RBM_CON_038}General debug logging"));
            DebugLoggingEnabled = new SelectorVM<SelectorItemVM>(debugLoggingOptions, 0, null);

            List<string> debugMeleeOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            DebugMeleeLoggingEnabledText = new TextViewModel(new TextObject("{=RBM_CON_039}Melee combat debug logging"));
            DebugMeleeLoggingEnabled = new SelectorVM<SelectorItemVM>(debugMeleeOptions, 0, null);

            List<string> debugRangedOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            DebugRangedLoggingEnabledText = new TextViewModel(new TextObject("{=RBM_CON_040}Ranged combat debug logging"));
            DebugRangedLoggingEnabled = new SelectorVM<SelectorItemVM>(debugRangedOptions, 0, null);

            List<string> battlePerfDebugOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            BattlePerfDebugEnabledText = new TextViewModel(new TextObject("{=RBM_CON_041}Battle performance diagnostics log"));
            BattlePerfDebugEnabled = new SelectorVM<SelectorItemVM>(battlePerfDebugOptions, 0, null);

            List<string> fireArchersCompatModeOptions = new List<string>
            {
                new TextObject("{=RBM_CON_045}STP only (do not extend signal/whistling/smoke to RBM ammo IDs)").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")",
                new TextObject("{=RBM_CON_046}Extend to RBM ammo IDs (fire/signal/whistling/smoke)").ToString()
            };
            FireArchersCompatModeText = new TextViewModel(new TextObject("{=RBM_CON_042}FireArchers compatibility mode"));
            FireArchersCompatMode = new SelectorVM<SelectorItemVM>(fireArchersCompatModeOptions, 0, null);

            List<string> fireArchersDebugLogOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            FireArchersDebugLogText = new TextViewModel(new TextObject("{=RBM_CON_043}FireArchers compat debug logging"));
            FireArchersDebugLog = new SelectorVM<SelectorItemVM>(fireArchersDebugLogOptions, 0, null);

            List<string> fireArchersBackingFieldRewriteOptions = new List<string> { new TextObject("{=1JlzQIXE}Disabled").ToString() + " (" + new TextObject("{=fMSYE6Ii}Default").ToString() + ")", new TextObject("{=tsPjK1Ke}Enabled").ToString() };
            FireArchersBackingFieldRewriteText = new TextViewModel(new TextObject("{=RBM_CON_044}Runtime ammo backing-field rewrite"));
            FireArchersBackingFieldRewrite = new SelectorVM<SelectorItemVM>(fireArchersBackingFieldRewriteOptions, 0, null);

            if (RBMConfig.rbmCombatEnabled)
            {
                RBMCombatEnabled.SelectedIndex = 1;
            }
            else
            {
                RBMCombatEnabled.SelectedIndex = 0;
            }

            if (RBMConfig.rbmAiEnabled)
            {
                RBMAIEnabled.SelectedIndex = 1;
            }
            else
            {
                RBMAIEnabled.SelectedIndex = 0;
            }

            if (RBMConfig.rbmAiWeaponSkillSpeedOverride)
            {
                WeaponSkillSpeedOverride.SelectedIndex = 1;
            }
            else
            {
                WeaponSkillSpeedOverride.SelectedIndex = 0;
            }

            if (RBMConfig.rbmTournamentEnabled)
            {
                RBMTournamentEnabled.SelectedIndex = 1;
            }
            else
            {
                RBMTournamentEnabled.SelectedIndex = 0;
            }

            DebugLoggingEnabled.SelectedIndex = RBMConfig.developerMode ? 1 : 0;
            DebugMeleeLoggingEnabled.SelectedIndex = RBMConfig.developerMeleeDebug ? 1 : 0;
            DebugRangedLoggingEnabled.SelectedIndex = RBMConfig.developerRangedDebug ? 1 : 0;
            BattlePerfDebugEnabled.SelectedIndex = RBMConfig.battlePerfDebugEnabled ? 1 : 0;
            FireArchersDebugLog.SelectedIndex = RBMConfig.fireArchersDebugLog ? 1 : 0;
            FireArchersBackingFieldRewrite.SelectedIndex = RBMConfig.rbmCombatRangedMissileBackingFieldRewrite ? 1 : 0;
            FireArchersCompatMode.SelectedIndex = RBMConfig.fireArchersCompatMode == "1" ? 1 : 0;

            OnPropertyChanged("IsWeaponSkillSpeedOverrideSelectable");
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
        }

        private void ExecuteDone()
        {
            if (ActiveTroopOverhaul.SelectedIndex == 0)
            {
                RBMConfig.troopOverhaulActive = false;
            }
            if (ActiveTroopOverhaul.SelectedIndex == 1)
            {
                RBMConfig.troopOverhaulActive = true;
            }

            RBMConfig.realisticRangedReload = "0";

            if (PassiveShoulderShields.SelectedIndex == 0)
            {
                RBMConfig.passiveShoulderShields = false;
            }
            if (PassiveShoulderShields.SelectedIndex == 1)
            {
                RBMConfig.passiveShoulderShields = true;
            }

            if (BetterArrowVisuals.SelectedIndex == 0)
            {
                RBMConfig.betterArrowVisuals = false;
            }
            if (BetterArrowVisuals.SelectedIndex == 1)
            {
                RBMConfig.betterArrowVisuals = true;
            }

            RBMConfig.sneakAttackInstaKill = SneakAttackInstaKill.SelectedIndex == 1;

            if (ArmorStatusUIEnabled.SelectedIndex == 0)
            {
                RBMConfig.armorStatusUIEnabled = false;
            }
            if (ArmorStatusUIEnabled.SelectedIndex == 1)
            {
                RBMConfig.armorStatusUIEnabled = true;
            }

            if (RealisticArrowArc.SelectedIndex == 0)
            {
                RBMConfig.realisticArrowArc = false;
            }
            if (RealisticArrowArc.SelectedIndex == 1)
            {
                RBMConfig.realisticArrowArc = true;
            }

            RBMConfig.rbmAiAimCompensateBowCrossbow = RbmAiAimCompensateBowCrossbow.SelectedIndex == 1;
            RBMConfig.rbmAiAimCompensateThrowing = RbmAiAimCompensateThrowing.SelectedIndex == 1;
            RBMConfig.rbmBowCrossbowSkillDrawTuning = BowCrossbowSkillDrawTuning.SelectedIndex == 1;

            var newThrustModifier = float.Parse(thrustModifierList[ThrustModifier.SelectedIndex]);
            RBMConfig.ThrustMagnitudeModifier = newThrustModifier;
            RBMConfig.OneHandedThrustDamageBonus = 1f / newThrustModifier;
            RBMConfig.TwoHandedThrustDamageBonus = 1f / newThrustModifier;

            RBMConfig.hitStopEnabled = HitStopEnabled.SelectedIndex == 1;

            if (PostureSystemEnabled.SelectedIndex == 0)
            {
                RBMConfig.postureEnabled = false;
            }
            if (PostureSystemEnabled.SelectedIndex == 1)
            {
                RBMConfig.postureEnabled = true;
            }

            RBMConfig.staminaEnabled = StaminaSystemEnabled.SelectedIndex == 1;

            if (PlayerPostureMultiplier.SelectedIndex == 0)
            {
                RBMConfig.playerPostureMultiplier = 1f;
            }
            else if (PlayerPostureMultiplier.SelectedIndex == 1)
            {
                RBMConfig.playerPostureMultiplier = 1.5f;
            }
            else if (PlayerPostureMultiplier.SelectedIndex == 2)
            {
                RBMConfig.playerPostureMultiplier = 2f;
            }

            if (PostureGUIEnabled.SelectedIndex == 0)
            {
                RBMConfig.postureGUIEnabled = false;
            }
            if (PostureGUIEnabled.SelectedIndex == 1)
            {
                RBMConfig.postureGUIEnabled = true;
            }

            RBMConfig.vanillaCombatAi = true;

            if (RBMCombatEnabled.SelectedIndex == 0)
            {
                RBMConfig.rbmCombatEnabled = false;
            }
            if (RBMCombatEnabled.SelectedIndex == 1)
            {
                RBMConfig.rbmCombatEnabled = true;
            }

            if (RBMAIEnabled.SelectedIndex == 0)
            {
                RBMConfig.rbmAiEnabled = false;
            }
            if (RBMAIEnabled.SelectedIndex == 1)
            {
                RBMConfig.rbmAiEnabled = true;
            }

            RBMConfig.rbmAiWeaponSkillSpeedOverride = WeaponSkillSpeedOverride.SelectedIndex == 1;

            if (RBMTournamentEnabled.SelectedIndex == 0)
            {
                RBMConfig.rbmTournamentEnabled = false;
            }
            if (RBMTournamentEnabled.SelectedIndex == 1)
            {
                RBMConfig.rbmTournamentEnabled = true;
            }

            RBMConfig.developerMode = DebugLoggingEnabled.SelectedIndex == 1;
            RBMConfig.developerMeleeDebug = DebugMeleeLoggingEnabled.SelectedIndex == 1;
            RBMConfig.developerRangedDebug = DebugRangedLoggingEnabled.SelectedIndex == 1;
            RBMConfig.battlePerfDebugEnabled = BattlePerfDebugEnabled.SelectedIndex == 1;
            RBMConfig.fireArchersDebugLog = FireArchersDebugLog.SelectedIndex == 1;
            RBMConfig.rbmCombatRangedMissileBackingFieldRewrite = FireArchersBackingFieldRewrite.SelectedIndex == 1;
            RBMConfig.fireArchersCompatMode = FireArchersCompatMode.SelectedIndex == 1 ? "1" : "0";

            RBMConfig.saveXmlConfig();
            //RBMConfig.parseXmlConfig();
            TaleWorlds.ScreenSystem.ScreenManager.PopScreen();
        }

        private void ExecuteCancel()
        {
            TaleWorlds.ScreenSystem.ScreenManager.PopScreen();
        }
    }
}