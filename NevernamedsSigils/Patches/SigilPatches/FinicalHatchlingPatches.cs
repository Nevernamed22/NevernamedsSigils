using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Card;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    [HarmonyPatch(typeof(HydraEgg), "RespondsToDrawn")]
    public class FinicalHatchlingTriggerPatch
    {

        [HarmonyPostfix]
        public static void Postfix(HydraEgg __instance, ref bool __result)
        {
            if (Tools.GetActAsInt() == 2)
            {
                bool t = true;
                for (int i = 1; i < 6; i++)
                {
                    if (!CardTools.StatInDeck(true, i) || !CardTools.StatInDeck(false, i))
                    {
                        t = false;
                    }
                }
                List<CardInfo> c = SaveManager.SaveFile.gbcData.deck.Cards;
                if (
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Nature && !x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Nature && x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Undead && !x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Undead && x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Tech && !x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Tech && x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Wizard && !x.metaCategories.Contains(CardMetaCategory.Rare))) ||
                    (!c.Exists((CardInfo x) => x.temple == CardTemple.Wizard && x.metaCategories.Contains(CardMetaCategory.Rare)))
                    ) { t = false; }
                __result = t;

            }
        }
    }

    [HarmonyPatch(typeof(HydraEgg), "TransformCard", MethodType.Normal)]
    public class FinicalHatchlingSpawnPatch
    {
        [HarmonyPrefix]
        public static bool Transform(HydraEgg __instance)
        {
            if (__instance.Card.Info.GetExtendedProperty("CustomFinicalHatchlingDefinition") != null)
            {
                CardInfo cardByName = CardLoader.GetCardByName(__instance.Card.Info.GetExtendedProperty("CustomFinicalHatchlingDefinition"));
                cardByName.Mods = new List<CardModificationInfo>(__instance.Card.Info.Mods);
                __instance.Card.ClearAppearanceBehaviours();
                __instance.Card.SetInfo(cardByName);
                return false;
            }
            else
            {
                return true;
            }
        }
    }

    [HarmonyPatch(typeof(HydraEgg), "OnDrawn", MethodType.Normal)]
    public class FinicalHatchlingActivatePatch
    {
        [HarmonyPostfix]
        public static IEnumerator Postfix(IEnumerator enumerator, HydraEgg __instance)
        {
            if (Tools.GetActAsInt() == 2)
            {
                yield return new WaitForSeconds(0.15f);
                yield return __instance.PreSuccessfulTriggerSequence();
                __instance.Card.Anim.LightNegationEffect();
                yield return new WaitForSeconds(0.15f);
                __instance.TransformCard();
                yield return __instance.LearnAbility(0.5f);
            }
            else
            {
                yield return enumerator;
            }
            yield break;
        }
    }
}
