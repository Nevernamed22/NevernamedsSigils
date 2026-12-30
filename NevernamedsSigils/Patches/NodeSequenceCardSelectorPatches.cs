using DiskCardGame;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using InscryptionAPI.Card;
using GBC;
using JetBrains.Annotations;

namespace NevernamedsSigils
{
    [HarmonyPatch(typeof(CardMergeSequencer), "GetValidCardsForHost")] //sacstone host
    public class SacStoneHost_patch
    {
        [HarmonyPostfix]
        public static void Postfix(ref List<CardInfo> __result)
        {
            var list = __result;

            list.RemoveAll((CardInfo x) => x.GetExtendedProperty("BannedSigilTransferTarget") != null);

            List<CardInfo> deck = new List<CardInfo>(RunState.DeckList);
            list.AddRange(new List<CardInfo>(deck.FindAll((CardInfo x) => x.GetExtendedProperty("AlwaysValidForSigilTransfer") != null && !list.Contains(x))));

            __result = list;
        }
    }


    [HarmonyPatch(typeof(CardMergeSequencer), "GetValidCardsForSacrifice")] //sacstone sacrifice
    public class SacStoneSacrifice_patch
    {
        [HarmonyPostfix]
        public static void Postfix(ref List<CardInfo> __result)
        {
            var list = __result;

            list.RemoveAll((CardInfo x) => x.GetExtendedProperty("BannedSigilTransferVictim") != null);

            __result = list;
        }
    }


    [HarmonyPatch(typeof(CardStatBoostSequencer), "GetValidCards")] //campfire
    public class CampfireBoost_patch
    {
        [HarmonyPostfix]
        public static void Postfix(ref List<CardInfo> __result, bool forAttackMod)
        {
            var list = __result;

            list.RemoveAll((CardInfo x) => x.GetExtendedProperty("BannedFromCampfire") != null);
            if (forAttackMod) { list.RemoveAll((CardInfo x) => x.GetExtendedProperty("BannedFromCampfireDamage") != null); }
            else { list.RemoveAll((CardInfo x) => x.GetExtendedProperty("BannedFromCampfireHealth") != null); }

            List<CardInfo> deck = new List<CardInfo>(RunState.DeckList);
            list.AddRange(new List<CardInfo>(deck.FindAll((CardInfo x) => x.GetExtendedProperty("AlwaysValidForCampfire") != null && !list.Contains(x))));

            __result = list;
        }
    }


    [HarmonyPatch(typeof(CardRemoveSequencer), "GetValidCards")] //campfire
    public class BoneLordPatch
    {
        [HarmonyPostfix]
        public static void Postfix(ref List<CardInfo> __result)
        {
            var list = __result;

            list.RemoveAll((CardInfo x) => x.GetExtendedProperty("BannedFromBoneLord") != null);

            __result = list;
        }
    }

    [HarmonyPatch(typeof(MycologistsDialogueNPC), "Start")]
    public class GBCMycosPatch
    {
        [HarmonyPrefix]
        public static void MycosPrestart(MycologistsDialogueNPC __instance)
        {
            __instance.requiredCards.Clear();
            __instance.fusedCards.Clear();
            if (overrideDictionary.Count <= 0)
            {
                List<CardInfo> fusables = ScriptableObjectLoader<CardInfo>.AllData.FindAll((CardInfo x) => x.GetExtendedProperty("GBCMycologistFusedVersion") != null);
                List<CardInfo> fuseds = new List<CardInfo>();
                foreach (CardInfo inf in fusables) { fuseds.Add(CardLoader.GetCardByName(inf.GetExtendedProperty("GBCMycologistFusedVersion"))); }
                for (int i = 0; i < fusables.Count; i++) { overrideDictionary.Add(fusables[i], fuseds[i]); }

                overrideDictionary.Add(CardLoader.GetCardByName("BlueMage"), CardLoader.GetCardByName("BlueMage_Fused"));
                overrideDictionary.Add(CardLoader.GetCardByName("FieldMouse"), CardLoader.GetCardByName("FieldMouse_Fused"));
                overrideDictionary.Add(CardLoader.GetCardByName("Gravedigger"), CardLoader.GetCardByName("Gravedigger_Fused"));
                overrideDictionary.Add(CardLoader.GetCardByName("SentryBot"), CardLoader.GetCardByName("SentryBot_Fused"));

                Dictionary<CardInfo, CardInfo> reordered = ReorderDictionary(overrideDictionary);
                overrideDictionary = reordered;
            }
            for (int i = 0; i < overrideDictionary.Count; i++)
            {
                __instance.requiredCards.Add(overrideDictionary.ElementAt(i).Key);
                __instance.fusedCards.Add(overrideDictionary.ElementAt(i).Value);
            }
        }
        public static Dictionary<CardInfo, CardInfo> overrideDictionary = new Dictionary<CardInfo, CardInfo>();
        public static Dictionary<CardInfo, CardInfo> ReorderDictionary(Dictionary<CardInfo, CardInfo> toReorder)
        {
            Dictionary<CardInfo, CardInfo> toReturn = new Dictionary<CardInfo, CardInfo>();
            while (toReorder.Count > 0)
            {
                int indexToRemove = UnityEngine.Random.Range(0, toReorder.Count);
                KeyValuePair<CardInfo, CardInfo> keyval = toReorder.ElementAt(indexToRemove);
                toReturn.Add(keyval.Key, keyval.Value);
                toReorder.Remove(keyval.Key);
            }
            return toReturn;
        }
    }


