using APIPlugin;
using DiskCardGame;
using System;
using System.Collections.Generic;
using System.Text;
using InscryptionAPI.Card;
using UnityEngine;

namespace NevernamedsSigils
{
    public static class Cards
    {
        public static Texture2D blankDecal;
        public static Texture2D blankDecal2;
        public static void Init()
        {
            blankDecal = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/blankdecaltex.png");
            blankDecal2 = Tools.LoadTex("NevernamedsSigils/Resources/Appearances/blankdecaltex.png");

            SigilSetupUtility.NewCard("SigilNevernamed WrigglingPereiopod",
                "Wriggling Pereiopod",
                0,
                2,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/wrigglingpereiopod.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed WormyTail",
                "Wormy Tail",
                0,
                2,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/wormytail.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed Web",
                "Web",
                0,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/web.png"),
                emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/web_emission.png"),
                abilities: new List<Ability>() { WebSigil.ability, Remove.ability, Ability.Reach },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout },
                preventBones: true
                );

            SigilSetupUtility.NewCard("SigilNevernamed Guts",
                "Guts",
                0,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/guts.png"),
                emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/guts_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/guts_pixel.png"),
                abilities: new List<Ability>() { Ability.Evolve },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout },
                defaultEvolutionCard: "SigilNevernamed FesteringGuts",
                defaultEvolutionTurns: 3
                );

