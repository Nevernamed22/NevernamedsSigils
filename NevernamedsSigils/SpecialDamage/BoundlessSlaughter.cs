using APIPlugin;
using DiskCardGame;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using System.Collections;
using InscryptionAPI.Card;

namespace NevernamedsSigils
{
    public class BoundlessSlaughter : VariableStatBehaviour
    {
        public static SpecialTriggeredAbility ability;
        public static void Init()
        {
            StatIconInfo icon = SigilSetupUtility.MakeNewStatIcon("Boundless Slaughter", "The value represented with this sigil will be equal to twice the number of sacrifices made during your turn.",
               typeof(BoundlessSlaughter),
               categories: new List<AbilityMetaCategory>() { AbilityMetaCategory.Part1Rulebook },
               tex: Tools.LoadTex("NevernamedsSigils/Resources/Other/boundlessslaughter.png"),
               pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelOther/boundlessslaughter_pixel.png"),
               gbcDescription: "[creature]s power is equal to twice the number of sacrifices made during your turn.");

            ability = SpecialTriggeredAbilityManager.Add("nevernamed.inscryption.sigils", "BoundlessSlaughter", typeof(BoundlessSlaughter)).Id;
            BoundlessSlaughter.specialStatIcon = icon.iconType;
        }
        public override SpecialStatIcon IconType
        {
            get
            {
                return BoundlessSlaughter.specialStatIcon;
            }
        }
        public override int[] GetStatValues()
        {
            return new int[]
            {
                 Singleton<BoardManager>.Instance.SacrificesMadeThisTurn * 2,
                0
            };
        }
        public static SpecialStatIcon specialStatIcon;
    }
}
