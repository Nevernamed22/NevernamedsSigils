using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Triggers;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class GrowthFactor : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Growth Factor", "When another creature is played opposing [creature], this card gains health equal to that creature's health.",
                      typeof(GrowthFactor),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.Part3Modular, AbilityMetaCategory.Part3BuildACard, AbilityMetaCategory.BountyHunter, AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair2, Plugin.Part2Modular },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/growthfactor.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/growthfactor_pixel.png"));

            ability = newSigil.ability;
        }
        public static Ability ability;
        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
        {
            return otherCard && otherCard.slot && otherCard.slot.opposingSlot && otherCard.slot.opposingSlot.Card && otherCard.slot.opposingSlot.Card == base.Card;
        }
        public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
        {
            yield return PreSuccessfulTriggerSequence();
            if (Singleton<ViewManager>.Instance.CurrentView != View.Board)
            {
                yield return new WaitForSeconds(0.2f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                yield return new WaitForSeconds(0.2f);
            }
            base.Card.Anim.StrongNegationEffect();
            yield return new WaitForSeconds(0.1f);
            base.Card.AddTemporaryMod(new CardModificationInfo(0, otherCard.Health));
            yield return new WaitForSeconds(0.1f);
            yield break;
        }
    }
}