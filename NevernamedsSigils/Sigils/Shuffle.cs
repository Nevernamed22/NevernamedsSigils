using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Helpers.Extensions;
using InscryptionAPI.Triggers;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class Shuffle : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Shuffle", "When [creature] is played, every card on the board is shuffled into a random space.",
                      typeof(Shuffle),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 0,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/shuffle.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/shuffle_pixel.png"));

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
        public override bool RespondsToResolveOnBoard()
        {
            return true;
        }
        public override IEnumerator OnResolveOnBoard()
        {
            yield return new WaitForSeconds(0.2f);
            base.Card.Anim.StrongNegationEffect();
            yield return new WaitForSeconds(0.1f);
            yield return base.PreSuccessfulTriggerSequence();

            List<PlayableCard> validCards = Singleton<BoardManager>.Instance.GetCards().FindAll((PlayableCard x) => x.OnBoard && !x.HasAbility(Stalwart.ability) && !x.HasTrait(Trait.Giant));

            foreach (PlayableCard card in validCards)
            {
                Tween.Position(card.transform, card.transform.position + (Vector3.forward * 0.5f) * 2f + Vector3.up * 0.25f, 0.15f, 0f, Tween.EaseOut, Tween.LoopType.None, null, null, true);

                card.UnassignFromSlot();
                card.slot = null;
                yield return new WaitForSeconds(0.1f);
            }

            yield return new WaitForSeconds(0.5f);

            List<CardSlot> emptySlots = Singleton<BoardManager>.Instance.AllSlots.FindAll((CardSlot x) => x.Card == null);

            for (int i = validCards.Count - 1; i >= 0; i--)
            {
                if (emptySlots.Count > 0)
                {
                    PlayableCard card = validCards[i];
                    if (card != null)
                    {
                        validCards.Remove(card);
                        CardSlot slot = Tools.SeededRandomElement(emptySlots);
                        emptySlots.Remove(slot);
                        card.SetIsOpponentCard(!slot.IsPlayerSlot);
                        yield return Singleton<BoardManager>.Instance.AssignCardToSlot(card, slot, 0.1f, null, false);
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                else
                {
                    PlayableCard card = validCards[i];
                    validCards.Remove(card);
                    card.ExitBoard(0.3f, Vector3.zero);
                    yield return new WaitForSeconds(0.05f);
                }
            }
            yield return base.LearnAbility(0.1f);
            yield break;
        }
    }
}