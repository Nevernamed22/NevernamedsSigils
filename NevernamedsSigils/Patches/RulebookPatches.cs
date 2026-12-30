using DiskCardGame;
using GBC;
using HarmonyLib;
using InscryptionAPI.Card;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsSigils
{
    //Add extra lines to the Act 2 description if the card has one of a few various properties.
    [HarmonyPatch(typeof(CardInfo), "GetGBCDescriptionLocalized")]
    public class GBCDescriptionPatch
    {
        [HarmonyPostfix]
        public static void Postfix(List<Ability> allAbilities, CardInfo __instance, ref string __result)
        {
            if (__instance)
            {
                if (__instance.GetExtendedProperty("InherentRepulsive") != null)
                {
                    string altered = $"If a creature would attack {__instance.DisplayedNameEnglish}, it does not." + " \n" + __result;
                    __result = altered;
                }
                if (__instance.HasSpecialAbility(BetterRandomCard.ability))
                {
                    string altered = $"{__instance.DisplayedNameEnglish} will transform into a random creature when drawn." + " \n" + __result;
                    __result = altered;
                }
                if (__instance.HasTrait(Trait.Pelt))
                {
                    string altered = $"{__instance.DisplayedNameEnglish} is a pelt." + " \n" + __result;
                    __result = altered;
                }
                if (__instance.GetExtendedProperty("PreventBones") != null)
                {
                    string altered = "DOES NOT YIELD A BONE." + " \n" + __result;
                    __result = altered;
                }
                if (__instance.Gemified)
                {
                    string altered = "GEMIFIED." + " \n" + __result;
                    __result = altered;
                }
                if (__instance.GetExtendedProperty("CardAlwaysSacrificeable") != null)
                {
                    string altered = __result.Replace(Localization.Translate("CAN'T BE SACRIFICED."), "");
                    __result = altered;
                }
            }
            
            
        }
    }

    [HarmonyPatch(typeof(AbilityInfo), "LocalizedRulebookDescription", MethodType.Getter)]
    public class GBCAbilityDescriptionChanger
    {
        [HarmonyPostfix]
        public static void Postfix(AbilityInfo __instance, ref string __result)
        {
            if (Tools.GetActAsInt() == 2)
            {
                if (__instance.ability == Ability.HydraEgg)
                {
                __result = "[creature] hatches when drawn if the numbers 1 to 5 are represented in the Health of creatures in your deck, and in their Power, and if there is a rare and common creature of each temple in your deck.";
                }
                if (__instance.GetExtendedProperty("OverrideAct2SigilDescription") != null)
                {
                    __result = __instance.GetExtendedProperty("OverrideAct2SigilDescription");
                }
            }
        }
    }

    [HarmonyPatch(typeof(CardPreviewPanel), "DisplayDescription", MethodType.Normal)]
    public class CardPreviewPanelDisplayPatch
    {
        [HarmonyPostfix]
        public static void Postfix(CardPreviewPanel __instance, CardInfo cardInfo, List<Ability> abilities)
        {
            if (Tools.GetActAsInt() == 2 && cardInfo.GetExtendedProperty("DisplayCorruptedDescription") != null)
            {
                __instance.glitchedDescription.SetActive(true);
            }
        }
    }
}
