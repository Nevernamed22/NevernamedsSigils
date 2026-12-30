using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Dialogue;
using InscryptionAPI.Saves;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class Warded : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Warded", "When another creature is played opposing [creature], that creature loses all sigils.",
                      typeof(Warded),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair3, AbilityMetaCategory.MagnificusRulebook },
                      powerLevel: 4,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/warded.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/warded_pixel.png"));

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
            return this.CardIsValidForCleanse(otherCard);
        }
        public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
        {
            yield return base.PreSuccessfulTriggerSequence();
            yield return CleanseCard(otherCard);
            yield return base.LearnAbility(0.1f);
            yield break;
        }
        private bool CardIsValidForCleanse(PlayableCard card)
        {
            if (base.Card.OnBoard && base.Card.slot != null && card.GetAllAbilities().Count > 0 && !card.HasTrait(Trait.Giant) && !card.Dead && card.OnBoard && card.slot != null && card.slot.opposingSlot == base.Card.slot) return true;
            return false;
        }
        
        public IEnumerator CleanseCard(PlayableCard target)
        {
            yield return new WaitForSeconds(0.1f);
            base.Card.Anim.StrongNegationEffect();
            yield return new WaitForSeconds(0.2f);
            AudioController.Instance.PlaySound2D("magnificus_brush_splatter_bleach", MixerGroup.None, 0.5f, 0f, null, null, null, null, false);
            if (target.FaceDown)
            {
                target.SetFaceDown(false, true);
            }
            target.Anim.PlayTransformAnimation();
            CardModificationInfo cardModificationInfo = new CardModificationInfo();
            cardModificationInfo.negateAbilities = new List<Ability>();

            int sigilsRemoved = 0;
            foreach (CardModificationInfo cardModificationInfo2 in target.TemporaryMods)
            {
                sigilsRemoved += cardModificationInfo2.abilities.Count;
                cardModificationInfo.negateAbilities.AddRange(cardModificationInfo2.abilities);
            }
            sigilsRemoved += target.Info.abilities.Count;
            cardModificationInfo.negateAbilities.AddRange(target.Info.Abilities);
            target.AddTemporaryMod(cardModificationInfo);

            if (base.Card.gameObject.GetComponent<MagickePower>()) { base.Card.gameObject.GetComponent<MagickePower>().RemovedSigilAmount += sigilsRemoved; }
            yield break;
        }

    }
}