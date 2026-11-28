using DiskCardGame;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class AlternatingBlackInkDecal : CardAppearanceBehaviour
    {
        public static Texture2D GetDecal()
        {
            decalIndex++;
            if (decalIndex >= splatters.Count)
            {
                decalIndex = 0;
            }
            return splatters[decalIndex];
        }
        public override void ApplyAppearance()
        {
            if (base.Card.Info != null)
            {
                base.Card.Info.TempDecals.Clear();
                base.Card.Info.TempDecals.Add(GetDecal());
            }
        }
        private static int decalIndex;
        public static List<Texture2D> splatters = new List<Texture2D>()
        {
            Tools.LoadTex("NevernamedsSigils/Resources/Appearances/blackink_decal_1.png"),
            Tools.LoadTex("NevernamedsSigils/Resources/Appearances/blackink_decal_2.png"),
            Tools.LoadTex("NevernamedsSigils/Resources/Appearances/blackink_decal_3.png"),
            Tools.LoadTex("NevernamedsSigils/Resources/Appearances/blackink_decal_4.png"),
        };
    }
}
