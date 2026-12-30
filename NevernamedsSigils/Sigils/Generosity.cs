using APIPlugin;
using DiskCardGame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Sirenix;
using Pixelplacement;
using InscryptionAPI.Card;

namespace NevernamedsSigils
{
    public class Generosity : DrawCreatedCard
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Generosity", "While [creature] is on the board, a random card is created in your hand at the start of each turn.",
                      typeof(Generosity),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook },
                      powerLevel: 5,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/generosity.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/generosity_pixel.png")
                      );

            ability = newSigil.ability;
        }
        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public static Ability ability;
        public override CardInfo CardToDraw
        {
            get
            {

                CardInfo result = CardLoader.GetCardByName("SigilNevernamed Guts");

                if (base.Card.Info.GetExtendedProperty("GenerosityCustomPoolIdentifier") != null)
                {
                    List<CardInfo> cards = ScriptableObjectLoader<CardInfo>.AllData.FindAll((CardInfo x) => x.GetExtendedProperty(base.Card.Info.GetExtendedProperty("GenerosityCustomPoolIdentifier")) != null);
                    if (cards != null && cards.Count > 0)
                    {
                        int index = SeededRandom.Range(0, cards.Count, base.GetRandomSeed());
                        CardInfo gift = cards[index].Clone() as CardInfo;
                        result = gift;
                    }
                }
                else
                {
                    TriRarity rarity = TriRarity.Common;
                    if (base.Card.Info.GetExtendedProperty("GenerositySpawnsRare") != null) rarity = TriRarity.Rare;
                    CardInfo gift = CardTools.GetRandomCardOfTempleAndQuality(base.Card.Info.temple, Tools.GetActAsInt(), rarity, Tribe.None, false).Clone() as CardInfo;
                    result = gift;
                }
                return result;
            }
        }
        public override bool RespondsToUpkeep(bool playerUpkeep)
        {
            return base.Card.OpponentCard != playerUpkeep && base.Card.OnBoard;
        }
        public override IEnumerator OnUpkeep(bool playerUpkeep)
        {
            if (base.Card.OpponentCard)
            {
                if (Singleton<BoardManager>.Instance.OpponentSlotsCopy.Exists(x => Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x) == null))
                {
                    PlayableCard playableCard = CardSpawner.SpawnPlayableCard(CardToDraw);
                    playableCard.SetIsOpponentCard(true);
                    Singleton<TurnManager>.Instance.Opponent.ModifyQueuedCard(playableCard);

                    Singleton<BoardManager>.Instance.QueueCardForSlot(playableCard,
                        Tools.SeededRandomElement(Singleton<BoardManager>.Instance.OpponentSlotsCopy.FindAll(x => Singleton<BoardManager>.Instance.GetCardQueuedForSlot(x) == null)));
                    Singleton<TurnManager>.Instance.Opponent.Queue.Add(playableCard);
                }

            }
            else
            {
                yield return base.PreSuccessfulTriggerSequence();
                yield return base.CreateDrawnCard();
                yield return base.LearnAbility(0.1f);
            }
            yield break;
        }
    }
}