using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

// V25 Content Expansion
// Run from: Tools > SurvivorChaos > V25 Build New Weapons And Heroes
//
// Adds:
//  - 10 new weapons across all tiers (first Epic + Legendary weapons; the
//    shop already sells Epic rerolls but that pool was empty).
//  - 3 new heroes with the new passives (Lifesteal / Crit / HP Regen).
//  - Upgrades Knight/Ranger/Mage: proper attribute class, passive, description.
//  - Moves all heroes into Resources/Heroes so the hero select screen can
//    list them dynamically. Moving preserves GUIDs, so old references survive.
//
// New weapons clone prefab references (projectiles, visuals, chain effects)
// from existing working weapons of the same behavior type, so no new art or
// prefabs are required. Safe to run multiple times - it skips anything that
// already exists.
public static class V25ContentExpansionBuilder
{
    private const string WeaponRoot = "Assets/Data/Weapons";
    private const string HeroResourceFolder = "Assets/Resources/Heroes";

    [MenuItem("Tools/SurvivorChaos/V25 Build New Weapons And Heroes")]
    public static void BuildAll()
    {
        EnsureFolder("Assets/Data/Weapons/Epic");
        EnsureFolder("Assets/Data/Weapons/Legendary");
        EnsureFolder("Assets/Resources");
        EnsureFolder(HeroResourceFolder);

        // --- Templates (donors for prefab references) ---
        WeaponData meleeTemplate = LoadWeapon("Bloodreaver");
        WeaponData arrowTemplate = LoadWeapon("AshwoodBow");
        WeaponData fireTemplate = LoadWeapon("EmberCore");
        WeaponData frostTemplate = LoadWeapon("FrostShard");
        WeaponData chainTemplate = LoadWeapon("StormSpark");

        if (meleeTemplate == null || arrowTemplate == null || fireTemplate == null || chainTemplate == null)
        {
            Debug.LogError("V25: missing template weapons (Bloodreaver / AshwoodBow / EmberCore / StormSpark). Aborting.");
            return;
        }

        if (frostTemplate == null) frostTemplate = arrowTemplate;

        List<WeaponData> created = new List<WeaponData>();

        // ============ COMMON (hero starting weapons) ============

        WeaponData gorehowl = CloneWeapon(meleeTemplate, "Common", "Gorehowl", w =>
        {
            w.weaponName = "Gorehowl";
            w.description = "A flayer's axe that opens wounds which refuse to close.";
            w.cultType = CultType.CrimsonRite;
            w.weaponTier = WeaponTier.Common;
            w.scalingAttribute = ScalingAttribute.Strength;
            w.baseDamage = 12; w.baseCooldown = 1.1f; w.attackRange = 2.4f;
            w.cleaveRadius = 1.8f;
            w.appliesBleed = true; w.bleedChance = 0.35f;
            w.bleedDamagePerTick = 4; w.bleedDuration = 3f; w.bleedTickInterval = 1f;
            w.lore = "It does not cut. It tears.";
        });
        created.Add(gorehowl);

        WeaponData duskfang = CloneWeapon(arrowTemplate, "Common", "Duskfang", w =>
        {
            w.weaponName = "Duskfang";
            w.description = "Twin throwing knives cut from the night itself. Fast, hungry, precise.";
            w.cultType = CultType.VeilOfEclipse;
            w.weaponTier = WeaponTier.Common;
            w.scalingAttribute = ScalingAttribute.Agility;
            w.baseDamage = 8; w.baseCooldown = 0.55f; w.attackRange = 7f;
            w.projectileSpeed = 12f;
            w.canPierce = true; w.pierceCount = 1;
            w.appliesBleed = true; w.bleedChance = 0.15f;
            w.bleedDamagePerTick = 3; w.bleedDuration = 2f; w.bleedTickInterval = 1f;
            w.lore = "Thrown once at dusk, they return by dawn.";
        });
        created.Add(duskfang);

        WeaponData graveChill = CloneWeapon(frostTemplate, "Common", "GraveChill", w =>
        {
            w.weaponName = "Grave Chill";
            w.description = "A whisper of the tomb that slows the living.";
            w.cultType = CultType.CircleOfSkadi;
            w.weaponTier = WeaponTier.Common;
            w.attackType = AttackType.Spell;
            w.damageType = DamageType.Magical;
            w.scalingAttribute = ScalingAttribute.Intelligence;
            w.baseDamage = 14; w.baseCooldown = 1.4f; w.attackRange = 7.5f;
            w.appliesSlow = true; w.slowChance = 0.35f;
            w.slowPercent = 0.4f; w.slowDuration = 2f;
            w.lore = "The dead are patient. Their cold is more patient still.";
        });
        created.Add(graveChill);

        // ============ UNCOMMON ============

        created.Add(CloneWeapon(arrowTemplate, "Uncommon", "WolfsbaneChakram", w =>
        {
            w.weaponName = "Wolfsbane Chakram";
            w.description = "A serrated ring that carves through whole packs.";
            w.cultType = CultType.AncientGrove;
            w.weaponTier = WeaponTier.Uncommon;
            w.scalingAttribute = ScalingAttribute.Agility;
            w.baseDamage = 16; w.baseCooldown = 1.2f; w.attackRange = 7.5f;
            w.projectileSpeed = 10f;
            w.canPierce = true; w.pierceCount = 3;
            w.lore = "Forged for the hunts in which the hunter was outnumbered.";
        }));

        created.Add(CloneWeapon(meleeTemplate, "Uncommon", "CinderLash", w =>
        {
            w.weaponName = "Cinder Lash";
            w.description = "A whip of smoldering chain that sets the horde alight.";
            w.cultType = CultType.FlameCourt;
            w.weaponTier = WeaponTier.Uncommon;
            w.damageType = DamageType.Magical;
            w.scalingAttribute = ScalingAttribute.Strength;
            w.baseDamage = 18; w.baseCooldown = 1.0f; w.attackRange = 2.8f;
            w.cleaveRadius = 2.2f;
            w.appliesBurn = true; w.burnChance = 0.4f;
            w.burnDamage = 3; w.burnDuration = 3f; w.burnTickInterval = 1f;
            w.lore = "Each crack of the lash is a promise kept to the Flame Court.";
        }));

        // ============ RARE ============

        created.Add(CloneWeapon(chainTemplate, "Rare", "StormcallerRod", w =>
        {
            w.weaponName = "Stormcaller Rod";
            w.description = "Lightning leaps hungrily between your enemies.";
            w.cultType = CultType.ThunderTribe;
            w.weaponTier = WeaponTier.Rare;
            w.attackType = AttackType.Spell;
            w.damageType = DamageType.Magical;
            w.scalingAttribute = ScalingAttribute.Intelligence;
            w.baseDamage = 26; w.baseCooldown = 1.7f; w.attackRange = 8f;
            w.canChain = true; w.chainCount = 4; w.chainRadius = 5f;
            w.chainDamageMultiplier = 0.75f;
            w.appliesShock = true; w.shockChance = 0.35f; w.shockDuration = 1.5f;
            w.lore = "The Thunder Tribe never buried their dead. The sky took them.";
        }));

        created.Add(CloneWeapon(arrowTemplate, "Rare", "WinterkingsEdge", w =>
        {
            w.weaponName = "Winterking's Edge";
            w.description = "An arrow of ancient ice. What it strikes, it stills.";
            w.cultType = CultType.CircleOfSkadi;
            w.weaponTier = WeaponTier.Rare;
            w.damageType = DamageType.Magical;
            w.scalingAttribute = ScalingAttribute.Agility;
            w.baseDamage = 30; w.baseCooldown = 1.3f; w.attackRange = 8.5f;
            w.projectileSpeed = 11f;
            w.appliesFreeze = true; w.freezeChance = 0.18f; w.freezeDuration = 1.2f;
            w.appliesSlow = true; w.slowChance = 0.5f;
            w.slowPercent = 0.5f; w.slowDuration = 2f;
            w.lore = "The Winterking still sits his throne, frozen mid-command.";
        }));

        // ============ EPIC (first ever - shop pool was empty) ============

        created.Add(CloneWeapon(fireTemplate, "Epic", "PyroclasmHeart", w =>
        {
            w.weaponName = "Pyroclasm Heart";
            w.description = "The still-beating core of a fire elemental. Every impact is an eruption.";
            w.cultType = CultType.FlameCourt;
            w.weaponTier = WeaponTier.Epic;
            w.attackType = AttackType.Spell;
            w.damageType = DamageType.Magical;
            w.scalingAttribute = ScalingAttribute.Intelligence;
            w.baseDamage = 44; w.baseCooldown = 2.0f; w.attackRange = 8f;
            w.projectileSpeed = 7f;
            w.explodesOnHit = true; w.explosionRadius = 3.2f; w.explosionDamageMultiplier = 1.0f;
            w.appliesBurn = true; w.burnChance = 0.6f;
            w.burnDamage = 5; w.burnDuration = 3f; w.burnTickInterval = 0.8f;
            w.lore = "They cut it from the elemental while it slept. It has not forgiven them.";
        }));

        created.Add(CloneWeapon(meleeTemplate, "Epic", "NightReaver", w =>
        {
            w.weaponName = "Night Reaver";
            w.description = "A blade of crystallized eclipse. It bleeds and shocks in the same stroke.";
            w.cultType = CultType.VeilOfEclipse;
            w.weaponTier = WeaponTier.Epic;
            w.scalingAttribute = ScalingAttribute.Agility;
            w.baseDamage = 38; w.baseCooldown = 0.8f; w.attackRange = 2.6f;
            w.cleaveRadius = 2.6f;
            w.appliesBleed = true; w.bleedChance = 0.5f;
            w.bleedDamagePerTick = 6; w.bleedDuration = 3f; w.bleedTickInterval = 0.8f;
            w.appliesShock = true; w.shockChance = 0.25f; w.shockDuration = 1.2f;
            w.lore = "Forged in the only hour that belongs to neither sun nor moon.";
        }));

        // ============ LEGENDARY ============

        created.Add(CloneWeapon(fireTemplate, "Legendary", "CrownOfTheFallenGod", w =>
        {
            w.weaponName = "Crown of the Fallen God";
            w.description = "Hurls a dying star. Detonates, chains, burns, and slows all it touches.";
            w.cultType = CultType.VeilOfEclipse;
            w.weaponTier = WeaponTier.Legendary;
            w.attackType = AttackType.Spell;
            w.damageType = DamageType.Magical;
            w.scalingAttribute = ScalingAttribute.Intelligence;
            w.attributeScaling = 1.4f;
            w.baseDamage = 70; w.baseCooldown = 2.6f; w.attackRange = 9f;
            w.projectileSpeed = 6.5f;
            w.explodesOnHit = true; w.explosionRadius = 3.8f; w.explosionDamageMultiplier = 1.2f;
            w.canChain = true; w.chainCount = 3; w.chainRadius = 5.5f;
            w.chainDamageMultiplier = 0.6f;
            w.appliesBurn = true; w.burnChance = 0.5f;
            w.burnDamage = 6; w.burnDuration = 4f; w.burnTickInterval = 0.8f;
            w.appliesSlow = true; w.slowChance = 0.4f;
            w.slowPercent = 0.35f; w.slowDuration = 2f;
            w.lore = "Its wearer was worshipped, then abandoned, then worse: forgotten. The crown remembers.";
        }));

        RegisterInDatabase(created);

        // ============ HEROES ============

        MoveHeroesToResources();
        UpgradeExistingHeroes();

        CreateHero("Vargr", h =>
        {
            h.heroName = "Vargr the Flayed";
            h.description = "A pit-fighter who wears his scars as armor. Every wound he deals feeds him.\n\nClass: Strength\nPassive: 8% Lifesteal\nStarts with: Gorehowl";
            h.attributeType = PlayerAttributes.HeroType.StrengthHero;
            h.startingWeapon = gorehowl;
            h.passiveType = HeroPassiveType.Lifesteal;
            h.passiveValue = 0.08f;
            h.coinCost = 4000;
            h.lore = "They flayed him in the pits of the Crimson Rite. He walked out carrying the knife.";
        });

        CreateHero("Nyx", h =>
        {
            h.heroName = "Nyx, Veiled Blade";
            h.description = "An eclipse-cult assassin who strikes where the light fails.\n\nClass: Agility\nPassive: +12% Critical Chance\nStarts with: Duskfang";
            h.attributeType = PlayerAttributes.HeroType.AgilityHero;
            h.startingWeapon = duskfang;
            h.passiveType = HeroPassiveType.BonusCritChance;
            h.passiveValue = 0.12f;
            h.coinCost = 4000;
            h.lore = "No one has seen her face. Several have seen her knives, briefly.";
        });

        CreateHero("Morvain", h =>
        {
            h.heroName = "Morvain the Unrotting";
            h.description = "A grave-scholar sustained by stolen years. His flesh mends as fast as it fails.\n\nClass: Intelligence\nPassive: +1.5 HP/s Regeneration\nStarts with: Grave Chill";
            h.attributeType = PlayerAttributes.HeroType.IntelligenceHero;
            h.startingWeapon = graveChill;
            h.passiveType = HeroPassiveType.BonusHPRegen;
            h.passiveValue = 1.5f;
            h.coinCost = 4000;
            h.lore = "Death misplaced his file. He intends to keep it that way.";
        });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("V25 Content Expansion complete: 10 weapons + 3 heroes built, existing heroes upgraded.");
    }

