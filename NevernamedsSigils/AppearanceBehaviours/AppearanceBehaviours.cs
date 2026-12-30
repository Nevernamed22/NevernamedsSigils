using System;
using System.Collections.Generic;
using System.Text;
using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
using UnityEngine;
using GBC;
using InscryptionAPI.PixelCard;

namespace NevernamedsSigils
{
    public static class CustomAppearances
    {
        //Misc Appearance Behaviours
        public static CardAppearanceBehaviour.Appearance HiddenStats;

        //Card Backgrounds (Act 1)
        public static CardAppearanceBehaviour.Appearance GreyBackground;
        public static CardAppearanceBehaviour.Appearance SpectralCard;
        public static CardAppearanceBehaviour.Appearance LeshyCardBackground;
        public static CardAppearanceBehaviour.Appearance InstantEffectBackground;
        public static CardAppearanceBehaviour.Appearance GrueAppearance;
        public static CardAppearanceBehaviour.Appearance TarotCardAppearance;
        public static CardAppearanceBehaviour.Appearance RareTerrainBackground;
        public static CardAppearanceBehaviour.Appearance TechPaperCardBackground;
        public static CardAppearanceBehaviour.Appearance FrozenBackground;

        //Act 1 Decals
        public static CardAppearanceBehaviour.Appearance AlternatingBlackInkDecal;

        //          ACT 2 DECALS
        //Based on Existing Decals
        public static CardAppearanceBehaviour.Appearance PixelBloodDecal;
        public static CardAppearanceBehaviour.Appearance PixelGooDecal;
        public static CardAppearanceBehaviour.Appearance PixelSmokeDecal;
        public static CardAppearanceBehaviour.Appearance PixelStaticCardAppearance;
        //Wholly Unique
        public static CardAppearanceBehaviour.Appearance PixelRepulsiveDecal;
        public static CardAppearanceBehaviour.Appearance PixelChaosCardDecal;
        public static CardAppearanceBehaviour.Appearance PixelAbilityStitchDecal;
        //Act 2 Boss Card Decals
        public static CardAppearanceBehaviour.Appearance PixelDogBiteDecal;
        public static CardAppearanceBehaviour.Appearance PixelSnowflakeDecal;
        public static CardAppearanceBehaviour.Appearance PixelShipDecal;
        public static CardAppearanceBehaviour.Appearance PixelWaterDamageDecal;
        //Act 2 Boss Card Headers
        public static CardAppearanceBehaviour.Appearance PixelBoneHeader;
        public static CardAppearanceBehaviour.Appearance PixelScrappyHeader;
        public static CardAppearanceBehaviour.Appearance PixelTechHeader;
        public static CardAppearanceBehaviour.Appearance PixelSparkleHeader;

        //          ACT 2 CARD BACKS
        //Based on existing card backs
        public static CardAppearanceBehaviour.Appearance PixelDeathcardBackground;
        public static CardAppearanceBehaviour.Appearance PixelRareBackground;
        public static CardAppearanceBehaviour.Appearance PixelGoldBackground;
        public static CardAppearanceBehaviour.Appearance PixelStaticBackground;
        public static CardAppearanceBehaviour.Appearance PixelForcedTerrainBackground;
        //Wholly Unique
        public static CardAppearanceBehaviour.Appearance PixelGravestoneCard;
        public static CardAppearanceBehaviour.Appearance TestRedBackground;
        public static CardAppearanceBehaviour.Appearance PixelInstantEffectBackground;
        //Act 2 Boss Card Cardbacks
        public static CardAppearanceBehaviour.Appearance PixelGoobertBackground;
        public static CardAppearanceBehaviour.Appearance PixelPikeMageBackground;
        public static CardAppearanceBehaviour.Appearance PixelLonelyWizBackground;
        public static CardAppearanceBehaviour.Appearance PixelAnglerBackground;
        public static CardAppearanceBehaviour.Appearance PixelCharredBackground;


        public static void Init()
        {
            //Misc Appearance Behaviours
            HiddenStats = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "HiddenStats", typeof(HiddenStats)).Id;

