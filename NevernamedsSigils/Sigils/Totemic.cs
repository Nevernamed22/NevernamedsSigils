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
    public class Totemic : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Totemic", "While [creature] is on the board, any Squirrel tribe creatures you play will gain the sigil on your current totem.",
                      typeof(Totemic),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook },
                      powerLevel: 5,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/totemic.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/totemic_pixel.png"));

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
        public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
        {
            return otherCard != base.Card && otherCard.IsOfTribe(Tribe.Squirrel) && !otherCard.OpponentCard && !base.Card.OpponentCard && base.Card.OnBoard && RunState.Run.totems.Count > 0 && RunState.Run.totems[0] != null && RunState.Run.totems[0].ability != Ability.None && !otherCard.HasAbility(RunState.Run.totems[0].ability);
        }
        public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
        {
            base.Card.Anim.LightNegationEffect();
            yield return new WaitForSeconds(0.2f);
            otherCard.Anim.PlayTransformAnimation();
            yield return new WaitForSeconds(0.15f);
            otherCard.AddTemporaryMod(new CardModificationInfo
            {
                fromTotem = true,
                abilities =
                {
                   RunState.Run.totems[0].ability
                }
            });
            otherCard.RenderCard();
            yield return new WaitForSeconds(0.2f);
        }
    }
}