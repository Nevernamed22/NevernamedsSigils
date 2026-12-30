using DiskCardGame;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using GBC;
using InscryptionAPI.Card;
using JetBrains.Annotations;

namespace NevernamedsSigils
{
    [HarmonyPatch(typeof(BoardManager), "ResolveCardOnBoard", MethodType.Normal)]
    public class ResolveCardPatch
    {
        [HarmonyPostfix]
        public static IEnumerator Postfix(IEnumerator enumerator, BoardManager __instance, PlayableCard card, CardSlot slot, float tweenLength = 0.1f, Action landOnBoardCallback = null, bool resolveTriggers = true)
        {
            if (card != null && Singleton<TurnManager>.Instance != null && !Singleton<TurnManager>.Instance.IsSetupPhase && !card.GetComponent<PlayedFromHand>() && !card.OpponentCard)
            {
                if ((Singleton<PlayerHand>.Instance != null && Singleton<PlayerHand>.Instance.CardsInHand.Exists((PlayableCard x) => x.HasAbility(Unspeakable.ability)) || (Singleton<CardDrawPiles>.Instance && Singleton<CardDrawPiles>.Instance.Deck.Cards.Exists((CardInfo x) => x.HasAbility(Unspeakable.ability)))))
                {
                    Vector3 cardOrigPosition = card.transform.position;
                    card.transform.position = new Vector3(0, 0, 0);

                    List<CardInfo> Options = new List<CardInfo>() { card.Info };

                    List<PlayableCard> handOptions = Singleton<PlayerHand>.Instance.CardsInHand.FindAll((PlayableCard x) => x.HasAbility(Unspeakable.ability));
                    if (handOptions.Count > 0) { foreach (PlayableCard cardInHand in handOptions) { Options.Add(cardInHand.Info); } }

                    Options.AddRange(Singleton<CardDrawPiles>.Instance.Deck.Cards.FindAll((CardInfo x) => x.HasAbility(Unspeakable.ability)));

                    if (Options.Count > 1)
                    {
                        if (Tools.GetActAsInt() != 2)
                        {
                            yield return new WaitUntil(() => !CardDrawPiles3D.Instance.pile.DoingCardOperation);
                        }
                        CardInfo selectedCard = null;
                        if (Tools.GetActAsInt() == 2)
                        {
                            yield return SpecialCardSelectionHandler.ChoosePixelCard(delegate (CardInfo c)
                            {
                                selectedCard = c;
                            }, Options);
                        }
                        else
                        {
                            yield return SpecialCardSelectionHandler.DoSpecialCardSelectionReturn(delegate (CardInfo c)
                            {
                                selectedCard = c;
                            }, Options);
                        }
                        if (Tools.GetActAsInt() != 2)
                        {
                            yield return new WaitUntil(() => !CardDrawPiles3D.Instance.pile.DoingCardOperation);
                        }
                        card.transform.position = cardOrigPosition;
                        if (selectedCard != card.Info)
                        {
                            //Remove selected Unspeakable Card from Hand or Deck
                            bool deletedYet = false;
                            //Remove from Hand
                            for (int i = Singleton<PlayerHand>.Instance.CardsInHand.Count - 1; i >= 0; i--)
                            {
                                PlayableCard handCard = Singleton<PlayerHand>.Instance.CardsInHand[i];
                                if (handCard.Info == selectedCard)
                                {
                                    foreach (CardModificationInfo tempMod in handCard.temporaryMods)
                                    {
                                        CardModificationInfo clonedmod = tempMod.Clone() as CardModificationInfo;
                                        card.AddTemporaryMod(clonedmod);
                                    }
                                    handCard.SetInteractionEnabled(false);
                                    handCard.Anim.PlayDeathAnimation(true);
                                    UnityEngine.Object.Destroy(handCard.gameObject, 1f);
                                    Singleton<PlayerHand>.Instance.RemoveCardFromHand(handCard);
                                    deletedYet = true;
                                }
                            }
                            Debug.Log("Unspeakable Deck Precheck");
                            //Remove from Deck
                            if (!deletedYet && Singleton<CardDrawPiles>.Instance.Deck.Cards.Exists((CardInfo x) => x == selectedCard))
                            {
                                Debug.Log("Found Unspeakable Card In Deck");
                                Singleton<CardDrawPiles>.Instance.Deck.Draw(selectedCard);
                                if (Tools.GetActAsInt() != 2)
                                {
                                    (Singleton<CardDrawPiles>.Instance as CardDrawPiles3D).Pile.Draw();
                                }
                                deletedYet = true;
                            }

                            //Set resolving card to the Unspeakable Card
                            for (int i = card.temporaryMods.Count - 1; i >= 0; i--)
                            {
                                card.RemoveTemporaryMod(card.temporaryMods[i]);
                            }
                            card.ClearAppearanceBehaviours();
                            card.RenderInfo.healthTextOffset = Vector2.zero;
                            card.RenderInfo.defaultAbilitiesOffset = Vector2.zero;
                            card.AbilityIcons.OffsetDefaultIconsPosition(Vector2.zero);
                            card.RenderInfo.hiddenAttack = false;
                            card.SetInfo(selectedCard);

                        }

                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        ViewManager.Instance.Controller.LockState = ViewLockState.Unlocked;
                    }
                }
            }

            yield return enumerator;
            if (card != null)
            {
                if (card.OpponentCard)
                {
                    if ((card.HasAbility(Ability.Flying) || card.HasAbility(TrainedFlier.ability)) && card.slot)
                    {
                        List<CardSlot> toCheck = BoardManager.Instance.GetSlots(false).FindAll(x => Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x) != null && Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x).HasAbility(Wingrider.ability));
                        if (toCheck != null && toCheck.Count > 0)
                        {
                            foreach (CardSlot validQueued in toCheck)
                            {
                                if (validQueued && Singleton<BoardManager>.Instance.GetCardQueuedForSlot(validQueued) != null)
                                {
                                    PlayableCard queued = Singleton<BoardManager>.Instance.GetCardQueuedForSlot(validQueued);
                                    if (queued && queued.GetComponent<Wingrider>())
                                    {
                                        yield return queued.GetComponent<Wingrider>().OnOtherCardResolveOpponentQueue(card);
                                    }
                                }
                            }
                        }
                    }
                }
                yield break;
            }
        }
    }

    [HarmonyPatch(typeof(Opponent), "QueueCard", MethodType.Normal)]
    public class QueueCardForSlotPatch
    {
        [HarmonyPostfix]
        public static IEnumerator Postfix(IEnumerator enumerator, Opponent __instance, CardInfo cardInfo, CardSlot slot, bool doTween = true, bool changeView = true, bool setStartPosition = true)
        {
            yield return enumerator;

            List<CardSlot> slots = Singleton<BoardManager>.Instance.opponentSlots;
            foreach (CardSlot opslot in slots)
            {
                if (opslot != null && opslot.Card != null && opslot.Card.GetComponent<Divination>() && !opslot.Card.GetComponent<Divination>().expended)
                {
                    yield return opslot.Card.GetComponent<Divination>().OnOpponentCardQueued(cardInfo, slot);
                }
            }
            yield break;
        }
    }

    [HarmonyPatch(typeof(AI), "SelectSlotsForCards")]
    public class AISelectSlotsForCardsPatch
    {
        [HarmonyPostfix]
        public static void Postfix(AI __instance, List<CardInfo> cardInfos, CardSlot[] slots, ref List<CardSlot> __result)
        {
            if (__result != null && __result.Count > 0)
            {
                List<CardSlot> opSlots = Singleton<BoardManager>.Instance.opponentSlots;
                foreach (CardSlot opslot in opSlots)
                {
                    if (opslot != null && opslot.Card != null && opslot.Card.GetComponent<Divination>())
                    {
                        opslot.Card.GetComponent<Divination>().OnOpponentSelectSlotsForCards(cardInfos, slots, TurnManager.Instance.TurnNumber, __result);
                    }
                }
            }
        }
    }


    [HarmonyPatch(typeof(PlayerHand), "PlayCardOnSlot")]
    public class PlayCardOnSlotPatch
    {
        [HarmonyPrefix]
        public static void Prefix(PlayableCard card, CardSlot slot, PlayerHand __instance)
        {
            if (__instance.CardsInHand.Contains(card))
            {
                card.gameObject.AddComponent<PlayedFromHand>();
            }
        }
    }
    public class PlayedFromHand : MonoBehaviour { }


    [HarmonyPatch(typeof(Opponent))]
    public class QueuedCardBlocked
    {
        [HarmonyPrefix, HarmonyPatch(nameof(Opponent.QueuedCardIsBlocked), MethodType.Normal)]
        public static bool QueuedCardIsBlockedPatch(ref Opponent __instance, PlayableCard queuedCard, ref bool __result)
        {
            if (queuedCard == null) { __result = true; return false; }
            if (queuedCard.QueuedSlot == null) { __result = true; return false; }
            return true;
        }
    }
}
