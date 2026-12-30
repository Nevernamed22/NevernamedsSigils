using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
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
    public class Repugnant : AbilityBehaviour, IPassiveAttackBuff
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Repugnant", "Creatures to the left and right of [creature] lose 1 Power.",
                      typeof(Repugnant),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: -3,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/repugnant.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/repugnant_pixel.png"));

            ability = newSigil.ability;
        }

        public int GetPassiveAttackBuff(PlayableCard target)
        {
            CardSlot leftAdjacent = target.slot.GetAdjacent(true);
            CardSlot rightAdjacent = target.slot.GetAdjacent(false);
            if (target.slot != null && base.Card.slot != null && !target.HasAbility(Ability.MadeOfStone) && ((leftAdjacent != null && leftAdjacent == base.Card.slot) || (rightAdjacent != null && rightAdjacent == base.Card.slot))) return -1;
            return 0;
           
        }

        public static Ability ability;

        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }

    }
}
