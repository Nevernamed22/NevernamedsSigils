using DiskCardGame;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class FrozenCardAppearance : CardAppearanceBehaviour
    {
        public static Texture2D Foreground = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/frozen_cardback_fore.png");
        public static Texture2D Background = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/frozen_cardback_back.png");
        public static Texture2D BackgroundRare = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/frozen_cardback_backrare.png");
        public override void ApplyAppearance()
        {
            if (base.Card.Info != null)
            {
                base.Card.Info.TempDecals.Clear();
                base.Card.Info.TempDecals.Add(Foreground);
            }
            if (Card.Info != null && Card.Info.metaCategories.Contains(CardMetaCategory.Rare))
            {
                Card.renderInfo.baseTextureOverride = BackgroundRare;
            }
            else { Card.renderInfo.baseTextureOverride = Background; }
        }
    }
}