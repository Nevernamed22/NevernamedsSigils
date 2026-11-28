using DiskCardGame;
using GBC;
using GracesGames.Common.Scripts;
using Rewired;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public static class RandomisedCardHandler
    {
        public static GameObject DeathcardCorner = ResourceBank.Get<GameObject>("Prefabs/GBCCardBattle/PixelDeathcardOverlay");
        public static PlayableCard GenerateBlankAmalgam(CardInfo portrait1, CardInfo portrait2)
        {
            CardInfo cardByName = CardLoader.GetCardByName("!DEATHCARD_PIXEL_BASE");
            cardByName.pixelPortrait = portrait1.pixelPortrait;
            cardByName.appearanceBehaviour = new List<CardAppearanceBehaviour.Appearance>() { CustomAppearances.PixelDeathcardBackground };

            PlayableCard playableCard = CardSpawner.SpawnPlayableCard(cardByName);
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(DeathcardCorner);
            PixelCardDisplayer componentInChildren = playableCard.GetComponentInChildren<PixelCardDisplayer>();
            gameObject.transform.parent = componentInChildren.CardElements.transform;
            gameObject.transform.localPosition = Vector2.zero;
            gameObject.transform.Find("Portrait").GetComponent<SpriteRenderer>().sprite = portrait2.pixelPortrait;
            return playableCard;
        }
        public static PlayableCard GenerateAmalgamFromModificationInfo(CardInfo portrait1, CardInfo portrait2, CardModificationInfo info)
        {
            CardInfo cardByName = CardLoader.GetCardByName("!DEATHCARD_PIXEL_BASE");
            cardByName.pixelPortrait = portrait1.pixelPortrait;
            cardByName.appearanceBehaviour = new List<CardAppearanceBehaviour.Appearance>() { CustomAppearances.PixelDeathcardBackground };

            cardByName.Mods.Add(info);

            PlayableCard playableCard = CardSpawner.SpawnPlayableCard(cardByName);
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(DeathcardCorner);
            PixelCardDisplayer componentInChildren = playableCard.GetComponentInChildren<PixelCardDisplayer>();
            gameObject.transform.parent = componentInChildren.CardElements.transform;
            gameObject.transform.localPosition = Vector2.zero;
            gameObject.transform.Find("Portrait").GetComponent<SpriteRenderer>().sprite = portrait2.pixelPortrait;
            return playableCard;
        }
        public static PlayableCard GenerateAmalgamFromCards(CardInfo abilities, CardInfo stats, CardInfo cost)
        {
            PlayableCard card = GenerateAmalgamFromModificationInfo(abilities, cost, new CardModificationInfo
            {
                attackAdjustment = stats.Attack,
                healthAdjustment = stats.Health,
                abilities = new List<Ability>(abilities.Abilities),
                bloodCostAdjustment = cost.BloodCost,
                bonesCostAdjustment = cost.BonesCost,
                energyCostAdjustment = cost.EnergyCost,
                addGemCost = cost.gemsCost
            });
            return card;
        }
        public static PlayableCard GenerateRandomAmalgam(int statPoints = 0, int minattack = 0, CardTemple temple = CardTemple.NUM_TEMPLES)
        {
            CardInfo card1 = CardTools.GetRandomCardOfTempleAndQuality(temple, 2, TriRarity.Undecided);
            CardInfo card2 = CardTools.GetRandomCardOfTempleAndQuality(temple, 2, TriRarity.Undecided, excludedCards: new List<string>() { card1.name }, seedIncrement: 1);

            CardModificationInfo amalgamInfo = CardInfoGenerator.CreateRandomizedAbilitiesStatsMod(
                        ScriptableObjectLoader<AbilityInfo>.AllData.FindAll((AbilityInfo x) => x.metaCategories.Contains(Plugin.Part2Modular)),
                        statPoints, UnityEngine.Random.value < 0.5f ? 1 : minattack, 1);

            ApplyRandomCostModifiersToAmalgam(amalgamInfo, statPoints, temple);

            return GenerateAmalgamFromModificationInfo(card1, card2, amalgamInfo);
        }
        public static void ApplyRandomCostModifiersToAmalgam(CardModificationInfo amalgamInfo, int statPoints, CardTemple temple = CardTemple.NUM_TEMPLES)
        {
            int n = SeededRandom.Range(0, 4, Tools.GetRandomSeed());
            if (temple != CardTemple.NUM_TEMPLES) { n = (int)temple; }
            switch (n)
            {
                case 0: //Nature
                    int blood = Mathf.Min(4, Mathf.RoundToInt((((float)statPoints - 1f) / 4f)));
                    if (blood > 3 && SeededRandom.Value(Tools.GetRandomSeed()) >= 0.40f) { blood--; }
                    amalgamInfo.bloodCostAdjustment = blood;
                    break;
                case 1: //Undead
                    amalgamInfo.bonesCostAdjustment = statPoints - 1;
                    break;
                case 2: //Tech
                    amalgamInfo.energyCostAdjustment = Math.Min(6, statPoints - 1);
                    break;
                case 3: //Wizard
                    int gemsToAdd = Mathf.RoundToInt((((float)statPoints - 1f) / 4f));
                    amalgamInfo.addGemCost = new List<GemType>();
                    List<GemType> available = new List<GemType>() { GemType.Blue, GemType.Green, GemType.Orange };
                    for (int i = 0; i < gemsToAdd; i++)
                    {
                        if (available.Count > 0)
                        {
                            GemType gem = Tools.SeededRandomElement(available);
                            available.Remove(gem);
                            amalgamInfo.addGemCost.Add(gem);
                        }
                    }
                    break;
            }
        }
    }
}
