using APIPlugin;
using DiskCardGame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Sirenix;
using InscryptionAPI.Card;

namespace NevernamedsSigils
{
    public class Foxhole : DrawCreatedCard
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Foxhole", "When [creature] is played, a Fox Kit is created in your hand.",
                      typeof(Foxhole),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular },
                      powerLevel: 2,
                      stackable: true,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/foxhole.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/foxhole_pixel.png"));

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
                CardInfo fox = CardLoader.GetCardByName("SigilNevernamed FoxKit");
                if ((base.Card.Info.GetExtendedProperty("FoxHoleFoxOverride") != null))
                {
                    fox = CardLoader.GetCardByName(base.Card.Info.GetExtendedProperty("FoxHoleFoxOverride"));
                }
                if (base.Card != null)
                {
                    List<Ability> abilities = base.Card.Info.ModAbilities;
                    foreach (CardModificationInfo cardModificationInfo in base.Card.TemporaryMods)
                    {
                        abilities.AddRange(cardModificationInfo.abilities);
                    }
                    abilities.RemoveAll((Ability x) => x == Foxhole.ability);

                    if (abilities.Count > 0)
                    {
                        CardModificationInfo cardModificationInfo2 = new CardModificationInfo();
                        cardModificationInfo2.fromCardMerge = true;
                        cardModificationInfo2.abilities = abilities;
                        fox.Mods.Add(cardModificationInfo2);
                    }
                }
                return fox;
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
                yield return base.LearnAbility(0f);
            }
            yield break;
        }
    }
}
