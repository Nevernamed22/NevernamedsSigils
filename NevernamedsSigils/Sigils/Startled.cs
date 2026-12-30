using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class Startled : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Startled", "When a creature moves into the space opposing [creature], this card will transform to or from it's alternate form.",
                      typeof(Startled),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook,AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/startled.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/startled_pixel.png"));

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
        private bool RespondsToTrigger(PlayableCard otherCard) { return !base.Card.Dead && !otherCard.Dead && otherCard.Slot == base.Card.Slot.opposingSlot; }
        public override bool RespondsToOtherCardResolve(PlayableCard otherCard) { return this.RespondsToTrigger(otherCard); }
        public override bool RespondsToOtherCardAssignedToSlot(PlayableCard otherCard) { return this.RespondsToTrigger(otherCard); }
        public override IEnumerator OnOtherCardResolve(PlayableCard otherCard) { yield return this.Flip(otherCard); yield break; }
        public override IEnumerator OnOtherCardAssignedToSlot(PlayableCard otherCard) { yield return this.Flip(otherCard); yield break; }

        bool isCurrentlyStatTransformed;
        public CardModificationInfo statTransformation;
        private int lastShotTurn = -1;
        private PlayableCard lastShotCard;
        public IEnumerator Flip(PlayableCard attacker)
        {
            if (attacker != this.lastShotCard || Singleton<TurnManager>.Instance.TurnNumber != this.lastShotTurn)
            {
                this.lastShotCard = attacker;
                this.lastShotTurn = Singleton<TurnManager>.Instance.TurnNumber;
                if (Card.Info.GetExtendedProperty("StartledTransformation") != null)
                {
                    CardInfo target = CardLoader.GetCardByName(Card.Info.GetExtendedProperty("StartledTransformation"));
                    foreach (CardModificationInfo mod in base.Card.Info.Mods.FindAll((CardModificationInfo x) => !x.nonCopyable))
                    {
                        CardModificationInfo clone = (CardModificationInfo)mod.Clone();
                        if (target.HasAbility(Startled.ability) && clone.HasAbility(Startled.ability))
                        {
                            clone.abilities.Remove(Startled.ability);
                        }
                        target.Mods.Add(clone);
                    }
                    yield return base.PreSuccessfulTriggerSequence();
                    yield return base.Card.TransformIntoCard(target);
                    yield return new WaitForSeconds(0.3f);
                    yield return base.LearnAbility(0.1f);

                    if (base.Card.GetComponent<BloodDependent>()) { base.Card.GetComponent<BloodDependent>().hasAttackedThisTurn = true; }
                }
                else //Gonna do a generic stat transformation
                {
                    if (statTransformation == null)
                    {
                        statTransformation = new CardModificationInfo(2, 0);
                        statTransformation.nameReplacement = "Twisted " + base.Card.Info.DisplayedNameLocalized;
                    }
                    if (isCurrentlyStatTransformed)
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        yield return new WaitForSeconds(0.15f);
                        base.Card.Anim.PlayTransformAnimation();
                        yield return new WaitForSeconds(0.15f);
                        base.Card.RemoveTemporaryMod(statTransformation);
                        base.Card.RenderCard();
                        isCurrentlyStatTransformed = false;
                    }
                    else
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        yield return new WaitForSeconds(0.15f);
                        base.Card.Anim.PlayTransformAnimation();
                        yield return new WaitForSeconds(0.15f);
                        base.Card.AddTemporaryMod(statTransformation);
                        base.Card.RenderCard();
                        isCurrentlyStatTransformed = true;

                    }
                }
            }
            yield break;
        }
    }
}