            SigilSetupUtility.NewCard("SigilNevernamed FesteringGuts",
                "Festering Guts",
                0,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/festeringguts.png"),
                emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/festeringguts_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/festeringguts_pixel.png"),
                abilities: new List<Ability>() { Doomed.ability },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout }
                );

            SigilSetupUtility.NewCard("SigilNevernamed Act2EmptyVessel",
                "Empty Vessel",
                0,
                2,
                new List<CardMetaCategory> { },
                CardTemple.Tech,
                description: "",
                energyCost: 1,
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/act2emptyves_pixel.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed ClawLeft",
                "Claw",
                1,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/claw_left.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/clawleft_pixel.png"),
                abilities: new List<Ability>() { CrookedStrikeRight.ability, Claw.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { }
                );

            SigilSetupUtility.NewCard("SigilNevernamed ClawRight",
                "Claw",
                1,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/claw_right.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/clawright_pixel.png"),
                abilities: new List<Ability>() { CrookedStrikeLeft.ability, Claw.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { }
                );

            SigilSetupUtility.NewCard("SigilNevernamed CloneGrub",
                "Clone Grub",
                0,
                2,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/clonegrub.png"),
                emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/clonegrub_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/clonegrub_pixel.png"),
                abilities: new List<Ability>() { Ability.Evolve }
                );

            SigilSetupUtility.NewCard("SigilNevernamed EnchantedPine",
                "Enchanted Pine",
                0,
                3,
                new List<CardMetaCategory> { },
                CardTemple.Wizard,
                description: "",
                abilities: new List<Ability>() { Ability.Reach, Ability.GemDependant },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/enchantedpine_pixel_better.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed UnnaturalCreature",
               "Unnatural Creature",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcreature.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcreature_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/unnaturalcreature_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed ShadowedCreature",
               "Shadowed Creature",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               abilities: new List<Ability>() { Ability.Brittle },
               description: "",
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/shadowedcreature.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/shadowedcreature_emission.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Mess",
               "Mess",
               0,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
                abilities: new List<Ability>() { Ability.DebuffEnemy },
                specialAbilities: new List<SpecialTriggeredAbility>() { PoopDeck.ability },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mess.png"),
               pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/mess_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Termite",
               "Termite",
               1,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bonesCost: 2,
                tribes: new List<Tribe>() { Tribe.Insect },
                abilities: new List<Ability>() { },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/termite.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/termite_pixel.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/termite_emission.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed SwarmedMayfly",
               "Mayfly",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bonesCost: 1,
                tribes: new List<Tribe>() { Tribe.Insect },
                abilities: new List<Ability>() { Ability.Flying, Ability.Brittle },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mayfly.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mayfly_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/mayfly_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed CopiedProspecter",
               "The Prospector",
               2,
               3,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bloodCost: 2,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.WhackAMole, GoldRush.ability },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/copiedprospector.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/copiedprospector_emission.png"),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground }
               );

            SigilSetupUtility.NewCard("SigilNevernamed CopiedRoyal",
               "Royal Dominguez",
               1,
               3,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bonesCost: 5,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.SkeletonStrafe, FireInTheHole.ability },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/copiedroyal.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/copiedroyal_emission.png"),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground },
                overrideSkeletonCrewID: "SkeletonPirate"
               );

            SigilSetupUtility.NewCard("SigilNevernamed RemoteController",
               "Remote Controller",
               0,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
               energyCost: 1,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/remotecontroller.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/remotecontroller_pixel.png")
               ).SetExtendedProperty("IsRemoteController", "Yes");

            SigilSetupUtility.NewCard("SigilNevernamed SpiritBeast",
               "Spirit Beast",
               1,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bloodCost: 1,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/spiritbeast.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/spiritbeast_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/spiritbeast_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Bud",
                "Bud",
                0,
                3,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/bud.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/bud_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/bud_pixel.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed GrimoraBud",
                "Bud",
                0,
                3,
                new List<CardMetaCategory> { },
                CardTemple.Undead,
                description: "",
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/grimorabud.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/grimorabud_emission.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed Vomit",
                "Vomit",
                0,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                abilities: new List<Ability>() { Ability.PreventAttack, Doomed.ability },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/vomit.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/vomit_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/vomit_pixel.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed VomitGrimora",
                "Vomit",
                0,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Undead,
                description: "",
                abilities: new List<Ability>() { Ability.PreventAttack, Doomed.ability },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/vomitgrimora.png")
                );

            SigilSetupUtility.NewCard("SigilNevernamed WolfPelt",
               "Wolf Pelt", 0, 2, new List<CardMetaCategory> { }, CardTemple.Nature, description: "",
                abilities: new List<Ability>() { }, traits: new List<Trait>() { Trait.Pelt, Trait.Terrain },
                specialAbilities: new List<SpecialTriggeredAbility>() { Act2SpawnLice.ability },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/wolfpelt_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Payload",
               "Payload", 0, 1, new List<CardMetaCategory> { }, CardTemple.Nature, description: "",
                abilities: new List<Ability>() { Endangered.ability, Ability.ExplodeOnDeath }, traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/payload.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/payload_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Components",
               "Components", 0, 1, new List<CardMetaCategory> { }, CardTemple.Tech, description: "",
                abilities: new List<Ability>() { }, traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/components.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed GutsGrimora",
               "Guts", 0, 1, new List<CardMetaCategory> { }, CardTemple.Undead, description: "",
                abilities: new List<Ability>() { Doomed.ability }, traits: new List<Trait>() { },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/gutsgrimora.png")
               ).SetExtendedProperty("CustomDoomedDuration", "4");

            SigilSetupUtility.NewCard("SigilNevernamed RawMeat",
              "Raw Meat", 0, 1, new List<CardMetaCategory> { }, CardTemple.Nature, description: "",
               abilities: new List<Ability>() { }, traits: new List<Trait>() { },
               appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                 pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/rawmeat_pixel.png"),
                 preventBones: true
              );

            SigilSetupUtility.NewCard("SigilNevernamed ExcisedPowerCell",
              "Excised Power Cell", 0, 1, new List<CardMetaCategory> { }, CardTemple.Tech, description: "",
               abilities: new List<Ability>() { Ability.GainBattery, Recharge.ability }, traits: new List<Trait>() { Trait.Terrain },
               appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                 pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/excisedpowercell_pixel.png"),
                 preventBones: true
              );

            SigilSetupUtility.NewCard("SigilNevernamed BoneEffigy",
              "Bone Effigy", 0, 1, new List<CardMetaCategory> { }, CardTemple.Undead, description: "",
               abilities: new List<Ability>() { BoneDuke.ability, Unhammerable.ability }, traits: new List<Trait>() { Trait.Terrain },
               appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                 pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/boneeffigy_pixel.png")
              );

            SigilSetupUtility.NewCard("SigilNevernamed DesecratedMox",
             "Desecrated Mox", 0, 1, new List<CardMetaCategory> { }, CardTemple.Wizard, description: "",
              abilities: new List<Ability>() { MysteryMox.ability }, traits: new List<Trait>() { Trait.Terrain, Trait.Gem },
              appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/desecratedmox_pixel.png"),
                preventBones: true
             );

            SigilSetupUtility.NewCard("SigilNevernamed LooseFlesh",
               "Loose Flesh", 0, 1, new List<CardMetaCategory> { }, CardTemple.Nature, description: "",
                abilities: new List<Ability>() { Ability.Morsel },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/looseflesh.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/looseflesh_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed LooseFleshGrimora",
               "Loose Flesh", 0, 1, new List<CardMetaCategory> { }, CardTemple.Undead, description: "",
                abilities: new List<Ability>() { BoneSpurs.ability, Remove.ability },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/loosefleshgrimora.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed RubyPillar",
             "Ruby Pillar", 0, 4, new List<CardMetaCategory> { }, CardTemple.Wizard, description: "",
              abilities: new List<Ability>() { Ability.GainGemOrange, Ability.Reach }, traits: new List<Trait>() { Trait.Terrain, Trait.Gem },
              appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/rubypillar_pixel.png")
             );

            SigilSetupUtility.NewCard("SigilNevernamed EmeraldPillar",
             "Emerald Pillar", 0, 4, new List<CardMetaCategory> { }, CardTemple.Wizard, description: "",
              abilities: new List<Ability>() { Ability.GainGemGreen, Ability.Reach }, traits: new List<Trait>() { Trait.Terrain, Trait.Gem },
              appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/emeraldpillar_pixel.png")
             );

            SigilSetupUtility.NewCard("SigilNevernamed SapphirePillar",
             "Sapphire Pillar", 0, 4, new List<CardMetaCategory> { }, CardTemple.Wizard, description: "",
              abilities: new List<Ability>() { Ability.GainGemBlue, Ability.Reach }, traits: new List<Trait>() { Trait.Terrain, Trait.Gem },
              appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/sapphirepillar_pixel.png")
             );

            SigilSetupUtility.NewCard("SigilNevernamed Act2GoldNugget",
             "Gold Nugget", 0, 2, new List<CardMetaCategory> { }, CardTemple.Wizard, description: "",
              abilities: new List<Ability>() { }, traits: new List<Trait>() { Trait.Terrain },
              appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CustomAppearances.PixelGoldBackground },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/goldnugget_pixel.png")
             );

            SigilSetupUtility.NewCard("SigilNevernamed MagicBomb",
            "Magic Bomb", 0, 1, new List<CardMetaCategory> { }, CardTemple.Wizard, description: "",
             abilities: new List<Ability>() { Ability.ExplodeOnDeath }, traits: new List<Trait>() { Trait.Terrain },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/magicbomb.png"),
               pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/magicbomb_pixel.png")
            );

            SigilSetupUtility.NewCard("SigilNevernamed SapphireSkeleton",
             "Sapphire Skeleton", 1, 1, new List<CardMetaCategory> { }, CardTemple.Undead, description: "",
              abilities: new List<Ability>() { Ability.Brittle, Ability.GainGemBlue },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/sapphireskeleton_pixel.png"));

            SigilSetupUtility.NewCard("SigilNevernamed RubySkeleton",
             "Ruby Skeleton", 1, 1, new List<CardMetaCategory> { }, CardTemple.Undead, description: "",
              abilities: new List<Ability>() { Ability.Brittle, Ability.GainGemOrange },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/rubyskeleton_pixel.png"));

            SigilSetupUtility.NewCard("SigilNevernamed EmeraldSkeleton",
             "Emerald Skeleton", 1, 1, new List<CardMetaCategory> { }, CardTemple.Undead, description: "",
              abilities: new List<Ability>() { Ability.Brittle, Ability.GainGemGreen },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/emeraldskeleton_pixel.png"));

            SigilSetupUtility.NewCard("SigilNevernamed PinnacleMox",
             "Pinnacle Mox", 0, 1, new List<CardMetaCategory> { CardMetaCategory.Rare }, CardTemple.Wizard, description: "",
              abilities: new List<Ability>() { PerfectForm.ability },
              traits: new List<Trait>() { Trait.Terrain, Trait.Gem },
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/pinnaclemox_pixel.png"));

            SigilSetupUtility.NewCard("SigilNevernamed Flea",
               "Flea",
               0,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bonesCost: 2,
                tribes: new List<Tribe>() { Tribe.Insect },
                abilities: new List<Ability>() { Eager.ability, Frail.ability },
               defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/flea.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/flea_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/flea_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Swabber",
               "Swabber", 2, 2, new List<CardMetaCategory> { }, CardTemple.Nature, description: "",
                abilities: new List<Ability>() { },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { },
                  defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/swabber.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Micromachine",
               "Micromachine",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
               energyCost: 2,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/micromachine.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/micromachine_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed VagrantSpirit",
               "Vagrant Spirit",
               1,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Undead,
               description: "",
               bonesCost: 3,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/vagrantspirit.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/vagrantspirit_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/vagrantspirit_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Endoskeleton",
               "Endoskeleton",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Brittle },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/endoskeleton.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/endoskeleton_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed SkeletalBeast",
               "Skeletal Beast",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Brittle },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/skeletalbeast.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/skeletalbeast_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/skeletalbeast_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Buttress",
               "Buttress",
               0,
               3,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/buttress.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/buttress_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed UnnaturalContraption",
               "Unnatural Contraption",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcontraption.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/unnaturalcontraption_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed UnnaturalCadaver",
               "Unnatural Cadaver",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Undead,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcadaver.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcadaver_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/unnaturalcadaver_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed CarrotOnAStick",
               "Carrot On A Stick",
               0,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
               bonesCost: 1,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.TerrainLayout, CardAppearanceBehaviour.Appearance.TerrainBackground },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/carrotonastick.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/carrotonastick_emission.png")
               ).SetExtendedProperty("IsRemoteController", "Yes");

            SigilSetupUtility.NewCard("SigilNevernamed MindController",
               "Mind Controller",
               0,
               2,
               new List<CardMetaCategory> { },
               CardTemple.Undead,
               description: "",
               bonesCost: 1,
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mindcontroller.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mindcontroller_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/mindcontroller_pixel.png")
               ).SetExtendedProperty("IsRemoteController", "Yes");

            SigilSetupUtility.NewCard("SigilNevernamed Mycobot",
               "Unnatural Cadaver",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Undead,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcadaver.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/unnaturalcadaver_emission.png"),
                pixelTex: Tools.LoadTex("NevernamedsSigils/Resources/PixelCards/unnaturalcadaver_pixel.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Mycobeast",
               "Mycobeast",
               0,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mycobeast.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mycobeast_emission.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed Mycodaver",
               "Mycodaver",
               0,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Undead,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mycodaver.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/mycodaver_emission.png")
               );

            SigilSetupUtility.NewCard("SigilNevernamed EmeraldEndoskeleton",
               "Emerald Endoskeleton",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Brittle, Ability.GainGemGreen },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/emeraldendoskeleton.png"),
                decals: new List<UnityEngine.Texture>() { blankDecal, blankDecal, Tools.LoadTex("NevernamedsSigils/Resources/Cards/emeraldendoskeleton_decal.png") }
               );

            SigilSetupUtility.NewCard("SigilNevernamed RubyEndoskeleton",
               "Ruby Endoskeleton",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Brittle, Ability.GainGemOrange },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/rubyendoskeleton.png"),
                decals: new List<UnityEngine.Texture>() { blankDecal, blankDecal, Tools.LoadTex("NevernamedsSigils/Resources/Cards/rubyendoskeleton_decal.png") }
               );

            SigilSetupUtility.NewCard("SigilNevernamed SapphireEndoskeleton",
               "Sapphire Endoskeleton",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Tech,
               description: "",
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Brittle, Ability.GainGemBlue },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/sapphireendoskeleton.png"),
                decals: new List<UnityEngine.Texture>() { blankDecal, blankDecal, Tools.LoadTex("NevernamedsSigils/Resources/Cards/sapphireendoskeleton_decal.png") }
               );

            SigilSetupUtility.NewCard("SigilNevernamed Fox",
               "Fox",
               2,
               3,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               bloodCost: 2,
               description: "The conniving fox, it able to go nearly unnoticed- at least for a time.",
                tribes: new List<Tribe>() { Tribe.Canine },
                abilities: new List<Ability>() { Sneaky.ability },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/fox.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/fox_emission.png"),
               defaultEvolutionName: "Fantastic Fox"
               );

            SigilSetupUtility.NewCard("SigilNevernamed FoxKit",
               "Fox Kit",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               bloodCost: 1,
               description: "A young and inexperienced fox kit. It is clumsy, and helpless on the field. But soon...",
                tribes: new List<Tribe>() { Tribe.Canine },
                abilities: new List<Ability>() { Ability.Evolve },
                defaultTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/foxkit.png"),
               emissionTex: Tools.LoadTex("NevernamedsSigils/Resources/Cards/foxkit_emission.png"),
               defaultEvolutionCard: "SigilNevernamed Fox"
               );

            SigilSetupUtility.NewCard("SigilNevernamed BabySpider",
               "Baby Spider",
               1,
               1,
               new List<CardMetaCategory> { },
               CardTemple.Nature,
               bloodCost: 0,
               bonesCost: 2,
               description: "",
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex(Plugin.arachnophobiaMode.Value == true ? "NevernamedsSigils/Resources/Cards/babyspiderphobia.png" : "NevernamedsSigils/Resources/Cards/babyspider.png"),
               emissionTex: Tools.LoadTex(Plugin.arachnophobiaMode.Value == true ? "NevernamedsSigils/Resources/Cards/babyspiderphobia_emission.png" : "NevernamedsSigils/Resources/Cards/babyspider_emission.png"),
               pixelTex: Tools.LoadTex(Plugin.arachnophobiaMode.Value == true ? "NevernamedsSigils/Resources/Cards/babyspiderphobia_pixel.png" : "NevernamedsSigils/Resources/Cards/babyspider_pixel.png"),
               defaultEvolutionName: "Adult Spider"
               );
        }
    }
}
