using APIPlugin;
using DiskCardGame;
using Pixelplacement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public class Mutate : ActivatedAbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Mutate", "When [creature] destroys another creature, this gains 1 point. When activated, the owner is presented with a choice of three sigils to augment the card til the end of battle. Selecting a sigil spends points, and the more points accumulated when the sigil is activated, the higher quality the presented sigils will be.",
                      typeof(Mutate),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook },
                      powerLevel: 2,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_rulebook.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/Activated/mutate_pixel.png"),
                      isActivated: true);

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
        public override bool CanActivate()
        {
            return (CurrentPower > 0);
        }
        public override void ManagedUpdate()
        {
            if (CurrentPower > 5) CurrentPower = 5;
            if (CurrentPower < 0) CurrentPower = 0;
            if (LastSetPower != CurrentPower && Tools.GetActAsInt() != 2)
            {
                base.Card.RenderInfo.OverrideAbilityIcon(ability, icons[CurrentPower]);
                base.Card.RenderCard();
                LastSetPower = CurrentPower;
            }
            base.ManagedUpdate();
        }
        public int LastSetPower;
        public int CurrentPower;
        public override bool RespondsToOtherCardResolve(PlayableCard otherCard)
        {
            return otherCard == base.Card;
        }
        public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
        {
            base.Card.RenderInfo.OverrideAbilityIcon(ability, icons[CurrentPower]);
            base.Card.RenderCard();
            yield break;
        }
        public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
        {
            return killer == base.Card;
        }
        public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
        {
            if (CurrentPower < 5)
            {
                CurrentPower++;
            }
            yield break;
        }

        private static Dictionary<int, Texture> icons = new Dictionary<int, Texture>()
        {
            {0,Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_0.png") },
            {1,Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_1.png") },
            {2,Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_2.png") },
            {3,Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_3.png") },
            {4,Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_4.png") },
            {5,Tools.LoadTex("NevernamedsSigils/Resources/Sigils/Activated/UpgradeSubroutine/mutate_5.png") },
        };
        public override IEnumerator Activate()
        {
            yield return base.PreSuccessfulTriggerSequence();

            AbilityMetaCategory cat = AbilityMetaCategory.Part1Modular;
            switch (Tools.GetActAsInt())
            {
                case 2:
                    cat = Plugin.Part2Modular;
                    break;
                case 3:
                    cat = AbilityMetaCategory.Part3Modular;
                    break;
                case 4:
                    cat = Plugin.GrimoraModChair2;
                    break;
                case 5:
                    cat = AbilityMetaCategory.MagnificusRulebook;
                    break;
            }

            List<CardInfo> selectionOptions = new List<CardInfo>();
            List<Ability> learnedAbilities = AbilitiesUtil.GetLearnedAbilities(false, CurrentPower - 1, CurrentPower, cat);
            learnedAbilities.RemoveAll((Ability x) => base.Card.HasAbility(x));
            if (learnedAbilities.Count > 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Ability ab = learnedAbilities[SeededRandom.Range(0, learnedAbilities.Count, base.GetRandomSeed())];
                    learnedAbilities.Remove(ab);
                    CardInfo newClone = CardTools.TrueClone(base.Card.Info);
                    newClone.Mods.Add(new CardModificationInfo(ab) { singletonId = "MutateCardSelectionChoice" });
                    selectionOptions.Add(newClone);
                }

                //Select Card
                CardInfo selectedCard = null;
                if (Tools.GetActAsInt() == 2)
                {
                    yield return SpecialCardSelectionHandler.ChoosePixelCard(delegate (CardInfo c)
                    {
                        selectedCard = c;
                    }, selectionOptions);
                }
                else
                {
                    yield return SpecialCardSelectionHandler.DoSpecialCardSelectionReturn(delegate (CardInfo c)
                    {
                        selectedCard = c;
                    }, selectionOptions);
                }

                Ability toAdd = selectedCard.Mods.Find((CardModificationInfo x) => x.singletonId == "MutateCardSelectionChoice").abilities[0];

                CardModificationInfo permamod = new CardModificationInfo(toAdd);
                if (AbilitiesUtil.GetInfo(toAdd).powerLevel == 0) { CurrentPower -= 1; }
                else CurrentPower -= AbilitiesUtil.GetInfo(toAdd).powerLevel;

                yield return new WaitForSeconds(0.15f);
                base.Card.Anim.PlayTransformAnimation();
                yield return new WaitForSeconds(0.15f);
                base.Card.AddTemporaryMod(permamod);
                base.Card.RenderCard();
                Singleton<ViewManager>.Instance.SwitchToView(View.Board, false, false);
                ViewManager.Instance.Controller.LockState = ViewLockState.Unlocked;
            }



            yield return base.LearnAbility(0.1f);

            yield break;
        }
    }
}