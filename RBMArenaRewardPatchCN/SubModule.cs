using HarmonyLib;
using SandBox.Tournaments;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace RBMArenaRewardPatchCN
{
    public class SubModule : MBSubModuleBase
    {
        private static readonly Harmony Harmony = new Harmony("rbm.compatcn.arena.reward.patch");

        protected override void OnSubModuleLoad()
        {
            ArenaRewardDebug.Initialize();
            Harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        protected override void OnSubModuleUnloaded()
        {
            Harmony.UnpatchAll(Harmony.Id);
        }
    }

    public static class ArenaRewardDebug
    {
        private static readonly string LogDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mount and Blade II Bannerlord", "RBMArenaRewardPatchCN");
        private static readonly string LogPath = Path.Combine(LogDirectory, "arena_reward_patch.log");

        public static void Initialize()
        {
            Log("RBMArenaRewardPatchCN loaded.");
        }

        public static void Log(string message)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + message;
            Debug.Print("[RBMArenaRewardPatchCN] " + message);

            try
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
            catch
            {
                // Debug logging should never affect tournament reward flow.
            }
        }

        public static string DescribeItem(ItemObject item)
        {
            if (item == null)
            {
                return "<null>";
            }

            string name = item.Name != null ? item.Name.ToString() : "<no name>";
            return item.StringId + " | " + name + " | tier=" + (int)item.Tier + " | type=" + item.Type;
        }
    }

    internal static class TournamentRewardRules
    {
        public static int CalculatePlayerTournamentTier()
        {
            int levelTier = MathF.Min(MathF.Max(MathF.Ceiling(((float)CharacterObject.PlayerCharacter.Level - 5f) / 5f), 0), Campaign.Current.Models.CharacterStatsModel.MaxCharacterTier);
            Equipment equipment = CharacterObject.PlayerCharacter.RandomBattleEquipment;
            float armorTierSum = 0f;
            int armorCount = 0;

            for (EquipmentIndex index = EquipmentIndex.ArmorItemBeginSlot; index < EquipmentIndex.ArmorItemEndSlot; index++)
            {
                if (!equipment[index].IsEmpty && equipment[index].Item != null)
                {
                    armorTierSum += equipment[index].Item.Tierf;
                    armorCount++;
                }
            }

            int armorTier = armorCount > 0 ? MathF.Round(armorTierSum / armorCount) : 0;
            return MBMath.ClampInt(levelTier > armorTier ? levelTier : armorTier, 1, 6);
        }

        public static ItemObject SelectPrize(Town town)
        {
            if (town == null)
            {
                return null;
            }

            CultureObject culture = town.Culture;
            int playerTier = CalculatePlayerTournamentTier();
            List<ItemObject> candidates = new List<ItemObject>();

            foreach (ItemObject item in Items.All)
            {
                if (item.NotMerchandise || item.IsCraftedByPlayer || item.Culture != culture)
                {
                    continue;
                }

                bool validType = item.Type == ItemObject.ItemTypeEnum.Bow ||
                                 item.Type == ItemObject.ItemTypeEnum.Crossbow ||
                                 item.Type == ItemObject.ItemTypeEnum.Shield ||
                                 item.IsCraftedWeapon ||
                                 item.IsMountable ||
                                 item.ArmorComponent != null;

                if (validType && (playerTier >= 5 ? (int)item.Tier >= playerTier - 1 : (int)item.Tier == playerTier))
                {
                    candidates.Add(item);
                }
            }

            return candidates.Count > 0 ? candidates.GetRandomElement() : null;
        }

        public static EquipmentElement ApplyPrizeModifier(ItemObject prize)
        {
            EquipmentElement element = new EquipmentElement(prize);
            IReadOnlyList<ItemModifier> modifiers = element.Item?.ItemComponent?.ItemModifierGroup?.ItemModifiers;
            if (modifiers == null || modifiers.Count == 0)
            {
                return element;
            }

            foreach (ItemModifier modifier in modifiers)
            {
                if (modifier.ProductionDropScore <= 0 || modifier.PriceMultiplier < 1f)
                {
                    continue;
                }

                float randomFloat = MBRandom.RandomFloat * 100f;
                int roll = 100 - MathF.Round(randomFloat);
                int rollNeeded = 100 - MathF.Round(modifier.ProductionDropScore);
                if (roll >= rollNeeded)
                {
                    MBTextManager.SetTextVariable("Name", modifier.Name);
                    MBTextManager.SetTextVariable("Roll", roll);
                    MBTextManager.SetTextVariable("Need", rollNeeded);
                    InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=RBM_TOU_003}Congratulations, you successfully rolled for {Name} item modifier, rolled:{Roll} needed: {Need}").ToString()));
                    element.SetModifier(modifier);
                    break;
                }
            }

            return element;
        }
    }

    [HarmonyPatch(typeof(TournamentManager), "GivePrizeToWinner")]
    internal static class TournamentManagerGivePrizeToWinnerPatch
    {
        private sealed class AwardState
        {
            public ItemObject OriginalPrize;
            public ItemObject RbmPrize;
            public int OriginalPrizeCountBefore;
            public int RbmPrizeCountBefore;
        }

        private static readonly Dictionary<TournamentGame, AwardState> AwardStates = new Dictionary<TournamentGame, AwardState>();

        [HarmonyPriority(Priority.Last)]
        private static void Prefix(TournamentGame tournament, Hero winner)
        {
            if (tournament == null || winner?.PartyBelongedTo != MobileParty.MainParty)
            {
                return;
            }

            AwardState state = new AwardState
            {
                OriginalPrize = tournament.Prize,
                RbmPrize = TournamentRewardRules.SelectPrize(tournament.Town)
            };

            if (state.OriginalPrize != null)
            {
                state.OriginalPrizeCountBefore = MobileParty.MainParty.ItemRoster.GetItemNumber(state.OriginalPrize);
            }
            if (state.RbmPrize != null)
            {
                state.RbmPrizeCountBefore = MobileParty.MainParty.ItemRoster.GetItemNumber(state.RbmPrize);
            }

            AwardStates[tournament] = state;
            ArenaRewardDebug.Log("GivePrizeToWinner Prefix: town=" + (tournament.Town?.StringId ?? "<null>") +
                                 ", winner=" + (winner.StringId ?? "<null>") +
                                 ", originalPrize=" + ArenaRewardDebug.DescribeItem(state.OriginalPrize) +
                                 ", rbmPrize=" + ArenaRewardDebug.DescribeItem(state.RbmPrize));
        }

        [HarmonyPriority(Priority.Last)]
        private static void Postfix(TournamentGame tournament, Hero winner)
        {
            if (tournament == null || winner == null)
            {
                return;
            }

            if (winner.PartyBelongedTo != MobileParty.MainParty)
            {
                return;
            }

            AwardState state;
            if (!AwardStates.TryGetValue(tournament, out state))
            {
                state = new AwardState
                {
                    OriginalPrize = tournament.Prize,
                    RbmPrize = TournamentRewardRules.SelectPrize(tournament.Town)
                };
            }
            AwardStates.Remove(tournament);

            int originalPrizeCountAfter = state.OriginalPrize != null ? MobileParty.MainParty.ItemRoster.GetItemNumber(state.OriginalPrize) : 0;
            ArenaRewardDebug.Log("GivePrizeToWinner Postfix before RBM award: originalPrize=" + ArenaRewardDebug.DescribeItem(state.OriginalPrize) +
                                 ", originalCountBefore=" + state.OriginalPrizeCountBefore +
                                 ", originalCountAfter=" + originalPrizeCountAfter +
                                 ", rbmPrize=" + ArenaRewardDebug.DescribeItem(state.RbmPrize) +
                                 ", rbmCountBefore=" + state.RbmPrizeCountBefore);

            if (state.RbmPrize == null)
            {
                ArenaRewardDebug.Log("Skipped RBM extra prize: no valid RBM prize candidate.");
                return;
            }

            EquipmentElement element = TournamentRewardRules.ApplyPrizeModifier(state.RbmPrize);
            MobileParty.MainParty.ItemRoster.AddToCounts(element, 1);

            int rbmPrizeCountAfter = MobileParty.MainParty.ItemRoster.GetItemNumber(state.RbmPrize);
            ArenaRewardDebug.Log("Awarded RBM extra prize: rbmPrize=" + ArenaRewardDebug.DescribeItem(state.RbmPrize) +
                                 ", modifier=" + (element.ItemModifier?.StringId ?? "<none>") +
                                 ", rbmCountAfter=" + rbmPrizeCountAfter);
        }
    }
}
