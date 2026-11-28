using DiskCardGame;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsSigils
{
    public static class SigilTools
    {
        public static Ability GetModularSigilForActAndCard(int act, int minpower, int maxpower, PlayableCard card, List<Ability> forbiddenAbilities)
        {
            List<Ability> abilities = GetModularSigilsForAct(act, minpower, maxpower);
            abilities.RemoveAll((Ability x) => card.HasAbility(x) || (forbiddenAbilities != null && forbiddenAbilities.Contains(x)));
            if (abilities.Count > 0)
            {
                return abilities[SeededRandom.Range(0, abilities.Count, Tools.GetRandomSeed())];
            }
            else return Ability.Sharp;
        }
        public static Ability GetModularSigilForActAndCard(int act, int minpower, int maxpower, CardInfo card, List<Ability> forbiddenAbilities)
        {
            List<Ability> abilities = GetModularSigilsForAct(act, minpower, maxpower);
            abilities.RemoveAll((Ability x) => card.HasAbility(x) || (forbiddenAbilities != null && forbiddenAbilities.Contains(x)));
            if (abilities.Count > 0)
            {
                return abilities[SeededRandom.Range(0, abilities.Count, Tools.GetRandomSeed())];
            }
            else return Ability.Sharp;
        }
        public static Ability GetModularSigilForAct(int act, int minpower, int maxpower, List<Ability> forbiddenAbilities)
        {
            List<Ability> abilities = GetModularSigilsForAct(act, minpower, maxpower);
            abilities.RemoveAll((Ability x) => forbiddenAbilities != null && forbiddenAbilities.Contains(x));
            if (abilities.Count > 0)
            {
                return abilities[SeededRandom.Range(0, abilities.Count, Tools.GetRandomSeed())];
            }
            else return Ability.Sharp;
        }
        public static List<Ability> GetModularSigilsForAct(int act, int minPower, int maxPower)
        {
            List<Ability> all = new List<Ability>();
            switch (act)
            {
                case 1:
                    List<AbilityInfo> newli0 = ScriptableObjectLoader<AbilityInfo>.AllData.FindAll((AbilityInfo x) => x.powerLevel >= minPower && x.powerLevel <= maxPower && x.metaCategories.Contains(AbilityMetaCategory.Part1Modular));
                    foreach (AbilityInfo inf in newli0) { all.Add(inf.ability); }
                    break;
                case 2:
                    List<AbilityInfo> newli = ScriptableObjectLoader<AbilityInfo>.AllData.FindAll((AbilityInfo x) => x.powerLevel >= minPower && x.powerLevel <= maxPower && x.metaCategories.Contains(Plugin.Part2Modular));
                    foreach (AbilityInfo inf in newli) { all.Add(inf.ability); }
                    break;
                case 3:
                    List<AbilityInfo> newli2 = ScriptableObjectLoader<AbilityInfo>.AllData.FindAll((AbilityInfo x) => x.powerLevel >= minPower && x.powerLevel <= maxPower && x.metaCategories.Contains(AbilityMetaCategory.Part3Modular));
                    foreach (AbilityInfo inf in newli2) { all.Add(inf.ability); }
                    break;
                case 4:
                    List<AbilityInfo> newli3 = ScriptableObjectLoader<AbilityInfo>.AllData.FindAll((AbilityInfo x) => x.powerLevel >= minPower && x.powerLevel <= maxPower && (x.metaCategories.Contains(Plugin.GrimoraModChair1) || x.metaCategories.Contains(Plugin.GrimoraModChair2) || x.metaCategories.Contains(Plugin.GrimoraModChair3)));
                    foreach (AbilityInfo inf in newli3) { all.Add(inf.ability); }
                    break;
            }
            return all;
        }
        public static int CombinedPower(this List<Ability> abilities)
        {
            int toReturn = 0;
            foreach (Ability inst in abilities) { toReturn += AbilitiesUtil.GetInfo(inst).powerLevel; }
            return toReturn;
        }
        public static bool IsRegistered(this Ability ability)
        {
            return AbilitiesUtil.GetInfo(ability) != null;
        }
        public static int GetNumberOfSigilOnBoard(bool playerSide, Ability sigil)
        {
            return Singleton<BoardManager>.Instance.GetSlots(playerSide).FindAll((CardSlot x) => x != null && x.Card != null && x.Card.HasAbility(sigil)).Count;
        }
    }
}
