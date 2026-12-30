using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionAPI.Helpers.Extensions;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class Talons : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Talons", "When [creature] is played, choose any card on the board. You may move it to any open space on the same side of the board.",
                      typeof(Talons),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/talons.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/talons_pixel.png")
                      );

            ability = newSigil.ability;
        }
        public static Ability ability;
        public static GameObject target;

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
            if (target == null) { target = Tools.GetActAsInt() == 3 ? Tools.act3holotarget : Tools.act1holotarget; }
            if (base.Card.OpponentCard)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, true);
                yield return new WaitForSeconds(0.05f);
                base.Card.Anim.LightNegationEffect();
                yield return new WaitForSeconds(0.20f);

                List<CardSlot> validslots = Singleton<BoardManager>.Instance.AllSlotsCopy.FindAll(x => x.Card != null && !x.Card.HasAbility(Stalwart.ability) && !x.Card.HasTrait(Trait.Giant));
                if (validslots.Count > 0)
                {
                    yield return OpponentMoveCards();
                }
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
            }
            else
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, true);
                yield return new WaitForSeconds(0.05f);
                base.Card.Anim.LightNegationEffect();
                yield return new WaitForSeconds(0.20f);

                BoardManager instance = Singleton<BoardManager>.Instance;
                List<CardSlot> allslots = Singleton<BoardManager>.Instance.AllSlotsCopy;
                List<CardSlot> validslots = Singleton<BoardManager>.Instance.AllSlotsCopy.FindAll(x => x.Card != null && !x.Card.HasAbility(Stalwart.ability) && !x.Card.HasTrait(Trait.Giant));
                if (validslots.Count > 0)
                {
                    yield return instance.ChooseTarget(allslots, validslots, CardSelected, InvalidTargetSelected, CursotEnteredSlot, () => false, CursorType.Target);

                    if (instanceTarget != null)
                    {
                        Tween.LocalScale(instanceTarget.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, delegate ()
                        {
                            UnityEngine.Object.Destroy(instanceTarget);
                        }, true);
                    }
                    if (recentlySelected != null)
                    {
                        cardToMove = recentlySelected.Card;
                        Vector3 a = (cardToMove.Slot.IsPlayerSlot ? Vector3.forward : Vector3.back) * 0.5f;
                        Tween.Position(cardToMove.transform, cardToMove.transform.position + a * 2f + Vector3.up * 0.25f, 0.15f, 0f, Tween.EaseOut, Tween.LoopType.None, null, null, true);

                        List<CardSlot> validslots2 = (cardToMove.OpponentCard ? Singleton<BoardManager>.Instance.OpponentSlotsCopy : Singleton<BoardManager>.Instance.PlayerSlotsCopy).FindAll(x => x.Card == null || x.Card == cardToMove);
                        if (validslots2.Count > 0)
                        {
                            yield return instance.ChooseTarget(allslots, validslots2, CardSelected, InvalidTargetSelected, CursotEnteredSlotAgain, () => false, CursorType.Target);
                            if (instanceTarget != null)
                            {
                                Tween.LocalScale(instanceTarget.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, delegate ()
                                {
                                    UnityEngine.Object.Destroy(instanceTarget);
                                }, true);
                            }
                            if (recentlySelected != null)
                            {
                                yield return Singleton<BoardManager>.Instance.AssignCardToSlot(cardToMove, recentlySelected, 0.1f, null, false);
                            }
                        }
                    }
                }
                Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
            }
            yield break;
        }
        private CardSlot recentlySelected;
        private PlayableCard cardToMove;
        private void CardSelected(CardSlot slot)
        {
            recentlySelected = slot;
        }
        private void InvalidTargetSelected(CardSlot slot)
        {
            //base.Card.Anim.StrongNegationEffect();
        }
        private void CursotEnteredSlot(CardSlot slot)
        {
            if (Tools.GetActAsInt() != 2)
            {
                if (instanceTarget != null)
                {
                    GameObject inst = instanceTarget;
                    Tween.LocalScale(inst.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, delegate ()
                    {
                        UnityEngine.Object.Destroy(inst);
                    }, true);
                }
                if (slot.Card != null)
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(target, slot.transform);
                    gameObject.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                    gameObject.transform.localRotation = Quaternion.identity;
                    instanceTarget = gameObject;
                }
            }
        }
        private void CursotEnteredSlotAgain(CardSlot slot)
        {
            if (Tools.GetActAsInt() != 2)
            {
                if (instanceTarget != null)
                {
                    GameObject inst = instanceTarget;
                    Tween.LocalScale(inst.transform, Vector3.zero, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, delegate ()
                    {
                        UnityEngine.Object.Destroy(inst);
                    }, true);
                }
                if (slot.Card == null || slot.Card == cardToMove)
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(target, slot.transform);
                    gameObject.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                    gameObject.transform.localRotation = Quaternion.identity;
                    instanceTarget = gameObject;
                }
            }
        }

        private IEnumerator OpponentMoveCards()
        {
            List<CardSlot> emptyPlayerSlots = Singleton<BoardManager>.Instance.playerSlots.FindAll((CardSlot x) => x.Card == null);
            List<CardSlot> emptyOpponentSlots = Singleton<BoardManager>.Instance.opponentSlots.FindAll((CardSlot x) => x.Card == null);

            //Move a player card in front of Leshy's strongest card

            PlayableCard strongestUnopposedEnemyCard = null;
            foreach (PlayableCard card in Singleton<BoardManager>.Instance.GetOpponentCards())
            {
                if (card.slot != null && card.slot.opposingSlot != null && card.slot.opposingSlot.Card == null)
                {
                    if (strongestUnopposedEnemyCard == null || (card.Attack > strongestUnopposedEnemyCard.Attack || card.HasAbility(Ability.Deathtouch))) strongestUnopposedEnemyCard = card;
                }
            }

            PlayableCard strongestPlayerCard = null;
            foreach (PlayableCard card in Singleton<BoardManager>.Instance.GetPlayerCards())
            {
                if (card.slot != null)
                {
                    if (strongestPlayerCard == null || (card.PowerLevel > strongestPlayerCard.PowerLevel)) strongestPlayerCard = card;
                }
            }

            if (strongestUnopposedEnemyCard != null && strongestPlayerCard != null)
            {
                yield return MoveCardToSlot(strongestPlayerCard, strongestUnopposedEnemyCard.slot.opposingSlot);
            }
            else
            {
                PlayableCard cardToMove = Tools.SeededRandomElement(Singleton<BoardManager>.Instance.GetCards((PlayableCard x) => !x.HasAbility(Stalwart.ability) && !x.HasTrait(Trait.Giant)));
                CardSlot slotToMoveTo = Tools.SeededRandomElement(cardToMove.OpponentCard ? emptyOpponentSlots : emptyPlayerSlots);
                if (cardToMove != null && slotToMoveTo != null)
                {
                    yield return MoveCardToSlot(cardToMove, slotToMoveTo);
                }
            }

        }
        private IEnumerator MoveCardToSlot(PlayableCard card, CardSlot slot)
        {
            yield return Singleton<BoardManager>.Instance.AssignCardToSlot(card, slot, 0.1f, null, false);
            yield break;
        }
        private bool CardCanKillCard(PlayableCard card1, PlayableCard card2)
        {
            return card1.NotDead() && (card1.Attack > card2.Health || card1.HasAbility(Ability.Deathtouch)) && (!card1.HasAbility(Ability.Flying) || card2.HasAbility(Ability.Reach));
        }
        private GameObject instanceTarget;
    }
}
