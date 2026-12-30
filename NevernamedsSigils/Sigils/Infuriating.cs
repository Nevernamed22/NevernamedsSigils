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
    public class Infuriating : AbilityBehaviour, IPassiveAttackBuff
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Infuriating", "While [creature] is on the board, all creatures on the board gain 1 power.",
                      typeof(Infuriating),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/infuriating.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/infuriating_pixel.png"));

            ability = newSigil.ability;
        }

        public int GetPassiveAttackBuff(PlayableCard target)
        {
            if (base.Card.OnBoard) return 1;       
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
