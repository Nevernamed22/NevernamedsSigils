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
    public class BillowingBond : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Billowing Bond", "Creatures that are a part of a bond containing [creature] will gain flight at the start of each turn.",
                      typeof(BillowingBond),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Conduits/billowingbond.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/Bonds/billowingbond_pixel.png")
                      )
                .SetExtendedProperty("BondSigilPower", "1");

            BillowingBond.ability = newSigil.ability;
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

            bool successfulTriggerShown = false;

            if (bondedCards.Count > 1)
            {
                foreach (PlayableCard card in bondedCards)
                {
                    if (card != null && !card.HasAbility(Ability.Flying))
                    {
                        Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                        yield return new WaitForSeconds(0.05f);
                        if (!successfulTriggerShown)
                        {
                            yield return base.PreSuccessfulTriggerSequence();
                        }
                        successfulTriggerShown = true;

                        CardModificationInfo cardModificationInfo = new CardModificationInfo(Ability.Flying);
                        cardModificationInfo.singletonId = "billowing_bond";
                        cardModificationInfo.RemoveOnUpkeep = true;
                        if (Tools.GetActAsInt() != 2) card.Status.hiddenAbilities.Add(Ability.Flying);
                        card.AddTemporaryMod(cardModificationInfo);

                        if (Tools.GetActAsInt() != 2)
                        {
                            Vector3 position = card.transform.position;
                            Tween.Position(card.transform, position + Vector3.up * 0.5f, 0.1f, 0f, Tween.EaseOut, Tween.LoopType.None, null, null, true);
                            Tween.Position(card.transform, position, 1f, 0.1f, Tween.EaseInOut, Tween.LoopType.None, null, null, true);
                        }
                        else { card.Anim.LightNegationEffect(); }
                    }
                }
                yield return new WaitForSeconds(0.2f);
            }
            yield break;
        }

    }
}
