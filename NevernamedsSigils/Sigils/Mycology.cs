using APIPlugin;
using DiskCardGame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Sirenix;
using InscryptionAPI.Helpers.Extensions;
using Pixelplacement;
using DigitalRuby.LightningBolt;
using static InscryptionAPI.Slots.SlotModificationManager;
using InscryptionAPI.Card;
using Sirenix.Utilities;

namespace NevernamedsSigils
{
    public class Mycology : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Mycology", "When [creature] perishes by combat, opposing creatures are drawn into its slot. If two creatures are drawn into the same slot this way, they become merged.",
                      typeof(Mycology),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part3Rulebook, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 3,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/mycology.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/mycology_pixel.png"));

            ability = newSigil.ability;
        }
        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public static Ability ability;
        public override bool RespondsToDie(bool wasSacrifice, PlayableCard killer)
        {
            return !wasSacrifice && base.Card.OnBoard;
        }
        public override IEnumerator OnDie(bool wasSacrifice, PlayableCard killer)
        {
            CardSlot slot = base.Card.slot;
            //base.Card.UnassignFromSlot();
            List<PlayableCard> cards = slot.GetAdjacentCards();
            cards.RemoveAll((PlayableCard x) => (x.HasAbility(Stalwart.ability) || x.HasTrait(Trait.Giant)));
            if (cards.Count == 1)
            {
                Vector3 midpoint = (cards[0].Slot.transform.position + slot.transform.position) / 2f;
                Tween.Position(cards[0].transform, midpoint + Vector3.up * 0.5f, 0.1f, 0f, Tween.EaseIn, Tween.LoopType.None, null, null, true);
                yield return Singleton<BoardManager>.Instance.AssignCardToSlot(cards[0], slot, 0.1f, null, true);
            }
            else if (cards.Count == 2)
            {
                PlayableCard component1 = cards[0];
                PlayableCard component2 = cards[1];
                

                Tween.Position(component1.transform, slot.transform.position + (Tools.GetActAsInt() == 2 ? Vector3.zero : Vector3.up * 0.2f), 0.1f, 0f, Tween.EaseInOut, Tween.LoopType.None, null, null, true);
                Tween.Position(component2.transform, slot.transform.position + (Tools.GetActAsInt() == 2 ? Vector3.zero : Vector3.up * 0.05f), 0.1f, 0f, Tween.EaseInOut, Tween.LoopType.None, null, null, true);
                yield return new WaitForSeconds(0.1f);

                CardModificationInfo mergeInfo = new CardModificationInfo(component1.Attack + component2.Attack, component1.Health + component2.Health);
                mergeInfo.abilities.AddRange(component1.GetAllAbilities());
                mergeInfo.abilities.AddRange(component2.GetAllAbilities());
                if (component1.Info.Gemified || component2.Info.Gemified) { mergeInfo.gemify = true; }
                mergeInfo.bloodCostAdjustment = component1.BloodCost() + component2.BloodCost();
                mergeInfo.bonesCostAdjustment = component1.BonesCost() + component2.BonesCost();
                mergeInfo.energyCostAdjustment = component1.EnergyCost + component2.EnergyCost;
                List<GemType> gems = new List<GemType>() { };
                gems.AddRange(component1.GemsCost());
                gems.AddRange(component2.GemsCost());
                mergeInfo.addGemCost = gems;


                component1.UnassignFromSlot();
                component2.UnassignFromSlot();
                UnityEngine.Object.Destroy(component1.gameObject);
                UnityEngine.Object.Destroy(component2.gameObject);


                string id = "!MYCOCARD_BASE";
                switch (Tools.GetActAsInt())
                {
                    case 1:
                        id = "SigilNevernamed Mycobeast";
                        break;
                    case 4:
                        id = "SigilNevernamed Mycodaver";
                        break;
                }
                if (base.Card.Info.GetExtendedProperty("MycologyOverride") != null) { id = base.Card.Info.GetExtendedProperty("MycologyOverride"); }

                CardInfo toSpawn = CardLoader.GetCardByName(id);
                toSpawn.mods.Add(mergeInfo);
                yield return base.PreSuccessfulTriggerSequence();
                yield return new WaitForSeconds(0.3f);
                yield return Singleton<BoardManager>.Instance.CreateCardInSlot(toSpawn, slot, 0.15f, false);

                PlayableCard spawnedCard = slot.Card;
               
                
                AudioController.Instance.PlaySound3D("teslacoil_overload", MixerGroup.TableObjectsSFX, slot.transform.position, 1f, 0f, null, null, null, null, false);
                if (Tools.GetActAsInt() != 2)
                {
                    Singleton<TableVisualEffectsManager>.Instance.ThumpTable(0.3f);
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(ResourceBank.Get<GameObject>("Prefabs/Environment/TableEffects/LightningBolt"));
                    gameObject.GetComponent<LightningBoltScript>().EndObject = spawnedCard.gameObject;
                    UnityEngine.Object.Destroy(gameObject, 0.25f);
                }
                Singleton<ResourcesManager>.Instance.ForceGemsUpdate();
                
                yield return new WaitForSeconds(0.25f);
            }
            yield break;
        }
    }
}
