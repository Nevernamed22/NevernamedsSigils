using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using DiskCardGame;
using UnityEngine;
using BepInEx.Logging;
using System.Collections;
using Pixelplacement;
using InscryptionAPI.Card;
using DigitalRuby.LightningBolt;
using GBC;
using InscryptionAPI.Resource;
using UnityEngine.SocialPlatforms;

namespace NevernamedsSigils
{
    public static class Tools
    {
        public static GameObject act1holotarget = ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/CannonTargetIcon");
        public static GameObject act3holotarget = ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/SniperTargetIcon");
        


        public static IEnumerator ForceCardAttackOutsideOfCombat(this PlayableCard attackercard)
        {
            int damageToAddToScales = 0;
            List<CardSlot> slots = attackercard.GetOpposingSlots();
            foreach (CardSlot slot in slots)
            {
                if (attackercard.CanAttackDirectly(slot)) damageToAddToScales = attackercard.Attack;
                yield return Singleton<TurnManager>.Instance.CombatPhaseManager.SlotAttackSlot(attackercard.Slot, slot, 0f);
                yield return new WaitForSeconds(0.15f);
            }
            yield return new WaitForSeconds(0.4f);
            yield return Singleton<TurnManager>.Instance.CombatPhaseManager.VisualizeDamageMovingToScales(true);
            int excessDamage = 0;
            excessDamage = Singleton<LifeManager>.Instance.Balance + damageToAddToScales - 5;
            excessDamage = Mathf.Max(0, excessDamage);

            int damage = damageToAddToScales - excessDamage;

            yield return Singleton<LifeManager>.Instance.ShowDamageSequence(damage, damage, false, 0f, null, 0f, true);

            if (excessDamage > 0 && Singleton<TurnManager>.Instance.Opponent.NumLives == 1 && Singleton<TurnManager>.Instance.Opponent.GiveCurrencyOnDefeat)
            {
                yield return Singleton<TurnManager>.Instance.Opponent.TryRevokeSurrender();
                RunState.Run.currency += excessDamage;
                yield return Singleton<TurnManager>.Instance.CombatPhaseManager.VisualizeExcessLethalDamage(excessDamage, Singleton<TurnManager>.Instance.SpecialSequencer);
            }
            yield break;
        }

        

        
        //General Logic
        public static int GetActAsInt()
        {
            if (SaveManager.SaveFile.IsPart1) return 1;
            if (SaveManager.SaveFile.IsPart2) return 2;
            if (SaveManager.SaveFile.IsPart3) return 3;
            if (SaveManager.SaveFile.IsGrimora) return 4;
            if (SaveManager.SaveFile.IsMagnificus) return 5;
            else return 0;
        }


        //Mathematics
        public static bool IsEven(this int num)
        {
            return num % 2 == 0;
        }


        //Seed Logic and Random

        public static T RandomElement<T>(List<T> list)
        {
            return list[UnityEngine.Random.Range(0, list.Count)];
        }
        public static T SeededRandomElement<T>(List<T> list, int seed = -1)
        {
            return list[SeededRandom.Range(0, list.Count, seed == -1 ? Tools.GetRandomSeed() : seed)];
        }
        public static int GetRandomSeed(int manualIncrement = 0)
        {
            return SaveManager.SaveFile.GetCurrentRandomSeed() + Singleton<GlobalTriggerHandler>.Instance.NumTriggersThisBattle + manualIncrement;
        }

        //Debugging
        public static void LogComponents(GameObject obj)
        {
            foreach (Component component in obj.GetComponentsInChildren<Component>())
            {
                Debug.Log(component.GetType().ToString());
            }
        }


        //CODE MOVED TO OTHER TOOLBOXES
        public static Texture2D LoadTex(string path) { return TexTools.LoadTex(path); }
        public static Sprite GenerateAct2Portrait(Texture2D tex) { return TexTools.GenerateAct2Portrait(tex); }
        }
    public enum TriRarity
    {
        Common,
        Rare,
        Undecided
    }
}
