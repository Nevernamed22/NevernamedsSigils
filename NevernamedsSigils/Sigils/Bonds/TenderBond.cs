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
    public class TenderBond : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Tender Bond", "Creatures that are a part of a bond containing [creature] will heal equal to the number of cards in the bond at the start of the owners turn.",
                      typeof(TenderBond),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Conduits/tenderbond.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/Bonds/tenderbond_pixel.png")
                      )
                .SetExtendedProperty("BondSigilPower", "1");

            TenderBond.ability = newSigil.ability;
        }
        public static Ability ability;

        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public override bool RespondsToUpkeep(bool playerUpkeep)
        {
            return playerUpkeep != base.Card.OpponentCard;
        }
        public override IEnumerator OnUpkeep(bool playerUpkeep)
        {
            List<PlayableCard> bondedCards = CardTools.GetActiveBonds(base.Card.OpponentCard);
            if (bondedCards.Count > 1)
            {
                bool successfulTriggerShown = false;
                foreach (PlayableCard card in bondedCards)
                {
                    if (card.Status.damageTaken > 0)
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        yield return new WaitForSeconds(0.05f);
                        if (!successfulTriggerShown)
                        {
                            yield return base.PreSuccessfulTriggerSequence();
                        }
                        successfulTriggerShown = true;
                        card.Status.damageTaken -= bondedCards.GetBondPower();
                        card.Status.damageTaken = Math.Max(0, card.Status.damageTaken);
                        card.Anim.LightNegationEffect();
                        card.UpdateStatsText();
                    }
                }
                yield return new WaitForSeconds(0.2f);
            }
            yield break;
        }

    }
}