    // ---------- helpers ----------

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = path.Substring(0, path.LastIndexOf('/'));
        string leaf = path.Substring(path.LastIndexOf('/') + 1);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }

    static WeaponData LoadWeapon(string assetName)
    {
        string[] guids = AssetDatabase.FindAssets(assetName + " t:WeaponData");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            WeaponData w = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
            if (w != null) return w;
        }
        return null;
    }

    static WeaponData CloneWeapon(WeaponData template, string tierFolder, string assetName, System.Action<WeaponData> configure)
    {
        string path = WeaponRoot + "/" + tierFolder + "/" + assetName + ".asset";

        WeaponData existing = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
        if (existing != null)
        {
            Debug.Log("V25: " + assetName + " already exists, skipping.");
            return existing;
        }

        WeaponData clone = Object.Instantiate(template);

        // Clear status effects inherited from the template; configure() re-adds
        // only what the new weapon should have. Prefab references are kept.
        clone.appliesBleed = false; clone.bleedChance = 0f;
        clone.appliesBurn = false; clone.burnChance = 0f;
        clone.appliesShock = false; clone.shockChance = 0f;
        clone.appliesSlow = false; clone.slowChance = 0f;
        clone.appliesFreeze = false; clone.freezeChance = 0f;
        clone.appliesRoot = false; clone.rootChance = 0f;
        clone.canChain = false;
        clone.canPierce = false; clone.pierceCount = 0;
        clone.explodesOnHit = false;
        clone.attributeScaling = 1f;

        configure(clone);

        AssetDatabase.CreateAsset(clone, path);
        Debug.Log("V25: created weapon " + clone.weaponName + " (" + clone.weaponTier + ")");
        return clone;
    }

    static void RegisterInDatabase(List<WeaponData> weapons)
    {
        WeaponDatabase db = AssetDatabase.LoadAssetAtPath<WeaponDatabase>("Assets/Resources/WeaponDatabase.asset");
        if (db == null)
        {
            Debug.LogWarning("V25: WeaponDatabase.asset not found; weapons not registered.");
            return;
        }

        foreach (WeaponData w in weapons)
        {
            if (w != null && !db.allWeapons.Contains(w))
                db.allWeapons.Add(w);
        }

        db.RebuildTierLists();
        EditorUtility.SetDirty(db);
    }

    static void MoveHeroesToResources()
    {
        string[] guids = AssetDatabase.FindAssets("t:HeroData");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.StartsWith(HeroResourceFolder)) continue;

            string fileName = System.IO.Path.GetFileName(path);
            string target = HeroResourceFolder + "/" + fileName;
            string result = AssetDatabase.MoveAsset(path, target);

            if (string.IsNullOrEmpty(result))
                Debug.Log("V25: moved hero " + fileName + " into Resources/Heroes (GUID preserved).");
            else
                Debug.LogWarning("V25: could not move " + fileName + ": " + result);
        }
    }

    static void UpgradeExistingHeroes()
    {
        Upgrade("Knight", PlayerAttributes.HeroType.StrengthHero,
            HeroPassiveType.BonusArmor, 4f,
            "A bulwark of the old orders. Slow to fall, slower to forgive.\n\nClass: Strength\nPassive: +4 Armor");

        Upgrade("Ranger", PlayerAttributes.HeroType.AgilityHero,
            HeroPassiveType.BonusAttackSpeed, 0.15f,
            "A warden of the deep woods. Her bowstring never rests.\n\nClass: Agility\nPassive: +15% Attack Speed");

        Upgrade("Mage", PlayerAttributes.HeroType.IntelligenceHero,
            HeroPassiveType.BonusSpellAmplification, 0.2f,
            "A scholar of forbidden geometry. His spells hit harder than they should.\n\nClass: Intelligence\nPassive: +20% Spell Amplification");
    }

    static void Upgrade(string heroAssetName, PlayerAttributes.HeroType type, HeroPassiveType passive, float value, string description)
    {
        string[] guids = AssetDatabase.FindAssets(heroAssetName + " t:HeroData");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            HeroData hero = AssetDatabase.LoadAssetAtPath<HeroData>(path);
            if (hero == null) continue;

            hero.attributeType = type;

            // Only fill the passive if it was never configured (None).
            if (hero.passiveType == HeroPassiveType.None)
            {
                hero.passiveType = passive;
                hero.passiveValue = value;
            }

            if (string.IsNullOrEmpty(hero.description) || hero.description.Contains("test weapon"))
                hero.description = description;

            EditorUtility.SetDirty(hero);
            Debug.Log("V25: upgraded hero " + hero.heroName);
            return;
        }
    }

    static void CreateHero(string assetName, System.Action<HeroData> configure)
    {
        string path = HeroResourceFolder + "/" + assetName + ".asset";

        if (AssetDatabase.LoadAssetAtPath<HeroData>(path) != null)
        {
            Debug.Log("V25: hero " + assetName + " already exists, skipping.");
            return;
        }

        HeroData hero = ScriptableObject.CreateInstance<HeroData>();
        configure(hero);
        AssetDatabase.CreateAsset(hero, path);
        Debug.Log("V25: created hero " + hero.heroName);
    }
}
