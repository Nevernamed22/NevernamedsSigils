using DiskCardGame;
using InscryptionAPI.PixelCard;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    //------------------------------------------------|| VANILLA REPLICATED PIXEL DECALS
    // Decals based on decals from other acts.
    #region Vanilla Replicated Pixel Decals
    public class PixelBloodDecal : PixelAppearanceBehaviour
    {
        public override Sprite PixelAppearance()
        {
            return Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelblooddecal.png"));
        }
    }
    public class PixelGooDecal : PixelAppearanceBehaviour
    {
        public override Sprite PixelAppearance() { return Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelgoodecal.png")); }
    }
    public class PixelSmokeDecal : PixelAppearanceBehaviour
    {
        public override Sprite PixelAppearance() { return Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelsmokedecal.png")); }
    }
    public class PixelStaticCardAppearance : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelstaticcardappearance.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    #endregion

    //------------------------------------------------|| VANILLA REPLICATED PIXEL DECALS
    //Wholly unique pixel decals.
    #region Custom Pixel Decals
    public class PixelRepulsiveDecal : PixelAppearanceBehaviour
    {
        public override Sprite PixelAppearance() { return Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelrepulsivedecal.png")); }
    }
    public class PixelChaosCardDecal : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelchaoscard.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelAbilityStitchDecal : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/abilitystitchdecal_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    #endregion

    //------------------------------------------------|| PIXEL CARD BACKS
    #region Pixel Card Backs 
    public class PixelDeathcardBackground : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixel_card_empty_deathcard.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class PixelRareCardBackground : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixel_card_empty_rare.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class PixelInstantEffectBackground : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/instanteffectcardback_pixel.png"));
        public static Sprite texrare = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/instanteffectrarecardback_pixel.png"));
        public override Sprite OverrideBackground()
        {
            if (Card != null && Card.Info != null && Card.Info.metaCategories.Contains(CardMetaCategory.Rare)) { return texrare; }
            else { return tex; }
        }
    }
    public class PixelGoldCardBackground : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/goldcardback_pixel.png"));
        public static Sprite texrare = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/goldcardbackrare_pixel.png"));
        public override Sprite OverrideBackground()
        {
            if (Card != null && Card.Info != null && Card.Info.metaCategories.Contains(CardMetaCategory.Rare)) { return texrare; }
            else { return tex; }
        }
    }
    public class PixelStaticBackground : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelstaticcardappearance.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class PixelForcedTerrainBackground : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixelterrainback.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    #endregion

    //------------------------------------------------|| ACT 2 SCRYBE MINION DECALS
    // Other decals borne by scrybe minion intro cards.
    #region Act 2 Scrybe Minion Decals
    public class PixelDogBiteDecal : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/dogbitedecal_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelShipDecal : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/shipdecal_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelSnowflakeDecal : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/snowflakedecal_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelWaterDamageDecal : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/waterdamagedecal_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }

    #endregion

    //------------------------------------------------|| ACT 2 SCRYBE MINION HEADERS
    // The weird header sprites that scrybe minions have at the top of their ability box.
    #region Act 2 Scrybe Minion Headers
    public class PixelTechHeader : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/techheader_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelScrappyHeader : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/scrapedheader_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelBoneHeader : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/boneheader_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    public class PixelSparkleHeader : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/sparkleheader_pixel.png"));
        public override Sprite PixelAppearance() { return tex; }
    }
    #endregion

    //------------------------------------------------|| ACT 2 SCRYBE MINION BACKGROUNDS
    // Card backgrounds used by the Act 2 Scrybe Minions
    #region Act 2 Scrybe Minion Backgrounds
    public class CharredBackgroundPixel : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/charredbackground_pixel.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class AnglerBackgroundPixel : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/anglerbackground_pixel.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class LonelyWizBackgroundPixel : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/lonelywizardbackground_pixel.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class PikeMageBackgroundPixel : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pikemagebackground_pixel.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    public class GoobertBackgroundPixel : PixelAppearanceBehaviour
    {
        public static Sprite tex = Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/goobertbackground_pixel.png"));
        public override Sprite OverrideBackground() { return tex; }
    }
    #endregion
}
