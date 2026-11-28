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
    public class Resistance : ExtendedAbilityBehaviour, IPassiveAttackBuff
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Resistance", "While [creature] is within a completed circuit, it adds 1 power to the conduits making up the circuit.",
                      typeof(Resistance),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.Part3Modular },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/resistance.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/resistance_pixel.png"));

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

        public override int GetPassiveAttackBuff(PlayableCard target)
        {
            if (base.Card.slot && Singleton<ConduitCircuitManager>.Instance != null && Singleton<ConduitCircuitManager>.Instance.GetConduitsForSlot(base.Card.slot).Contains(target)) { return 1; }
            return base.GetPassiveAttackBuff(target);
        }
    }
}