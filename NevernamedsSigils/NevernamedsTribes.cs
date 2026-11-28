using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionAPI.Helpers;
using InscryptionAPI.Helpers.Extensions;
using InscryptionAPI.Totems;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public static class NevernamedsTribes
    {
        public static Tribe Arachnid;
        public static Tribe Crustacean;
        public static Tribe Rodent;

        public static void InitTribes()
        {
            Arachnid = TribeManager.Add("nevernamed.inscryption.sigils", "Arachnid", Plugin.arachnophobiaMode.Value ? Tools.LoadTex("NevernamedsSigils/Resources/Other/webtribe.png") : Tools.LoadTex("NevernamedsSigils/Resources/Other/arachnid_tribe.png"), true, Plugin.arachnophobiaMode.Value ? Tools.LoadTex("NevernamedsSigils/Resources/Other/webcardback.png") : Tools.LoadTex("NevernamedsSigils/Resources/Other/arachnid_cardback.png"));
            Crustacean = TribeManager.Add("nevernamed.inscryption.sigils", "Crustacean", Tools.LoadTex("NevernamedsSigils/Resources/Other/crustacean_tribe.png"), true, Tools.LoadTex("NevernamedsSigils/Resources/Other/crustacean_cardback.png"));
            Rodent = TribeManager.Add("nevernamed.inscryption.sigils", "Rodent", Tools.LoadTex("NevernamedsSigils/Resources/Other/rodent_tribe.png"), true, Tools.LoadTex("NevernamedsSigils/Resources/Other/rodent_cardback.png"));

           /* GameObject crustaceanTotem = Plugin.bundle.LoadAsset<GameObject>("CrustaceanTotemTop");
            TotemManager.NewTopPiece<CrustaceanTotem>("crustacean_totem", "nevernamed.inscryption.sigils", Crustacean, crustaceanTotem);

            GameObject rodentTotem = Plugin.bundle.LoadAsset<GameObject>("RodentTotemTop");
            TotemManager.NewTopPiece<Rodenttotem>("rodent_totem", "nevernamed.inscryption.sigils", Rodent, rodentTotem);*/
        }
    }
    public class CrustaceanTotem : CompositeTotemPiece
    {
        public override void SetData(ItemData data)
        {
            base.SetData(data);
            GameObject eyes = GameObjectExtensions.FindChild(base.gameObject, "Eyes");
            if (eyes)
            {
                this.emissiveRenderer = eyes.GetComponent<Renderer>();
            }
        }
    }

    public class Rodenttotem : CompositeTotemPiece
    {
        public override void SetData(ItemData data)
        {
            base.SetData(data);
            GameObject eyes = GameObjectExtensions.FindChild(base.gameObject, "Eyes");
            if (eyes)
            {
                this.emissiveRenderer = eyes.GetComponent<Renderer>();
            }
        }
    }
}
