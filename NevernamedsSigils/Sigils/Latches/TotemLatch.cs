using APIPlugin;
using DiskCardGame;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class TotemLatch : Latch
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Totem Latch", "When [creature] perishes, its owner chooses a creature to gain the sigil on their current totem.",
                      typeof(TotemLatch),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Latches/totemlatch.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/Latches/totemlatch_pixel.png"));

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
        public override bool RespondsToPreDeathAnimation(bool wasSacrifice)
        {
            if (base.Card.OpponentCard)
            {
                return (base.Card.OnBoard && Singleton<TurnManager>.Instance != null &&
                Singleton<TurnManager>.Instance.opponent != null &&
                Singleton<TurnManager>.Instance.opponent is Part1Opponent &&
                (Singleton<TurnManager>.Instance.opponent as Part1Opponent).totem != null &&
               (Singleton<TurnManager>.Instance.opponent as Part1Opponent).totem.TotemItemData.bottom.effectParams.ability != Ability.None);
            }
            else
            {
                return base.Card.OnBoard && RunState.Run.totems.Count > 0 && RunState.Run.totems[0] != null && RunState.Run.totems[0].ability != Ability.None;
            }
        }
        public override Ability LatchAbility
        {
            get
            {
                if (base.Card.OpponentCard)
                {
                    return (Singleton<TurnManager>.Instance.opponent as Part1Opponent).totem.TotemItemData.bottom.effectParams.ability;
                }
                else
                {
                    return RunState.Run.totems[0].ability;
                }
            }
        }
    }
}