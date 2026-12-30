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
    public class VeryStinky : AbilityBehaviour, IPassiveAttackBuff
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Very Stinky", "The creature opposing [creature] loses 2 Power.",
                      typeof(VeryStinky),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair3 },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/verystinky.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/verystinky_pixel.png"));

            ability = newSigil.ability;
        }

        public int GetPassiveAttackBuff(PlayableCard target)
        {
            if (target.slot != null && target.slot.opposingSlot != null && target.slot.opposingSlot.Card != null && target.slot.opposingSlot.Card == base.Card && !target.HasAbility(Ability.MadeOfStone)) return -2;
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
