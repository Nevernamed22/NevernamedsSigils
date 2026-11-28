using APIPlugin;
using DiskCardGame;
using System;
using System.Collections;
using System.Text;
using UnityEngine;
using System.Collections.Generic;

using InscryptionAPI.Card;

namespace NevernamedsSigils
{
    public class UnopposedShifter : SpecialCardBehaviour
    {
        public static SpecialTriggeredAbility ability;

        public static void Init()
        {
            ability = SpecialTriggeredAbilityManager.Add("nevernamed.inscryption.sigils", "UnopposedShifter", typeof(UnopposedShifter)).Id;
        }

        public bool ShouldTransform()
        {
            if (base.PlayableCard && base.PlayableCard.OnBoard && base.PlayableCard.slot && base.PlayableCard.slot.opposingSlot && (base.PlayableCard.slot.opposingSlot.Card == null || base.PlayableCard.slot.opposingSlot.Card.Dead))
            {
                return true;
            }
            return false;
        }
        public override bool RespondsToResolveOnBoard() { return true; }
        public override IEnumerator OnResolveOnBoard()
        {
            yield return MaybeTransform();
            yield break;
        }
        public override bool RespondsToUpkeep(bool playerUpkeep) { return true; }
        public override IEnumerator OnUpkeep(bool playerUpkeep)
        {
            yield return MaybeTransform();
            yield break;
        }
        public override bool RespondsToOtherCardResolve(PlayableCard otherCard) { return true; }
        public override IEnumerator OnOtherCardResolve(PlayableCard otherCard)
        {
            yield return MaybeTransform();
            yield break;
        }
        public override bool RespondsToOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer) { return true; }
        public override IEnumerator OnOtherCardDie(PlayableCard card, CardSlot deathSlot, bool fromCombat, PlayableCard killer)
        {
            yield return MaybeTransform();
            yield break;
        }
        public override bool RespondsToOtherCardAssignedToSlot(PlayableCard otherCard) { return true; }
        public override IEnumerator OnOtherCardAssignedToSlot(PlayableCard otherCard)
        {
            yield return MaybeTransform();
            yield break;
        }

        private IEnumerator MaybeTransform()
        {
            if (ShouldTransform())
            {
                if (Card.Info.GetExtendedProperty("UnopposedShifterTransformation") != null)
                {
                    CardInfo target = CardLoader.GetCardByName(Card.Info.GetExtendedProperty("UnopposedShifterTransformation"));
                    foreach (CardModificationInfo mod in base.Card.Info.Mods.FindAll((CardModificationInfo x) => !x.nonCopyable))
                    {
                        CardModificationInfo clone = (CardModificationInfo)mod.Clone();
                        target.Mods.Add(clone);
                    }
                    yield return base.PlayableCard.TransformIntoCard(target);
                    Singleton<ResourcesManager>.Instance.ForceGemsUpdate();
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }
    }
}
