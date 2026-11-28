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
    public class RaiseUndead : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Raise Undead", "When [creature] is played, draw 3 skeletons from your side deck to your hand.",
                      typeof(RaiseUndead),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair2 },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/raiseundead.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/raiseundead_pixel.png"),
                      triggerText: "[creature] calls forth the dead...")
                .SetExtendedProperty("OverrideAct2SigilDescription", "When [creature] is played, draw 3 skeletons from your deck to your hand.");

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
            if (base.Card.OpponentCard)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.Exists(x => Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x) == null))
                    {
                        yield return base.PreSuccessfulTriggerSequence();
                        if (Singleton<ViewManager>.Instance.CurrentView != View.OpponentQueue)
                        {
                            yield return new WaitForSeconds(0.2f);
                            Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, false);
                            yield return new WaitForSeconds(0.2f);
                        }
                        PlayableCard playableCard = CardSpawner.SpawnPlayableCard(CardLoader.GetCardByName("Skeleton"));
                        playableCard.SetIsOpponentCard(true);
                        Singleton<TurnManager>.Instance.Opponent.ModifyQueuedCard(playableCard);

                        Singleton<BoardManager>.Instance.QueueCardForSlot(playableCard,
                            Tools.SeededRandomElement(Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll(x => Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x) == null)));
                        Singleton<TurnManager>.Instance.Opponent.Queue.Add(playableCard);
                    }
                }
            }
            else
            {
                if (Tools.GetActAsInt() == 2)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (Singleton<CardDrawPiles>.Instance.Deck.cards.Exists(y => y.name == "Skeleton"))
                        {
                            yield return base.PreSuccessfulTriggerSequence();
                            yield return Singleton<CardDrawPiles>.Instance.DrawCardFromDeck(Singleton<CardDrawPiles>.Instance.Deck.cards.Find(y => y.name == "Skeleton"), null);
                            yield return new WaitForSeconds(0.1f);
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (Singleton<CardDrawPiles3D>.Instance.SideDeck.cards.Exists(y => y.name == "Skeleton"))
                        {
                            if (Singleton<ViewManager>.Instance.CurrentView != View.Default)
                            {
                                yield return new WaitForSeconds(0.2f);
                                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
                                yield return new WaitForSeconds(0.2f);
                            }
                            yield return base.PreSuccessfulTriggerSequence();
                            CardDrawPiles3D.Instance.SidePile.Draw();
                            yield return CardDrawPiles3D.Instance.DrawFromSidePile();
                            yield return new WaitForSeconds(0.1f);
                        }
                    }
                }
            }
            yield break;
        }
    }
}