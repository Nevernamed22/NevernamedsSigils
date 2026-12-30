using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionAPI.Triggers;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class Reflexive : AbilityBehaviour, IOnCardDealtDamageDirectly
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Reflexive", "When its owner is dealt damage directly, [creature] will transform to or from it's alternate form.",
                      typeof(Reflexive),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook,  AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/reflexive.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/reflexive_pixel.png"));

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

        public bool RespondsToCardDealtDamageDirectly(PlayableCard attacker, CardSlot opposingSlot, int damage)
        {
            return !base.Card.Dead && opposingSlot.IsPlayerSlot != base.Card.OpponentCard;
        }

        bool isCurrentlyStatTransformed;
        public CardModificationInfo statTransformation;

        public IEnumerator OnCardDealtDamageDirectly(PlayableCard attacker, CardSlot opposingSlot, int damage)
        {
            if (Card.Info.GetExtendedProperty("ReflexiveTransformation") != null)
            {
                CardInfo target = CardLoader.GetCardByName(Card.Info.GetExtendedProperty("ReflexiveTransformation"));
                foreach (CardModificationInfo mod in base.Card.Info.Mods.FindAll((CardModificationInfo x) => !x.nonCopyable))
                {
                    CardModificationInfo clone = (CardModificationInfo)mod.Clone();
                    if (target.HasAbility(Reflexive.ability) && clone.HasAbility(Reflexive.ability))
                    {
                        clone.abilities.Remove(Reflexive.ability);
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
            yield break;
        }

        
    }
}