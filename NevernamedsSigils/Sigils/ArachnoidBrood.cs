using APIPlugin;
using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionAPI.Helpers.Extensions;
using InscryptionAPI.Triggers;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class ArachnoidBrood : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Arachnoid Brood", "While [creature] is on the board, when any creature that is not a Baby Spider perishes by combat, a Baby Spider is created in a random space.",
                      typeof(ArachnoidBrood),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/arachnoidbrood.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/arachnoidbrood_pixel.png"),
                      triggerText: "[creature] breeds another spider!");

            ability = newSigil.ability;
        }
        public static Ability ability;
        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public string CardToSpawn
        {
            get
            {
                if (base.Card.Info.GetExtendedProperty("ArachnoidBroodOverride") != null) { return base.Card.Info.GetExtendedProperty("ArachnoidBroodOverride"); }
                return "SigilNevernamed BabySpider";
            }
        }
        public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
        {
            return card.Info.name != CardToSpawn && Singleton<BoardManager>.Instance.AllSlots.FindAll((CardSlot x) => x.Card == null).Count > 0 && base.Card.OnBoard && base.Card.NotDead() && fromCombat;
        }
        public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
        {
            Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
            yield return base.PreSuccessfulTriggerSequence();
            yield return new WaitForSeconds(0.1f);

            CardSlot slot = Tools.SeededRandomElement(Singleton<BoardManager>.Instance.AllSlots.FindAll((CardSlot x) => x.Card == null));
            if (slot != null)
            {
                CardInfo cardByName = CardLoader.GetCardByName(CardToSpawn);
                ModifySpawnedCard(cardByName);
                yield return Singleton<BoardManager>.Instance.CreateCardInSlot(cardByName, slot, 0.15f, true);
            }
            yield return new WaitForSeconds(0.2f);
            yield return base.LearnAbility(0.1f);
            yield break;
        }
        private void ModifySpawnedCard(CardInfo card)
        {
            List<Ability> abilities = base.Card.Info.Abilities;
            foreach (CardModificationInfo cardModificationInfo in base.Card.TemporaryMods)
            {
                abilities.AddRange(cardModificationInfo.abilities);
            }
            abilities.RemoveAll((Ability x) => x == this.Ability);
            CardModificationInfo cardModificationInfo2 = new CardModificationInfo();
            if (Tools.GetActAsInt() == 1) cardModificationInfo2.fromCardMerge = true;
            cardModificationInfo2.abilities = abilities;
            if (abilities.Count > 0)
            {
                card.Mods.Add(cardModificationInfo2);
            }
        }
    }
}