    [HarmonyPatch(typeof(DuplicateMergeSequencer), "GetDuplicateCardChoices")] //Mycologists Get Duplicate Cards
    public class MycoDupeList
    {
        [HarmonyPostfix]
        public static void Postfix(ref List<CardChoice> __result)
        {
            var list = __result;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] != null && list[i].CardInfo != null && list[i].CardInfo.GetExtendedProperty("MycologistDuplicateCardOverride") != null)
                {
                    string cardid = list[i].CardInfo.GetExtendedProperty("MycologistDuplicateCardOverride");
                    list.RemoveAt(i);
                    CardInfo inf = CardLoader.GetCardByName("Geck");
                    if (cardid == "!RANDOMANIMALDEATHCARD") { inf = CustomDeathcardPortrait.CompletelyRandomAnimalDeathcard(UnityEngine.Random.Range(5, 9), UnityEngine.Random.value <= 0.25f ? 0 : 1); }
                    else { inf = CardLoader.GetCardByName(cardid); }

                    list.Add(new CardChoice()
                    {
                        CardInfo = inf
                    });
                }
            }

            __result = list;
        }
    }

    [HarmonyPatch(typeof(DuplicateMergeSequencer), "MergeCards")] //Mycologists Merge Cards
    public class MycoMergeCards
    {
        [HarmonyPrefix]
        public static bool Postfix(CardInfo card1, CardInfo card2, ref CardInfo __result)
        {
            if (card1.GetExtendedProperty("MycologistMergedCardOverride") != null)
            {
                CardInfo mergedCard = CardLoader.GetCardByName(card1.GetExtendedProperty("MycologistMergedCardOverride"));

                CardModificationInfo newCardMods = new CardModificationInfo
                {
                    fromDuplicateMerge = true,
                    DecalIds =
                    {
                        AlternatingBloodDecal.GetBloodDecalId(),
                        "decal_fungus",
                        "decal_stitches"
                    }
                };

                foreach (CardModificationInfo cardMod in card1.mods)
                {
                    newCardMods.attackAdjustment += cardMod.attackAdjustment;
                    newCardMods.healthAdjustment += cardMod.healthAdjustment;
                    foreach (Ability ab in cardMod.abilities)
                    {
                        if (!mergedCard.HasAbility(ab) && ((newCardMods.abilities.Count + mergedCard.abilities.Count) < 4)) { newCardMods.abilities.Add(ab); }
                    }
                    newCardMods.abilities.AddRange(cardMod.abilities);
                    if (cardMod.fromCardMerge) { newCardMods.fromCardMerge = true; }
                }
                foreach (CardModificationInfo cardMod in card2.mods)
                {
                    newCardMods.attackAdjustment += cardMod.attackAdjustment;
                    newCardMods.healthAdjustment += cardMod.healthAdjustment;
                    foreach (Ability ab in cardMod.abilities)
                    {
                        if (!mergedCard.HasAbility(ab) && ((newCardMods.abilities.Count + mergedCard.abilities.Count) < 4)) { newCardMods.abilities.Add(ab); }
                    }
                    newCardMods.abilities.AddRange(cardMod.abilities);
                    if (cardMod.fromCardMerge) { newCardMods.fromCardMerge = true; }
                }

                mergedCard.mods.Add(newCardMods);

                RunState.Run.playerDeck.RemoveCard(card1);
                RunState.Run.playerDeck.RemoveCard(card2);
                SaveManager.SaveFile.CurrentDeck.AddCard(mergedCard);
                __result = mergedCard;
                return false;
            }

            if (card1.GetExtendedProperty("MycologistMergedName") != null)
            {
                RunState.Run.playerDeck.ModifyCard(card1, new CardModificationInfo()
                {
                    nameReplacement = card1.GetExtendedProperty("MycologistMergedName"),
                    nonCopyable = true,
                });
            }
            return true;
        }
    }
}
