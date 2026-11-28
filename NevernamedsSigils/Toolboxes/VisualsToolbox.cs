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
   public static class VisualsToolbox
    {
        //Static Objects
        public static GameObject Particle;

        public static void SpawnParticlesOnCard(this PlayableCard target, Texture2D tex, float yOffset = 0)
        {
            if (target.Anim && target.Anim is PaperCardAnimationController)
            {
                PaperCardAnimationController anim = target.Anim as PaperCardAnimationController;
                if (anim.deathParticles)
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(anim.deathParticles);
                    ParticleSystem particle = gameObject.GetComponent<ParticleSystem>();
                    if (particle)
                    {
                        ParticleSystem.MainModule mainMod = particle.main;
                        particle.startColor = Color.white;
                        particle.GetComponent<ParticleSystemRenderer>().material = new Material(particle.GetComponent<ParticleSystemRenderer>().material) { mainTexture = tex };
                        mainMod.startColor = new ParticleSystem.MinMaxGradient(Color.white);
                        gameObject.SetActive(true);
                        gameObject.transform.SetParent(anim.transform);
                        gameObject.transform.position = anim.deathParticles.transform.position;
                        gameObject.transform.localScale = anim.deathParticles.transform.localScale;
                        gameObject.transform.rotation = anim.deathParticles.transform.rotation;

                        particle.transform.position = new Vector3(particle.transform.position.x, particle.transform.position.y + yOffset, particle.transform.position.z);

                        UnityEngine.Object.Destroy(gameObject, 6f);
                    }
                }
            }
            else
            {
                if (Particle == null)
                {
                    Particle = Plugin.bundle.LoadAsset<GameObject>("MiscBurningParticles");
                }
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Particle);
                ParticleSystem particle = gameObject.GetComponent<ParticleSystem>();
                if (particle)
                {
                    ParticleSystem.MainModule mainMod = particle.main;
                    particle.startColor = Color.white;
                    particle.GetComponent<ParticleSystemRenderer>().material = new Material(particle.GetComponent<ParticleSystemRenderer>().material) { mainTexture = tex };
                    //particle.GetComponent<ParticleSystemRenderer>().material.SetColor("_EmissiveColor", new Color(255, 224, 181) * 2);
                    mainMod.startColor = new ParticleSystem.MinMaxGradient(Color.white);
                    gameObject.SetActive(true);
                    gameObject.transform.position = target.transform.position;
                    gameObject.transform.SetParent(target.transform);
                    gameObject.transform.localScale = new Vector3(0.165f, 0.165f, 0.165f);
                    gameObject.transform.rotation = target.transform.rotation;
                    particle.transform.position = new Vector3(particle.transform.position.x, particle.transform.position.y + yOffset, particle.transform.position.z);

                    UnityEngine.Object.Destroy(gameObject, 6f);
                }
            }
        }
        public static IEnumerator CardZapCard(PlayableCard originator, PlayableCard target, float duration)
        {
            Singleton<TableVisualEffectsManager>.Instance.ThumpTable(0.3f);
            AudioController.Instance.PlaySound3D("teslacoil_overload", MixerGroup.TableObjectsSFX, originator.transform.position, 1f, 0f, null, null, null, null, false);
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(ResourceBank.Get<GameObject>("Prefabs/Environment/TableEffects/LightningBolt"));
            gameObject.GetComponent<LightningBoltScript>().StartObject = originator.gameObject;
            gameObject.GetComponent<LightningBoltScript>().EndObject = target.gameObject;
            yield return new WaitForSeconds(duration);
            UnityEngine.Object.Destroy(gameObject, 0.25f);
            gameObject = null;
            yield break;
        }
        public static void FallOntoTable(GameObject obj, bool reverse, float time = 0.3f)
        {
            if (!reverse)
            {
                Vector3 startval = obj.transform.position;
                obj.transform.position += new Vector3(0, 5, 0);
                Tween.Position(obj.transform, startval, time, 0f, Tween.EaseBounce);
            }
            else
            {
                Vector3 targetval = obj.transform.position + new Vector3(0, 5, 0);
                Tween.Position(obj.transform, targetval, time, 0f, Tween.EaseIn);
            }
        }
    }
}
