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
    public class Medicinal : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Medicinal", "When [creature] is played, it heals all friendly creatures by 2 and removes all negative sigils from friendly creatures.",
                      typeof(Medicinal),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular, Plugin.Part2Modular, AbilityMetaCategory.GrimoraRulebook, Plugin.GrimoraModChair3 },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: false,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/medicinal.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/medicinal_pixel.png"));

            Medicinal.ability = newSigil.ability;
        }
        public static Ability ability;

        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public override bool RespondsToResolveOnBoard()
        {
            return true;
        }
        private void CheckAndMaybeRemoveAbility(PlayableCard card, Ability ability)
        {
            AbilityInfo info = AbilitiesUtil.GetInfo(ability);
            if (info && info.powerLevel < 0)
            {
                card.TemporarilyRemoveAbilityFromCard(ability);
            }
        }
        public override IEnumerator OnResolveOnBoard()
        {
            yield return new WaitForSeconds(0.15f);

            if (base.Card && base.Card.slot)
            {
                List<CardSlot> availableSlots = new List<CardSlot>();
                if (base.Card.slot.IsPlayerSlot) availableSlots.AddRange(Singleton<BoardManager>.Instance.GetSlots(true));
                else availableSlots.AddRange(Singleton<BoardManager>.Instance.GetSlots(false));

                yield return base.PreSuccessfulTriggerSequence();

                foreach (CardSlot validSlot in availableSlots)
                {
                    if (validSlot && validSlot.Card)
                    {
                        PlayableCard targCard = validSlot.Card;
                        if (targCard.Health < targCard.MaxHealth)
                        {
                            targCard.HealDamage(Mathf.Min(2, (targCard.MaxHealth - targCard.Health)));
                        }

                        for (int i = targCard.Info.abilities.Count - 1;i >= 0;i--)
                        {
                            CheckAndMaybeRemoveAbility(targCard, targCard.Info.abilities[i]);

                        }
                        for (int j = targCard.temporaryMods.Count - 1; j >= 0;j--)
                        {
                            CardModificationInfo inst = targCard.temporaryMods[j];
                            for (int j2 = inst.abilities.Count - 1; j2 >= 0; j2--)
                            {
                                CheckAndMaybeRemoveAbility(targCard, inst.abilities[j2]);
                            }
                        }
                        for (int k = targCard.Info.mods.Count - 1; k >= 0; k--)
                        {
                            CardModificationInfo inst = targCard.Info.mods[k];
                            for (int k2 = inst.abilities.Count - 1; k2 >= 0; k2--)
                            {
                                CheckAndMaybeRemoveAbility(targCard, inst.abilities[k2]);
                            }
                        }
                    }
                }

                yield return new WaitForSeconds(0.3f);
                yield return base.LearnAbility(0.1f);
            }

            yield break;

        }

    }
}
