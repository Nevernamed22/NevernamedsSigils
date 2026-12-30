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
    public class Hidden : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Hidden", "When [creature] is drawn, it gains power equal to the turn number it was drawn on.",
                      typeof(Hidden),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 5,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/hidden.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/hidden_pixel.png"));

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
        public override bool RespondsToDrawn()
        {
            return true;
        }
        public override IEnumerator OnDrawn()
        {
            if (Tools.GetActAsInt() != 2)
            {
                (Singleton<PlayerHand>.Instance as PlayerHand3D).MoveCardAboveHand(base.Card);
                yield return new WaitForSeconds(0.4f);
                base.Card.Anim.LightNegationEffect();
                base.Card.AddTemporaryMod(new CardModificationInfo(TurnManager.Instance.TurnNumber, 0));
                yield return new WaitForSeconds(0.4f);
            }
            else
            {

                base.Card.AddTemporaryMod(new CardModificationInfo(TurnManager.Instance.TurnNumber, 0));
            }

            yield return base.LearnAbility(0.5f);
            yield break;
        }
    }
}
