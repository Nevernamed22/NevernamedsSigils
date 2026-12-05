using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
using DiskCardGame;
using static Rewired.InputMapper;
using APIPlugin;

namespace NevernamedsSigils
{
    public static class FairHandTranspilers
    {
        [HarmonyPatch(typeof(Deck), nameof(Deck.CardCanBePlayedByTurn2WithHand))]
        [HarmonyILManipulator]
        private static void CanBePlayedTurn2ILPAtch(ILContext il)
        {
            ILCursor cursor = new ILCursor(il);
        }
    }
}
