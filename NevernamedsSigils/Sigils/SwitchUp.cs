using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Helpers.Extensions;
using InscryptionAPI.Triggers;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class SwitchUp : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Switch Up", "When [creature] is played between two other creatures, swap the stats of those two creatures.",
                      typeof(SwitchUp),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/switchup.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/switchup_pixel.png"));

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
            return base.Card.slot != null && base.Card.slot.GetAdjacent(true) != null && base.Card.slot.GetAdjacent(true).Card != null && base.Card.slot.GetAdjacent(false) != null && base.Card.slot.GetAdjacent(false).Card != null;
        }
        public override IEnumerator OnResolveOnBoard()
        {
            PlayableCard onLeft = base.Card.slot.GetAdjacent(true).Card;
            PlayableCard onRight = base.Card.slot.GetAdjacent(false).Card;

            int leftATK = onLeft.Attack;
            int leftHP = onLeft.Health;
            int rightATK = onRight.Attack;
            int rightHP = onRight.Health;

            Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
            yield return new WaitForSeconds(0.2f);
            yield return AffectCard(onLeft, rightATK, rightHP);
            yield return AffectCard(onRight, leftATK, leftHP);
            yield break;
        }
        private IEnumerator AffectCard(PlayableCard card, int desiredDMG, int desiredHP)
        {
            yield return new WaitForSeconds(0.15f);
            card.Anim.PlayTransformAnimation();
            yield return new WaitForSeconds(0.15f);
            int AtkMod = desiredDMG - card.Attack;
            int healthMod = desiredHP - card.Health;
            card.AddTemporaryMod(new CardModificationInfo(AtkMod, healthMod));
            yield break;
        }
    }
}