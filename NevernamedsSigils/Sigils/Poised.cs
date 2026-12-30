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
    public class Poised : AbilityBehaviour, IOnUpkeepInHand
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Poised", "[creature] gains +1 Power for every turn it spends in hand.",
                      typeof(Poised),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 5,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/poised.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/poised_pixel.png"));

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
        public bool RespondsToUpkeepInHand(bool playerUpkeep)
        {
            return playerUpkeep && TurnManager.Instance.TurnNumber != 1;
        }

        public IEnumerator OnUpkeepInHand(bool playerUpkeep)
        {
            base.Card.Anim.StrongNegationEffect();
            base.Card.AddTemporaryMod(new CardModificationInfo(1, 0));
            yield break;
        }
    }
}
