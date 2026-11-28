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
    public class Divination : DrawCreatedCard
    {
        public static bool DoDebugLogging = false;
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Divination", "The next card drawn while [creature] is alive and on the board will be duplicated.",
                      typeof(Divination),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, Plugin.Part2Modular, AbilityMetaCategory.MagnificusRulebook },
                      powerLevel: 4,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/divination.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/divination_pixel.png"));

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
        public override int Priority => 10;

        public CardInfo GenerateDuplicate()
        {
            if (DoDebugLogging) Debug.Log($"Divination : Generating Duplicate card \"{currenttarget.name}\"");
            CardInfo inf = CardLoader.GetCardByName(currenttarget.name);
            foreach (CardModificationInfo cardModificationInfo in currenttarget.Mods.FindAll((CardModificationInfo x) => !x.nonCopyable))
            {
                CardModificationInfo item = (CardModificationInfo)cardModificationInfo.Clone();
                inf.Mods.Add(item);
            }

            return inf;
        }

        public override CardInfo CardToDraw
        {
            get
            {
                return GenerateDuplicate();
            }
        }
        public override List<CardModificationInfo> CardToDrawTempMods
        {
            get
            {

                return currentDrawInf;
            }
        }
        public CardInfo currenttarget = null;
        public List<CardModificationInfo> currentDrawInf = new List<CardModificationInfo>();


        //We need to fetch and remember what card slots the opponent wants to queue cards in so that we dont spawn two cards in the same space.
        public Dictionary<int, List<CardSlot>> selectedCardSlotsByTurn = new Dictionary<int, List<CardSlot>>();
        public void OnOpponentSelectSlotsForCards(List<CardInfo> cardInfos, CardSlot[] slots, int turnNumber, List<CardSlot> chosenSlots)
        {
            List<CardSlot> trimmedResults = new List<CardSlot>();
            for (int i = 0; i < cardInfos.Count; i++)
            {
                trimmedResults.Add(chosenSlots[i]);
            }

            if (DoDebugLogging)
            {
                string slotPositions = "";

                foreach (CardSlot slotP in trimmedResults)
                {
                    slotPositions = slotPositions + slotP.Index + " ";
                }

                Debug.Log($"Divination : Opponent AI selected slots for cards ({slotPositions}) on turn number {turnNumber}");
            }

            if (!selectedCardSlotsByTurn.ContainsKey(turnNumber))
            {
                if (DoDebugLogging) Debug.Log($"Divination : Turn {turnNumber} not present in dictionary, adding...");
                selectedCardSlotsByTurn.Add(turnNumber, new List<CardSlot>());
            }
            selectedCardSlotsByTurn[turnNumber].AddRange(trimmedResults);
        }

        public List<CardSlot> GetPossibleOpponentSlots(CardSlot banned)
        {
            if (DoDebugLogging) Debug.Log($"Divination : Fetching viable slots...");

            int turnNumber = TurnManager.Instance.TurnNumber;
            List<CardSlot> prepickedSlots = selectedCardSlotsByTurn.ContainsKey(turnNumber) ? selectedCardSlotsByTurn[turnNumber] : new List<CardSlot>();

            List<CardSlot> final = Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll(x =>
            x != banned
            && Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x) == null
            && !prepickedSlots.Contains(x)
            );

            if (DoDebugLogging)
            {
                string slotPositions = "";

                foreach (CardSlot slotP in final)
                {
                    slotPositions = slotPositions + slotP.Index + " ";
                }

                Debug.Log($"Divination : Final valid slots determined! ({slotPositions}) on turn number {turnNumber}");
            }

            return final;
        }

        //Opponent Effect
        public IEnumerator OnOpponentCardQueued(CardInfo card, CardSlot slot)
        {

            if (expended) { yield break; }

            if (DoDebugLogging) Debug.Log($"Divination : Opponent card queued, reacting!");

            if (GetPossibleOpponentSlots(slot).Count > 0)
            {
                currenttarget = card;

                expended = true;

                base.Card.Anim.StrongNegationEffect();

                if (Singleton<ViewManager>.Instance.CurrentView != View.OpponentQueue)
                {
                    yield return new WaitForSeconds(0.2f);
                    Singleton<ViewManager>.Instance.SwitchToView(View.OpponentQueue, false, false);
                    yield return new WaitForSeconds(0.2f);
                }
                yield return new WaitForSeconds(0.25f);
                PlayableCard playableCard = CardSpawner.SpawnPlayableCard(GenerateDuplicate());

                playableCard.SetIsOpponentCard(true);
                Singleton<TurnManager>.Instance.Opponent.ModifyQueuedCard(playableCard);

                Singleton<BoardManager>.Instance.QueueCardForSlot(playableCard, Tools.SeededRandomElement(GetPossibleOpponentSlots(slot)));
                Singleton<TurnManager>.Instance.Opponent.Queue.Add(playableCard);

                base.Card.Status.hiddenAbilities.Add(this.Ability);
                base.Card.RenderCard();
            }
            else
            {
                if (DoDebugLogging) Debug.Log($"Divination : No valid slots to spawn, aborting.");
            }
            yield break;
        }


        //Player effect 
        public override bool RespondsToOtherCardDrawn(PlayableCard card)
        {
            return base.Card.OnBoard && !base.Card.OpponentCard && !expended;
        }
        public override IEnumerator OnOtherCardDrawn(PlayableCard card)
        {
            currenttarget = null;
            currentDrawInf.Clear();

            currenttarget = card.Info;
            currentDrawInf.AddRange(card.temporaryMods);

            expended = true;
            yield return base.PreSuccessfulTriggerSequence();
            base.Card.Anim.StrongNegationEffect();
            yield return base.CreateDrawnCard();
            yield return base.LearnAbility(0.5f);

            base.Card.Status.hiddenAbilities.Add(this.Ability);
            base.Card.RenderCard();
            yield break;
        }

        public bool expended = false;
    }
}