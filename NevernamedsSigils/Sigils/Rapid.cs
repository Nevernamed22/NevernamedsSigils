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
    public class Rapid : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Rapid", "At the end of the owner's turn, [creature] will move as far as possible in the direction inscribed in the sigil.",
                      typeof(Rapid),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, Plugin.Part2Modular, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair3 },
                      powerLevel: 1,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/rapid.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/rapid_pixel.png"));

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

        public override bool RespondsToTurnEnd(bool playerTurnEnd)
        {
            return base.Card != null && base.Card.OpponentCard != playerTurnEnd && !base.Card.HasAbility(Stalwart.ability);
        }
        public override IEnumerator OnTurnEnd(bool playerTurnEnd)
        {
            Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
            yield return new WaitForSeconds(0.25f);

            while (true)
            {
                if (base.Card == null || base.Card.Dead) { break; }

                bool escape = false;
                CardSlot toLeft = Singleton<BoardManager>.Instance.GetAdjacent(base.Card.Slot, true);
                CardSlot toRight = Singleton<BoardManager>.Instance.GetAdjacent(base.Card.Slot, false);
                bool leftSlotOpen = toLeft != null && toLeft.Card == null;
                bool rightSlotOpen = toRight != null && toRight.Card == null;
                if (this.movingLeft && !leftSlotOpen)
                {
                    escape = true;
                    this.movingLeft = false;
                    base.Card.RenderInfo.SetAbilityFlipped(this.Ability, this.movingLeft);
                    base.Card.RenderInfo.flippedPortrait = (this.movingLeft && base.Card.Info.flipPortraitForStrafe);
                    base.Card.RenderCard();
                }
                if (!this.movingLeft && !rightSlotOpen)
                {
                    escape = true;
                    this.movingLeft = true;
                    base.Card.RenderInfo.SetAbilityFlipped(this.Ability, this.movingLeft);
                    base.Card.RenderInfo.flippedPortrait = (this.movingLeft && base.Card.Info.flipPortraitForStrafe);
                    base.Card.RenderCard();
                }
                if (escape)
                {
                    break;
                }
                else
                {

                    CardSlot destination = this.movingLeft ? toLeft : toRight;
                    bool destinationValid = this.movingLeft ? leftSlotOpen : rightSlotOpen;
                    yield return this.MoveToSlot(destination, destinationValid);
                    if (destination != null && destinationValid)
                    {
                        yield return base.PreSuccessfulTriggerSequence();
                        yield return base.LearnAbility(0f);
                    }
                }

            }
            yield break;
        }
        protected IEnumerator MoveToSlot(CardSlot destination, bool destinationValid)
        {
            base.Card.RenderInfo.SetAbilityFlipped(this.Ability, this.movingLeft);
            base.Card.RenderInfo.flippedPortrait = (this.movingLeft && base.Card.Info.flipPortraitForStrafe);
            base.Card.RenderCard();
            if (destination != null && destinationValid)
            {
                CardSlot oldSlot = base.Card.Slot;
                yield return Singleton<BoardManager>.Instance.AssignCardToSlot(base.Card, destination, 0.1f, null, true);
                yield return this.PostSuccessfulMoveSequence(oldSlot);
                yield return new WaitForSeconds(0.25f);
                oldSlot = null;
            }
            else
            {
                base.Card.Anim.StrongNegationEffect();
                yield return new WaitForSeconds(0.15f);
            }
            yield break;
        }

        protected virtual IEnumerator PostSuccessfulMoveSequence(CardSlot oldSlot)
        {
            if (oldSlot && !oldSlot.Card && base.Card.Info.GetExtendedProperty("RapidLeaveBehind") != null)
            {
                CardInfo segment = CardLoader.GetCardByName(base.Card.Info.GetExtendedProperty("RapidLeaveBehind"));
                segment.mods.Add(base.Card.CondenseMods(new List<Ability>() { Rapid.ability }));
                yield return Singleton<BoardManager>.Instance.CreateCardInSlot(segment, oldSlot, 0.15f, true);
            }
            yield break;
        }

        protected bool movingLeft;
    }
}
