using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
using DiskCardGame;
using static Rewired.InputMapper;
using APIPlugin;
using InscryptionAPI.Card;

namespace NevernamedsSigils
{
    [HarmonyPatch]
    public static class FairHandTranspilers
    {
        [HarmonyPatch(typeof(Deck), nameof(Deck.CardCanBePlayedByTurn2WithHand))]
        [HarmonyILManipulator]
        private static void DeckCardCanBePlayedByTurn2WithHandPatchIL(ILContext il)
        {
            ILCursor cursor = new ILCursor(il);
            // move right before storing to List<CardInfo> list = ...
            if (!cursor.TryGotoNext(MoveType.Before, instr => instr.MatchStloc(0)))
                return;

            // inject code here
            cursor.CallPrivate(typeof(FairHandTranspilers), nameof(ModifyList));
        }

        private static List<CardInfo> ModifyList(List<CardInfo> list)
        {
            list.RemoveAll((CardInfo x) => x.GetExtendedProperty("ExcludeFromFairHand") != null || x.HasAbility(InstantEffect.ability));
            return list;
        }
    }
}
