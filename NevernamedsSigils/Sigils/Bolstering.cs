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
    public class Bolstering : AbilityBehaviour, IPassiveHealthBuff
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Bolstering", "Creatures to the left and right of [creature] gain 2 health.",
                      typeof(Bolstering),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair2, AbilityMetaCategory.MagnificusRulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/bolstering.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/bolstering_pixel.png"));

            ability = newSigil.ability;
        }

        public int GetPassiveHealthBuff(PlayableCard target)
        {
            if (base.Card == null || base.Card.Dead || !base.Card.OnBoard) { return 0; }
            CardSlot leftAdjacent = target.slot.GetAdjacent(true);
            CardSlot rightAdjacent = target.slot.GetAdjacent(false);
            if (target.slot != null && base.Card.slot != null && ((leftAdjacent != null && leftAdjacent == base.Card.slot) || (rightAdjacent != null && rightAdjacent == base.Card.slot))) return 2;
            return 0;
        }

        public override bool RespondsToDie(bool wasSacrifice, PlayableCard killer)
        {
            return base.Card.slot != null;
        }
        public override IEnumerator OnDie(bool wasSacrifice, PlayableCard killer)
        {
            foreach (CardSlot slot in Singleton<BoardManager>.Instance.GetAdjacentSlots(base.Card.slot))
            {
                if (slot.Card != null && !slot.Card.Dead && slot.Card.Health <= 0)
                {
                    yield return new WaitForSeconds(1f);
                    yield return slot.Card.Die(false, null, true);
                }
            }
            yield break;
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
