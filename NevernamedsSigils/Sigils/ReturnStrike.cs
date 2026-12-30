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
    public class ReturnStrike : AbilityBehaviour
    {
        public static void Init()
        {
            AbilityInfo newSigil = SigilSetupUtility.MakeNewSigil("Return Strike", "When [creature] is struck, it attacks in retaliation.",
                      typeof(ReturnStrike),
                      categories: new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook, AbilityMetaCategory.Part1Modular, Plugin.Part2Modular, Plugin.GrimoraModChair2, AbilityMetaCategory.GrimoraRulebook },
                      powerLevel: 4,
                      stackable: false,
                      opponentUsable: true,
                      tex: Tools.LoadTex("NevernamedsSigils/Resources/Sigils/returnstrike.png"),
                      pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelSigils/returnstrike_pixel.png"));

            ReturnStrike.ability = newSigil.ability;
        }
        public static Ability ability;
        private int HealthLastTurn;
        private int attacksWithUnchangedHealthSinceStartOfTurn = 0;

        public override Ability Ability
        {
            get
            {
                return ability;
            }
        }
        public override bool RespondsToUpkeep(bool playerUpkeep)
        {
            return true;
        }
        public override IEnumerator OnUpkeep(bool playerUpkeep)
        {
            attacksWithUnchangedHealthSinceStartOfTurn = 0;
            HealthLastTurn = base.Card.Health;
            yield break;
        }
        public override bool RespondsToResolveOnBoard()
        {
            return true;
        }
        public override IEnumerator OnResolveOnBoard()
        {
            hasAlreadyAttackedOnceWhileDead = false;
            attacksWithUnchangedHealthSinceStartOfTurn = 0;
            HealthLastTurn = base.Card.Health;
            yield break;
        }
        private bool hasAlreadyAttackedOnceWhileDead = false;
        public override bool RespondsToTakeDamage(PlayableCard source)
        {
            return (base.Card && base.Card.OnBoard && (source == null || source.Health > 0));
        }
        public override IEnumerator OnTakeDamage(PlayableCard source)
        {
            if (base.Card && base.Card.Health <= 0)
            {
                if (hasAlreadyAttackedOnceWhileDead) yield break;
                else hasAlreadyAttackedOnceWhileDead = true;
            }

            if (base.Card.Health == HealthLastTurn)
            {
                attacksWithUnchangedHealthSinceStartOfTurn++;
            }
            HealthLastTurn = base.Card.Health;

            if (attacksWithUnchangedHealthSinceStartOfTurn > 10)
            {
                Singleton<ViewManager>.Instance.SwitchToView(View.BossCloseup, false, true);
                yield return new WaitForSeconds(0.25f);
                yield return Singleton<TextDisplayer>.Instance.ShowUntilInput("Enough.", -0.65f, 0.4f, Emotion.Neutral, TextDisplayer.LetterAnimation.WavyJitter, DialogueEvent.Speaker.Single, null, true);
                yield return new WaitForSeconds(0.25f);
                Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
            }
            else
            {
                yield return base.PreSuccessfulTriggerSequence();
                base.Card.Anim.StrongNegationEffect();
                yield return new WaitForSeconds(0.55f);
                FakeCombatHandler.FakeCombatThing fakecombat = new FakeCombatHandler.FakeCombatThing();
                yield return fakecombat.FakeCombat(!base.Card.OpponentCard, null, base.Card.slot);
                yield return base.LearnAbility(0.4f);
            }
            yield break;
        }
    }
}
