using APIPlugin;
using DiskCardGame;
using System;
using System.Collections;
using System.Text;
using UnityEngine;
using System.Collections.Generic;

using InscryptionAPI.Card;
using Pixelplacement;

namespace NevernamedsSigils
{
    public class ReactiveAudioBehaviour : SpecialCardBehaviour
    {
        public static SpecialTriggeredAbility ability;

        public static void Init()
        {
            ability = SpecialTriggeredAbilityManager.Add("nevernamed.inscryption.sigils", "ReactiveAudioBehaviour", typeof(ReactiveAudioBehaviour)).Id;
        }

        public override bool RespondsToDrawn()
        {
            return base.Card.Info != null && base.Card.HasExtendedProperty("ReactiveAudioBehaviour_DrawnAudio");
        }
        public override IEnumerator OnDrawn()
        {
            string audio = base.Card.Info.GetExtendedProperty("ReactiveAudioBehaviour_DrawnAudio");
            Play(audio);
            yield break;
        }
        public override bool RespondsToResolveOnBoard()
        {
            return base.Card.Info != null && base.Card.HasExtendedProperty("ReactiveAudioBehaviour_ResolveAudio");
        }
        public override IEnumerator OnResolveOnBoard()
        {
            string audio = base.Card.Info.GetExtendedProperty("ReactiveAudioBehaviour_ResolveAudio");
            Play(audio);
            yield break;
        }

        public override bool RespondsToPreDeathAnimation(bool wasSacrifice)
        {
            return base.Card.Info != null && (base.Card.HasExtendedProperty("ReactiveAudioBehaviour_PreDeathAnimAudio") || base.Card.HasExtendedProperty("ReactiveAudioBehaviour_PreSacrificeAnimAudio"));
        }
        public override IEnumerator OnPreDeathAnimation(bool wasSacrifice)
        {
            string audio = base.Card.Info.GetExtendedProperty("ReactiveAudioBehaviour_PreDeathAnimAudio");
            if (wasSacrifice && base.Card.HasExtendedProperty("ReactiveAudioBehaviour_PreSacrificeAnimAudio")) audio = base.Card.Info.GetExtendedProperty("ReactiveAudioBehaviour_PreSacrificeAnimAudio");
            if (!string.IsNullOrEmpty(audio)) Play(audio);
            yield break;
        }

        public override bool RespondsToDie(bool wasSacrifice, PlayableCard killer)
        {
            return base.Card.Info != null && (base.Card.HasExtendedProperty("ReactiveAudioBehaviour_DeathAudio") || base.Card.HasExtendedProperty("ReactiveAudioBehaviour_SacrificeAudio"));
        }
        public override IEnumerator OnDie(bool wasSacrifice, PlayableCard killer)
        {
            string audio = base.Card.Info.GetExtendedProperty("ReactiveAudioBehaviour_DeathAudio");
            if (wasSacrifice && base.Card.HasExtendedProperty("ReactiveAudioBehaviour_SacrificeAudio")) audio = base.Card.Info.GetExtendedProperty("ReactiveAudioBehaviour_SacrificeAudio");
            if (!string.IsNullOrEmpty(audio)) Play(audio);
            yield break;
        }

        public void Play(string audio)
        {
            if (Tools.GetActAsInt() == 2)
            {
                AudioController.Instance.PlaySound2D(audio, MixerGroup.None, 1f, 0f, null, null, null, null, false);
            }
            else
            {
                AudioController.Instance.PlaySound3D(audio, MixerGroup.TableObjectsSFX, base.Card.transform.position, 1f, 0f, null, null, null, null, false);
            }
        }

        //AUDIOS
        //teslacoil_overload
        //glitch_card_played
        //toneless_negate
        //creepy_cue_long_lower
        //angler_fish_enter
    }
}
