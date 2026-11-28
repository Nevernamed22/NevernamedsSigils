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
    public class FriendshipBond : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Friendship Bond", "If [creature] is part of a completed bond, fill all empty spaces on the same side of the board with squirrels at the end of turn.",
                      typeof(FriendshipBond),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Conduits/friendshipbond.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/Bonds/friendshipbond_pixel.png")
                      )
                .SetExtendedProperty("BondSigilPower", "1");

            FriendshipBond.ability = newSigil.ability;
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
            return base.Card.OpponentCard != playerTurnEnd;
        }
        public override IEnumerator OnTurnEnd(bool playerTurnEnd)
        {
            List<PlayableCard> bondedCards = CardTools.GetActiveBonds(base.Card.OpponentCard);
            if (bondedCards.Count > 1)
            {
                List<CardSlot> cardslots = base.Card.OpponentCard ? Singleton<BoardManager>.Instance.OpponentSlotsCopy : Singleton<BoardManager>.Instance.PlayerSlotsCopy;
                bool successfulTriggerShown = false;
                foreach (CardSlot slot in cardslots)
                {
                    if (slot.Card == null)
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        yield return new WaitForSeconds(0.05f);
                        if (!successfulTriggerShown)
                        {
                            yield return base.PreSuccessfulTriggerSequence();
                        }
                        successfulTriggerShown = true;
                        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(CardLoader.GetCardByName(CardtoSpawn), slot, 0.1f, true);
                    }
                    else if (slot.Card.Info.name == CardtoSpawn)
                    {
                        if (!successfulTriggerShown)
                        {
                            yield return base.PreSuccessfulTriggerSequence();
                        }
                        successfulTriggerShown = true;
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        yield return new WaitForSeconds(0.05f);
                        slot.Card.Anim.LightNegationEffect();
                        slot.Card.AddTemporaryMod(new CardModificationInfo(0, 1));
                    }
                }
                yield return new WaitForSeconds(0.2f);
            }
            yield break;
        }
        public string CardtoSpawn
        {
            get
            {
                return (base.Card.Info.GetExtendedProperty("FriendshipBondOverride") != null) ? base.Card.Info.GetExtendedProperty("FriendshipBondOverride") : "Squirrel";
            }
        }

    }
}
