using DiskCardGame;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class LeshyCardBackground : CardAppearanceBehaviour
    {
        public static Texture2D tex = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/leshycard.png");
        public override void ApplyAppearance() { Card.renderInfo.baseTextureOverride = tex; }
    }
    public class InstantEffectCardBackground : CardAppearanceBehaviour
    {
        public static Texture2D instantEffectTex = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/instanteffect_cardback.png");
        public static Texture2D instantEffectRareTex = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/instanteffect_cardback_rare.png");
        public override void ApplyAppearance()
        {
            if (Card.Info != null && Card.Info.metaCategories.Contains(CardMetaCategory.Rare))
            {
                Card.renderInfo.baseTextureOverride = instantEffectRareTex;
            }
            else { Card.renderInfo.baseTextureOverride = instantEffectTex; }
        }
    }
    public class GreyCardBackground : CardAppearanceBehaviour
    {
        public override void ApplyAppearance()
        {
            Card.renderInfo.baseTextureOverride = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/grey_cardback.png");
        }
    }
    public class TechPaperCardBackground : CardAppearanceBehaviour
    {
        public override void ApplyAppearance()
        {
            Card.renderInfo.baseTextureOverride = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/tech_bg.png");
        }
    }
    public class TarotCardBackground : CardAppearanceBehaviour
    {
        public override void ApplyAppearance()
        {
            Card.renderInfo.baseTextureOverride = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/tarotcardbackground.png");
            Card.renderInfo.attackTextColor = Color.white;
            Card.renderInfo.healthTextColor = Color.white;
            Card.renderInfo.healthTextOffset = new Vector2(0, 0.07f);
            Card.renderInfo.defaultAbilityColor = Color.white;
        }
        public override void OnPreRenderCard()
        {
            Card.renderInfo.attackTextColor = Color.white;
            Card.renderInfo.healthTextColor = Color.white;
            Card.renderInfo.healthTextOffset = new Vector2(0, 0.07f);
            Card.renderInfo.defaultAbilityColor = Color.white;
            base.OnPreRenderCard();
        }
    }
    public class GrueBackground : CardAppearanceBehaviour
    {

        public override void ApplyAppearance()
        {
            Card.renderInfo.baseTextureOverride = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/grue_cardback_new.png");
            Card.renderInfo.attackTextColor = Color.white;
            Card.renderInfo.healthTextColor = Color.white;
            Card.renderInfo.healthTextOffset = new Vector2(0, 0.07f);
            Card.renderInfo.defaultAbilityColor = Color.white;
        }
        public override void OnPreRenderCard()
        {
            Card.renderInfo.attackTextColor = Color.white;
            Card.renderInfo.healthTextColor = Color.white;
            Card.renderInfo.healthTextOffset = new Vector2(0, 0.07f);
            Card.renderInfo.defaultAbilityColor = Color.white;
            base.OnPreRenderCard();
        }
    }
    public class RareTerrainBackground : CardAppearanceBehaviour
    {
        public override void ApplyAppearance()
        {
            Card.renderInfo.baseTextureOverride = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/rareterrain_cardback.png");
        }
    }
    public class SpectralCard : CardAppearanceBehaviour
    {
        public static Texture2D spectralCardtex = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/spectral_carback.png");
        public override void ApplyAppearance()
        {
            Card.RenderInfo.forceEmissivePortrait = true;
            Card.StatsLayer.SetEmissionColor(GameColors.Instance.brightNearWhite);
            Card.renderInfo.baseTextureOverride = spectralCardtex;
            UpdateAttackHidden();
        }
        public override void OnPreRenderCard() { UpdateAttackHidden(); }
        private void UpdateAttackHidden()
        {
            Card.RenderInfo.hiddenHealth = true;
            if (Card is PlayableCard && (Card as PlayableCard).Health > 1) { Card.RenderInfo.hiddenHealth = false; }
        }
        public override void ResetAppearance()
        {
            Card.RenderInfo.forceEmissivePortrait = false;
            Card.StatsLayer.SetEmissionColor(GameColors.Instance.glowSeafoam);
        }
    }
}
