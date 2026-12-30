using DiskCardGame;
using InscryptionAPI.Card;
using OpponentBones;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public static class CardTools
    {
        //Card Getters - Methods that generate a card or a pool of cards based on criteria
        public static CardInfo GetRandomChoosableCardOfTribesWithExceptions(int randomSeed, List<Tribe> tribes, List<CardInfo> exceptions)
        {
            List<CardInfo> list = CardLoader.GetUnlockedCards(CardMetaCategory.ChoiceNode, CardTemple.Nature).FindAll((CardInfo x) => x.IsOfAnyTribe(tribes) && !exceptions.Exists((CardInfo y) => y.name == x.name));
            if (list.Count == 0)
            {
                return CardLoader.GetCardByName("Amalgam");
            }
            else
            {
                return CardLoader.Clone(list[SeededRandom.Range(0, list.Count, randomSeed)]);
            }
        }
        public static CardInfo GetRandomCardOfTempleAndQuality(CardTemple temple, int act, TriRarity rarity, Tribe requiredTribe = Tribe.None, bool checkDependant = false, List<string> excludedCards = null, int seedIncrement = 0)
        {
            if (act < 1 || act > 5)
            {
                Debug.LogWarning($"Attempted to pass invalid act {act} to Card Getter.");
                return CardLoader.GetCardByName("Bee");
            }

            List<CardInfo> cards = ScriptableObjectLoader<CardInfo>.AllData.FindAll((CardInfo x) =>
            (x.temple == temple || temple == CardTemple.NUM_TEMPLES) &&
            CardIsValidForAct(x, act) &&
            ((checkDependant && x.MeetsDependantRequirements()) || !checkDependant) &&
            !x.specialAbilities.Contains(SpecialTriggeredAbility.RandomCard) &&
            ConceptProgressionTree.Tree.CardUnlocked(x, false) &&
            !x.traits.Contains(Trait.Terrain) &&
            ((requiredTribe == Tribe.None) || x.tribes.Contains(requiredTribe) &&
            (excludedCards == null || !excludedCards.Contains(x.name))));

            if (rarity == TriRarity.Common) { cards.RemoveAll((CardInfo x) => x.HasRareTagOrBackground()); }
            if (rarity == TriRarity.Rare) { cards.RemoveAll((CardInfo x) => !x.HasRareTagOrBackground()); }

            if (cards.Count > 0) return Tools.SeededRandomElement(cards, Tools.GetRandomSeed() + seedIncrement);
            else
            {
                Debug.LogWarning($"Card getter COULD NOT find a valid card!!!");
                return CardLoader.GetCardByName("Bee");
            }
        }


        //Card Checkers - Methods that check info about a card
        public static bool HasRareTagOrBackground(this CardInfo card)
        {
            if (card.metaCategories.Contains(CardMetaCategory.Rare) || card.appearanceBehaviour.Contains(CardAppearanceBehaviour.Appearance.RareCardBackground)) return true;
            else return false;
        }
        public static bool CardIsValidForAct(CardInfo inf, int act)
        {
            switch (act)
            {
                case 1: //ACT 1
                    //Card must be Nature temple, have a portrait tex, and have either RARE, CHOICENODE, or TRADEROFFER
                    if (inf.temple != CardTemple.Nature || inf.portraitTex == null) { return false; }
                    List<CardMetaCategory> validCategories = new List<CardMetaCategory>() { CardMetaCategory.Rare, CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer };
                    foreach (CardMetaCategory cat in inf.metaCategories)
                    {
                        if (validCategories.Contains(cat)) { return true; }
                    }
                    break;

                case 2: //ACT 2
                    //Card must have a pixel portrait tex, and have either GBCPLAYABLE or GBCPACK
                    if (inf.pixelPortrait == null) { return false; }
                    List<CardMetaCategory> act2Categories = new List<CardMetaCategory>() { CardMetaCategory.GBCPack, CardMetaCategory.GBCPlayable };
                    foreach (CardMetaCategory cat in inf.metaCategories)
                    {
                        if (act2Categories.Contains(cat)) { return true; }
                    }
                    break;

                case 3: //ACT 3
                    //Card must be Tech temple, have a portrait tex, and have one of the act 3 or P03Kaycees categories.
                    if (inf.temple != CardTemple.Tech || inf.portraitTex == null) { return false; }
                    List<CardMetaCategory> validRobotCategories = new List<CardMetaCategory>() {
                                CardMetaCategory.Rare, //Because of p03 Kaycees.
                                CardMetaCategory.ChoiceNode,
                                CardMetaCategory.Part3Random,
                                Plugin.P03KayceesBastionRegion,
                                Plugin.P03KayceesNatureRegion,
                                Plugin.P03KayceesNeutralRegion,
                                Plugin.P03KayceesUndeadRegion,
                                Plugin.P03KayceesWizardRegion,
                            };
                    foreach (CardMetaCategory cat in inf.metaCategories)
                    {
                        if (validRobotCategories.Contains(cat)) { return true; }
                    }
                    break;

                case 4: //GRIMORA MOD
                    //Card must be Undead temple, have a portrait tex, and have one of the act 3 or P03Kaycees categories.
                    if (inf.temple != CardTemple.Undead || inf.portraitTex == null) { return false; }
                    List<CardMetaCategory> validUndeadCategories = new List<CardMetaCategory>() {
                                CardMetaCategory.Rare,
                                Plugin.GrimoraChoiceNode,
                            };
                    foreach (CardMetaCategory cat in inf.metaCategories)
                    {
                        if (validUndeadCategories.Contains(cat)) { return true; }
                    }
                    //Due to some GrimoraMod weirdness, some cards in the choice nodes are selected by their name instead of their categories, so cards that start with this SHOULD be valid(?)
                    if (inf.name.StartsWith("arackulele.inscryption.grimoramod")) return true;
                    break;

                case 5: //MAGNIFICUS MOD
                    //I do not currently know what determines whether a card can appear in Magmod so we'll leave this for now.
                    return false;

            }
            return false;
        }
        public static bool IsFree(this CardInfo card)
        {
            if (card.bonesCost == 0 && card.BloodCost == 0 && card.energyCost == 0 && card.gemsCost.Count == 0) { return true; }
            else return false;
        }
        public static bool MeetsDependantRequirements(this CardInfo card, bool isOpponentCard = false)
        {
            bool meetsRequirements = true;
            if (card.HasAbility(Ability.GemDependant) && !PlayerHasAnyGem(isOpponentCard)) meetsRequirements = false;
            if (card.HasAbility(SapphireDependant.ability) && !PlayerHasGem(isOpponentCard, GemType.Blue)) meetsRequirements = false;
            if (card.HasAbility(EmeraldDependant.ability) && !PlayerHasGem(isOpponentCard, GemType.Green)) meetsRequirements = false;
            if (card.HasAbility(RubyDependant.ability) && !PlayerHasGem(isOpponentCard, GemType.Orange)) meetsRequirements = false;

            if (card.HasAbility(EnergyDependent.ability) && ResourcesManager.Instance.PlayerEnergy <= 0) meetsRequirements = false;
            if (card.HasAbility(SquirrelDependent.ability) && !PlayerHasAnyCardOfTribe(Tribe.Squirrel, isOpponentCard)) meetsRequirements = false;
            if (card.HasAbility(BoneDependent.ability))
            {
                if (isOpponentCard)
                {
                    if (OpponentResourceManager.instance && OpponentResourceManager.instance.OpponentBones <= 0) meetsRequirements = false;
                }
                else
                {
                    if (ResourcesManager.Instance && ResourcesManager.Instance.PlayerBones <= 0) meetsRequirements = false;
                }
            }
            return meetsRequirements;
        }
        public static List<Ability> GetAllAbilities(this PlayableCard c)
        {
            List<Ability> ab = new List<Ability>();
            if (c != null)
            {
                if (c.Info != null && c.Info.Abilities != null)
                {
                    foreach (Ability a in c.Info.Abilities)
                    {
                        if (c.temporaryMods != null)
                        {
                            if (!c.temporaryMods.Exists((CardModificationInfo mo) => mo.negateAbilities.Contains(a)))
                            {
                                ab.Add(a);
                            }
                        }
                        else
                        {
                            ab.Add(a);
                        }
                    }
                }
                if (c.temporaryMods != null)
                {
                    foreach (CardModificationInfo i in c.temporaryMods)
                    {
                        if (i.abilities != null)
                        {
                            foreach (Ability a in i.abilities)
                            {
                                if (!c.temporaryMods.Exists((CardModificationInfo mo) => mo.negateAbilities.Contains(a)))
                                {
                                    ab.Add(a);
                                }
                            }
                        }
                    }
                }
            }
            return ab;
        }
        public static bool IsOfAnyTribe(this CardInfo inf, List<Tribe> tribes)
        {
            if (tribes != null)
            {
                foreach (Tribe t in tribes)
                {
                    if (inf.tribes.Contains(t))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public static bool IsOfAllTribes(this CardInfo inf, List<Tribe> tribes)
        {
            if (tribes != null && tribes.Count > 0)
            {
                foreach (Tribe t in tribes)
                {
                    if (!inf.tribes.Contains(t))
                    {
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool HasTrait(this PlayableCard card, Trait type)
        {
            if (card != null && card.Info != null && card.Info.traits != null)
            {
                if (card.Info.traits.Count > 0 && card.Info.traits.Contains(type))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CardHasSigilInList(this PlayableCard card, List<Ability> sigils)
        {
            bool toReturn = false;
            foreach (Ability sigil in sigils)
            {
                if (card.HasAbility(sigil)) toReturn = true;
            }
            return toReturn;
        }
        public static bool HasExtendedProperty(this CardInfo card, string extendedProperty)
        {
            return card != null && !string.IsNullOrEmpty(extendedProperty) && !string.IsNullOrEmpty(card.GetExtendedProperty(extendedProperty));
        }
        public static bool HasExtendedProperty(this PlayableCard card, string extendedProperty)
        {
            return card != null && card.Info != null && !string.IsNullOrEmpty(extendedProperty) && !string.IsNullOrEmpty(card.Info.GetExtendedProperty(extendedProperty));
        }
        public static bool HasExtendedProperty(this Card card, string extendedProperty)
        {
            return card != null && card.Info != null && !string.IsNullOrEmpty(extendedProperty) && !string.IsNullOrEmpty(card.Info.GetExtendedProperty(extendedProperty));
        }
        public static int GetBondPower(this PlayableCard card)
        {
            int bondPower = 0;
            foreach (Ability ab in card.GetAllAbilities())
            {
                int? pow = AbilitiesUtil.GetInfo(ab).GetExtendedPropertyAsInt("BondSigilPower"); 
                if (pow != null) { bondPower += (int)pow; }
            }
            return bondPower;
        }
        public static int GetBondPower(this List<PlayableCard> cards)
        {
            int pow = 0;
            if (cards != null)
            {
                foreach (PlayableCard card in cards)
                {
                    pow += card.GetBondPower();
                }
            }
            return pow;
        }

        //Board State Checkers - Methods that check info about the state of the board
        public static PlayableCard GetStrongestCardOnBoard(bool playerSide, bool weakest = false, Ability sigilToIgnore = Ability.None, bool ignoreZeroHealth = false, List<PlayableCard> ignoreCards = null)
        {
            PlayableCard strongest = null;
            List<CardSlot> viableslots = new List<CardSlot>();
            if (!playerSide) viableslots = Singleton<BoardManager>.Instance.opponentSlots;
            else viableslots = Singleton<BoardManager>.Instance.playerSlots;
            if (sigilToIgnore != Ability.None) viableslots.RemoveAll(x => x.Card != null && x.Card.HasAbility(sigilToIgnore));
            if (ignoreZeroHealth) viableslots.RemoveAll(x => x.Card != null && x.Card.Health <= 0);
            if (ignoreCards != null) { viableslots.RemoveAll(x => x.Card != null && ignoreCards.Contains(x.Card)); }
            foreach (CardSlot slot in viableslots)
            {
                if (slot && slot.Card)
                {
                    if (weakest)
                    {
                        if (strongest == null || strongest.PowerLevel > slot.Card.PowerLevel)
                        {
                            strongest = slot.Card;
                        }
                    }
                    else
                    {
                        if (strongest == null || strongest.PowerLevel < slot.Card.PowerLevel)
                        {
                            strongest = slot.Card;
                        }
                    }
                }
            }
            return strongest;
        }

        /// <summary>
        /// Returns true if the player's side deck pile contains the given cardInfo.
        /// </summary>
        /// <param name="card">The card being checked for.</param>
        public static bool CardIsInSideDeck(this CardInfo card)
        {
            if (CardDrawPiles3D.Instance.SideDeck.Cards.FindAll((x) => x != null && x.name == card.name).Count > 0) return true;
            else return false;
        }
        public static bool StatInDeck(bool power, int amt)
        {
            return (Tools.GetActAsInt() == 2 ? SaveManager.SaveFile.gbcData.deck : SaveManager.SaveFile.CurrentDeck).Cards.Exists((CardInfo x) => (power ? x.Attack : x.Health) == amt);
        }
        public static List<PlayableCard> GetActiveBonds(bool opponentCards)
        {
            List<PlayableCard> bonds = new List<PlayableCard>();

            List<CardSlot> viableslots = opponentCards ? Singleton<BoardManager>.Instance.opponentSlots : Singleton<BoardManager>.Instance.playerSlots;
            foreach(CardSlot slot in viableslots)
            {
                if (slot.Card != null && slot.Card.GetBondPower() > 0) { bonds.Add(slot.Card); }
            }
            return bonds;
        }
        

        /// <summary>
        /// Returns true if the owner of this card has the specified gem type.
        /// </summary>
        /// <param name="card">The card being checked.</param>
        /// <param name="gem">The gem type being checked for.</param>
        public static bool OwnerHasGem(this PlayableCard card, GemType gem)
        {
            return PlayerHasGem(card.OpponentCard, gem);
        }
        public static bool OwnerHasAnyGem(this PlayableCard card)
        {
            return PlayerHasAnyGem(card.OpponentCard);
        }
        public static bool PlayerHasGem(bool opponentCard, GemType gem)
        {
            Ability checkedForGem = Ability.GainGemBlue;
            switch (gem)
            {
                case GemType.Orange: checkedForGem = Ability.GainGemOrange; break;
                case GemType.Green: checkedForGem = Ability.GainGemGreen; break;
            }
            return (opponentCard ? Singleton<BoardManager>.Instance.OpponentSlotsCopy : Singleton<BoardManager>.Instance.PlayerSlotsCopy).Exists((CardSlot x) => x.Card != null && !x.Card.Dead && (x.Card.HasAbility(checkedForGem) || x.Card.HasAbility(Ability.GainGemTriple)));
        }
        public static bool PlayerHasAnyGem(bool opponentCard)
        {
            return (opponentCard ? Singleton<BoardManager>.Instance.OpponentSlotsCopy : Singleton<BoardManager>.Instance.PlayerSlotsCopy).Exists((CardSlot x) => x.Card != null && !x.Card.Dead && x.Card.HasTrait(Trait.Gem));
        }
        public static bool PlayerHasAnyCardOfTribe(Tribe tribe, bool opponentCard = false)
        {
            return (opponentCard ? Singleton<BoardManager>.Instance.OpponentSlotsCopy : Singleton<BoardManager>.Instance.PlayerSlotsCopy).Exists((CardSlot x) => x.Card != null && !x.Card.Dead && x.Card.Info.tribes.Contains(tribe));
        }


        //Stuff Doers
        public static void ClearBoard(List<CardSlot> exemptions = null, bool eraseInsteadOfKill = false, bool glitchout = false, bool protectGiant = true)
        {
            foreach (CardSlot cardSlot in Singleton<BoardManager>.Instance.AllSlots)
            {
                if (exemptions == null || exemptions.Count <= 0 || !exemptions.Contains(cardSlot))
                {
                    if (cardSlot.Card != null)
                    {
                        PlayableCard card = cardSlot.Card;
                        if (!card.Dead && (!card.HasTrait(Trait.Giant) || !protectGiant))
                        {
                            if (eraseInsteadOfKill)
                            {
                                card.UnassignFromSlot();
                                if (glitchout)
                                {
                                    GlitchOutAssetEffect.GlitchModel(card.transform, true, true);

                                }
                                else
                                {
                                    UnityEngine.Object.Destroy(card.gameObject);
                                }
                            }
                            else
                            {
                                card.Die(false);
                            }
                        }
                    }
                }
            }
        }
        public static CardInfo TrueClone(CardInfo original)
        {
            CardInfo clone = CardLoader.Clone(original);
            clone.abilities = original.abilities;
            clone.baseAttack = original.baseAttack;
            clone.baseHealth = original.baseHealth;
            clone.mods.AddRange(original.mods);
            return clone;
        }
        public static void TemporarilyRemoveAbilityFromCard(this PlayableCard card, Ability toRemove)
        {
            CardModificationInfo removeAbility = new CardModificationInfo();
            removeAbility.negateAbilities.Add(toRemove);
            card.AddTemporaryMod(removeAbility);
            card.Status.hiddenAbilities.Add(toRemove);
            card.RenderCard();
        }
        public static CardModificationInfo CondenseMods(this PlayableCard card, List<Ability> excludedabilities = null, bool sigilsOnly = false, CardModificationInfo existingModToCondenseOnto = null, bool preventFromCardMerge = false)
        {
            CardModificationInfo mod = existingModToCondenseOnto != null ? existingModToCondenseOnto : new CardModificationInfo();
            foreach (CardModificationInfo mod1 in card.temporaryMods)
            {
                if (!mod1.nonCopyable)
                {
                    if (excludedabilities != null) mod.abilities.AddRange(mod1.abilities.FindAll((x) => !excludedabilities.Contains(x)));
                    else mod.abilities.AddRange(mod1.abilities);
                    if (!sigilsOnly)
                    {
                        mod.attackAdjustment += mod1.attackAdjustment;
                        mod.healthAdjustment += mod1.healthAdjustment;
                    }
                    if (mod1.gemify) mod.gemify = true;
                }
            }
            foreach (CardModificationInfo mod2 in card.Info.mods)
            {
                if (!mod2.nonCopyable)
                {
                    if (excludedabilities != null) mod.abilities.AddRange(mod2.abilities.FindAll((x) => !excludedabilities.Contains(x)));
                    if (!sigilsOnly)
                    {
                        mod.attackAdjustment += mod2.attackAdjustment;
                        mod.healthAdjustment += mod2.healthAdjustment;
                    }
                    if (mod2.gemify) mod.gemify = true;
                }
            }
            if (mod.abilities.Count > 0 && Tools.GetActAsInt() == 1 && !preventFromCardMerge) mod.fromCardMerge = true;
            return mod;
        }
        public static CardModificationInfo CondenseMods(this CardInfo card, List<Ability> excludedabilities = null, bool sigilsOnly = false, CardModificationInfo existingModToCondenseOnto = null, bool preventFromCardMerge = false)
        {
            CardModificationInfo mod = existingModToCondenseOnto != null ? existingModToCondenseOnto : new CardModificationInfo();
            foreach (CardModificationInfo mod2 in card.mods)
            {
                if (!mod2.nonCopyable)
                {
                    if (excludedabilities != null) mod.abilities.AddRange(mod2.abilities.FindAll((x) => !excludedabilities.Contains(x)));
                    if (!sigilsOnly)
                    {
                        mod.attackAdjustment += mod2.attackAdjustment;
                        mod.healthAdjustment += mod2.healthAdjustment;
                    }
                    if (mod2.gemify) mod.gemify = true;
                }
            }
            if (mod.abilities.Count > 0 && Tools.GetActAsInt() == 1 && !preventFromCardMerge) mod.fromCardMerge = true;
            return mod;
        }
        public static List<CardInfo> CloneAllCardsInDeck()
        {
            List<CardInfo> cards = new List<CardInfo>();
            foreach (CardInfo inf in Singleton<CardDrawPiles>.Instance.Deck.cards)
            {
                CardInfo cloned = CardLoader.GetCardByName(inf.name);
                foreach (CardModificationInfo cardModificationInfo in inf.Mods)
                {
                    CardModificationInfo item = (CardModificationInfo)cardModificationInfo.Clone();
                    cloned.Mods.Add(item);
                }
                cards.Add(cloned);
            }
            return cards;
        }
        public static void SetRareBeastAct2Only(this CardInfo info)
        {
            XNode.Node n = ConceptProgressionTree.Tree.nodes.Find((XNode.Node x) => (x is CardNode) && (x as CardNode).card != null && (x as CardNode).card.name == "Hrokkall");
            CardNode newNode = ConceptProgressionTree.Tree.CopyNode(n) as CardNode;
            newNode.graph = n.graph;
            newNode.ports = n.ports;
            newNode.position = n.position;
            newNode.name = n.name;
            newNode.card = info;
        }

    }
}