            //Card Backgrounds (Act 1)
            GreyBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "GreyCardBackground", typeof(GreyCardBackground)).Id;
            SpectralCard = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "SpectralCardAppearance", typeof(SpectralCard)).Id;
            LeshyCardBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "CabinFinaleOpponentCardBackground", typeof(LeshyCardBackground)).Id;
            InstantEffectBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "InstantEffectBackground", typeof(InstantEffectCardBackground)).Id;
            GrueAppearance = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "GrueAppearance", typeof(GrueBackground)).Id;
            TarotCardAppearance = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "TarotCardAppearance", typeof(TarotCardBackground)).Id;
            RareTerrainBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "RareTerrainBackground", typeof(RareTerrainBackground)).Id;
            TechPaperCardBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "TechPaperCardBackground", typeof(TechPaperCardBackground)).Id;
            FrozenBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "FrozenCardAppearance", typeof(FrozenCardAppearance)).Id;

            //Act 1 Decals
            AlternatingBlackInkDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "AlternatingBlackInkDecal", typeof(AlternatingBlackInkDecal)).Id;

            //          ACT 2 DECALS
            //Based on Existing Decals
            PixelBloodDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelBloodDecal", typeof(PixelBloodDecal)).Id;
            PixelGooDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelGooDecal", typeof(PixelGooDecal)).Id;
            PixelSmokeDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelSmokeDecal", typeof(PixelSmokeDecal)).Id;
            PixelStaticCardAppearance = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelStaticCardAppearance", typeof(PixelStaticCardAppearance)).Id;
            //Wholly Unique
            PixelRepulsiveDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelRepulsiveDecal", typeof(PixelRepulsiveDecal)).Id;
            PixelChaosCardDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelChaosCard", typeof(PixelChaosCardDecal)).Id;
            PixelAbilityStitchDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelAbilityStitchDecal", typeof(PixelAbilityStitchDecal)).Id;
            //Act 2 Boss Card Decals
            PixelDogBiteDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelDogBiteDecal", typeof(PixelDogBiteDecal)).Id;
            PixelSnowflakeDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelSnowflakeDecal", typeof(PixelSnowflakeDecal)).Id;
            PixelShipDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelShipDecal", typeof(PixelShipDecal)).Id;
            PixelWaterDamageDecal = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelWaterDamageDecal", typeof(PixelWaterDamageDecal)).Id;
            //Act 2 Boss Card Headers
            PixelBoneHeader = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelBoneHeader", typeof(PixelBoneHeader)).Id;
            PixelScrappyHeader = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelScrappyHeader", typeof(PixelScrappyHeader)).Id;
            PixelTechHeader = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelTechHeader", typeof(PixelTechHeader)).Id;
            PixelSparkleHeader = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelSparkleHeader", typeof(PixelSparkleHeader)).Id;

            //          ACT 2 CARD BACKS
            //Based on existing card backs
            PixelDeathcardBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelDeathcardBackground", typeof(PixelDeathcardBackground)).Id;
            PixelRareBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelRareBackground", typeof(PixelRareCardBackground)).Id;
            PixelGoldBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelGoldBackground", typeof(PixelGoldCardBackground)).Id;
            PixelStaticBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelStaticBackground", typeof(PixelStaticBackground)).Id;
            PixelForcedTerrainBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelForcedTerrainBackground", typeof(PixelForcedTerrainBackground)).Id;
            //Wholly Unique
            PixelInstantEffectBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelInstantEffectBackground", typeof(PixelInstantEffectBackground)).Id;
            //Act 2 Boss Card Cardbacks
            PixelGoobertBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelGoobertBackground", typeof(GoobertBackgroundPixel)).Id;
            PixelPikeMageBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelPikeMageBackground", typeof(PikeMageBackgroundPixel)).Id;
            PixelLonelyWizBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelLonelyWizBackground", typeof(LonelyWizBackgroundPixel)).Id;
            PixelAnglerBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelAnglerBackground", typeof(AnglerBackgroundPixel)).Id;
            PixelCharredBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelCharredBackground", typeof(CharredBackgroundPixel)).Id;

            // TestRedBackground = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "TestRedBackground", typeof(TestRedCardPixel)).Id;
            //PixelGravestoneCard = CardAppearanceBehaviourManager.Add("nevernamed.inscryption.sigils", "PixelGravestoneCard", typeof(PixelGravestoneCard)).Id;         
        }
    }

    public class HiddenStats : CardAppearanceBehaviour
    {
        public override void ApplyAppearance() { UpdateAttackHidden(); }
        public override void OnPreRenderCard() { UpdateAttackHidden(); }
        private void UpdateAttackHidden()
        {
            Card.RenderInfo.hiddenAttack = true;
            Card.RenderInfo.hiddenHealth = true;
            if (Card is PlayableCard && (Card as PlayableCard).Attack > 0) { Card.RenderInfo.hiddenAttack = false; }
            if (Card is PlayableCard && (Card as PlayableCard).Health > 0) { Card.RenderInfo.hiddenHealth = false; }
        }
    }
    
    
    
    
    
    
    
    /*
     public class TestRedCardPixel : PixelAppearanceBehaviour
     {
         public override Sprite OverrideBackground()
         {
             return Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/redbackground.png"));
         }
     }
     public class PixelGravestoneCard : PixelAppearanceBehaviour
     {
         public override Sprite OverrideBackground()
         {
             return Tools.GenerateAct2Portrait(Tools.LoadTex("NevernamedsSigils/Resources/Appearances/pixeltombstone.png"));
         }
     }*/

   
}
