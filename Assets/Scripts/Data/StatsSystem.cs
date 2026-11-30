using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Obscure
{
    // The six Primary Ability Scores defined in the Character Stats & Character Creation PRDs.
    public enum Ability
    {
        STR,
        DEX,
        VIT,
        INT,
        WIS,
        CHA
    }

    // All Derived Stats defined in the Character Stats PRD.
    public enum DerivedStatId
    {
        // Resource Stats
        MaxHP,
        MaxMP,
        MaxShield,
        // Offensive Stats
        PhysicalPower,
        RangedPower,
        MagicPower,
        HealingPower,
        SupportPower,
        CriticalChance,
        CriticalDamage,
        ArmorPenetration,
        MagicPenetration,
        // Defensive Stats
        PhysicalDefense,
        MagicDefense,
        Evasion,
        BlockPower,
        StatusResistance,
        StaggerResistance,
        // Turn Stats
        Initiative,
        ActionSpeed,
        // QTE Stats
        QteTimingBonus,
        QteStability,
        CounterPower,
        // Break Stats
        PhysicalBreakPower,
        MagicBreakPower,
        // Appended last so serialized int values of the stats above do not shift.
        MentalResistance
    }

    public enum ModifierKind
    {
        Flat,
        PercentAdd,
        Multiplier
    }

    public enum ModifierOrder
    {
        FlatBeforePercent,
        PercentBeforeFlat
    }

    public enum ModifierSource
    {
        Base,
        Class,
        Race,
        Background,
        Equipment,
        Passive,
        Talent,
        Upgrade,
        Relic,
        Buff,
        Debuff
    }

    // Major equipment categories defined in GDD Section 2 & 15.1
    public enum EquipmentType
    {
        Weapon = 0,
        OffHand = 1,
        Head = 2,
        Body = 3,
        Legs = 4,
        Feet = 5,
        Accessory = 6
    }

    // The 8 Equipment Slots defined in the Character Creation System specification.
    // Includes legacy aliases (Weapon, Armor, Accessory) for backward compatibility.
    public enum EquipmentSlot
    {
        MainHand = 0,
        SecondHand = 1,
        HeadArmor = 2,
        BodyArmor = 3,
        LegArmor = 4,
        FootArmor = 5,
        Accessory1 = 6,
        Accessory2 = 7,

        // Legacy aliases mapping to their primary slot counterparts
        Weapon = MainHand,
        Armor = BodyArmor,
        Accessory = Accessory1
    }

    public static class EquipmentSlots
    {
        public static readonly EquipmentSlot[] All =
        {
            EquipmentSlot.MainHand,
            EquipmentSlot.SecondHand,
            EquipmentSlot.HeadArmor,
            EquipmentSlot.BodyArmor,
            EquipmentSlot.LegArmor,
            EquipmentSlot.FootArmor,
            EquipmentSlot.Accessory1,
            EquipmentSlot.Accessory2
        };

        public static string DisplayName(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.MainHand => "Main Hand",
            EquipmentSlot.SecondHand => "Second Hand",
            EquipmentSlot.HeadArmor => "Head Armor",
            EquipmentSlot.BodyArmor => "Body Armor",
            EquipmentSlot.LegArmor => "Leg Armor",
            EquipmentSlot.FootArmor => "Foot Armor",
            EquipmentSlot.Accessory1 => "Accessory 1",
            EquipmentSlot.Accessory2 => "Accessory 2",
            _ => slot.ToString()
        };

        public static string ShortName(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.MainHand => "MAIN",
            EquipmentSlot.SecondHand => "OFF",
            EquipmentSlot.HeadArmor => "HEAD",
            EquipmentSlot.BodyArmor => "BODY",
            EquipmentSlot.LegArmor => "LEGS",
            EquipmentSlot.FootArmor => "FEET",
            EquipmentSlot.Accessory1 => "ACC1",
            EquipmentSlot.Accessory2 => "ACC2",
            _ => slot.ToString()
        };
    }

    // Weapon Types for strict Main Hand and Second Hand class compatibility (GDD Section 3.1 & Class Compatibility Matrix).
    public enum WeaponType
    {
        None = 0,
        // Main Hand Weapon Types
        Sword,
        Greatsword,
        Axe,
        Greataxe,
        Warhammer,
        Mace,
        Gauntlet,
        Fist,
        Rapier,
        Dagger,
        Bow,
        Crossbow,
        Wand,
        RitualBlade,
        Staff,
        Rod,
        Spear,
        Polearm,
        DualDaggers,
        Scythe,
        Scepter,
        Tome,

        // Second Hand Weapon / Off-Hand Types
        Shield,
        Buckler,
        FistWeapon,
        ParryingDagger,
        OffHandWeapon,
        SpecialFocus,
        Warhorn,
        MartialFocus,
        Quiver,
        HolySymbol,
        Orb,
        Grimoire,
        Totem,
        RelicSymbol,
        ArcaneTome,
        PactGrimoire,
        NatureTotem
    }

    public enum AttackRangeType
    {
        Melee = 0,
        Ranged = 1
    }

    public enum AttackCategory
    {
        Melee = 0,
        Ranged = 1,
        Magic = 2
    }

    // Equipment rarity tiers (6 tiers according to Inventory & Equipment GDD v1.0).
    public enum EquipmentRarity
    {
        Common = 0,
        Uncommon = 1,
        Rare = 2,
        Epic = 3,
        Legendary = 4,
        Mythic = 5
    }

    public static class EquipmentRarities
    {
        public static readonly EquipmentRarity[] All =
        {
            EquipmentRarity.Common,
            EquipmentRarity.Uncommon,
            EquipmentRarity.Rare,
            EquipmentRarity.Epic,
            EquipmentRarity.Legendary,
            EquipmentRarity.Mythic
        };

        // Fixed affix counts per GDD Section 4:
        // Common: 0, Uncommon: 1, Rare: 2, Epic: 3, Legendary: 3, Mythic: 4
        public static int GetAffixCount(EquipmentRarity rarity) => rarity switch
        {
            EquipmentRarity.Common => 0,
            EquipmentRarity.Uncommon => 1,
            EquipmentRarity.Rare => 2,
            EquipmentRarity.Epic => 3,
            EquipmentRarity.Legendary => 3,
            EquipmentRarity.Mythic => 4,
            _ => 0
        };

        public static bool HasSpecialEffect(EquipmentRarity rarity) =>
            rarity == EquipmentRarity.Legendary || rarity == EquipmentRarity.Mythic;

        // Visual presentation colors (Starlit Reliquary rarity ramp)
        public static UnityEngine.Color GetColor(EquipmentRarity rarity) => rarity switch
        {
            EquipmentRarity.Common => Palette.RarityCommon,
            EquipmentRarity.Uncommon => Palette.RarityUncommon,
            EquipmentRarity.Rare => Palette.RarityRare,
            EquipmentRarity.Epic => Palette.RarityEpic,
            EquipmentRarity.Legendary => Palette.RarityLegendary,
            EquipmentRarity.Mythic => Palette.RarityMythic,
            _ => Palette.Bone
        };

        public static float GetSellMultiplier(EquipmentRarity rarity) => rarity switch
        {
            EquipmentRarity.Common => 1.0f,
            EquipmentRarity.Uncommon => 1.5f,
            EquipmentRarity.Rare => 2.2f,
            EquipmentRarity.Epic => 3.2f,
            EquipmentRarity.Legendary => 5.0f,
            EquipmentRarity.Mythic => 8.0f,
            _ => 1.0f
        };
    }

    // Holds the six Primary Ability Scores (or modifiers/bonuses for each of the six).
    [Serializable]
    public struct AbilityScores : IEquatable<AbilityScores>
    {
        public int str, dex, vit, intel, wis, cha;

        public static readonly Ability[] AllAbilities =
        {
            Ability.STR, Ability.DEX, Ability.VIT, Ability.INT, Ability.WIS, Ability.CHA
        };

        public AbilityScores(int str, int dex, int vit, int intel, int wis, int cha)
        {
            this.str = str;
            this.dex = dex;
            this.vit = vit;
            this.intel = intel;
            this.wis = wis;
            this.cha = cha;
        }

        public static AbilityScores Uniform(int value) =>
            new AbilityScores(value, value, value, value, value, value);

        public static AbilityScores Zero => new AbilityScores(0, 0, 0, 0, 0, 0);
        public static AbilityScores DefaultBase => Uniform(PointBuyConfig.DefaultBaseScore);

        public int this[Ability ability]
        {
            get => ability switch
            {
                Ability.STR => str,
                Ability.DEX => dex,
                Ability.VIT => vit,
                Ability.INT => intel,
                Ability.WIS => wis,
                Ability.CHA => cha,
                _ => 0
            };
            set
            {
                switch (ability)
                {
                    case Ability.STR: str = value; break;
                    case Ability.DEX: dex = value; break;
                    case Ability.VIT: vit = value; break;
                    case Ability.INT: intel = value; break;
                    case Ability.WIS: wis = value; break;
                    case Ability.CHA: cha = value; break;
                }
            }
        }

        public AbilityScores With(Ability ability, int value)
        {
            var copy = this;
            copy[ability] = value;
            return copy;
        }

        public AbilityScores Add(Ability ability, int delta)
        {
            var copy = this;
            copy[ability] += delta;
            return copy;
        }

        public AbilityScores Plus(AbilityScores b) =>
            new AbilityScores(str + b.str, dex + b.dex, vit + b.vit, intel + b.intel, wis + b.wis, cha + b.cha);

        public AbilityScores Clamp(int min, int max) =>
            new AbilityScores(
                Math.Clamp(str, min, max),
                Math.Clamp(dex, min, max),
                Math.Clamp(vit, min, max),
                Math.Clamp(intel, min, max),
                Math.Clamp(wis, min, max),
                Math.Clamp(cha, min, max));

        // Reusable DnD-inspired Ability Modifier formula: floor((AbilityScore - 10) / 2).
        // Uses mathematical floor so negative odd values floor toward negative infinity (e.g., 9 -> -1, 7 -> -2).
        public static int GetModifier(int abilityScore) =>
            (int)Math.Floor((abilityScore - 10) / 2.0);

        public int Modifier(Ability ability) => GetModifier(this[ability]);

        public AbilityScores Modifiers =>
            new AbilityScores(
                GetModifier(str),
                GetModifier(dex),
                GetModifier(vit),
                GetModifier(intel),
                GetModifier(wis),
                GetModifier(cha));

        public static string FormatMod(int mod) => mod >= 0 ? $"+{mod}" : mod.ToString();

        public bool IsZero => str == 0 && dex == 0 && vit == 0 && intel == 0 && wis == 0 && cha == 0;

        public string Summary()
        {
            var parts = new List<string>();
            foreach (var a in AllAbilities)
            {
                int v = this[a];
                if (v != 0) parts.Add($"{a} {(v > 0 ? "+" + v : v.ToString())}");
            }
            return parts.Count == 0 ? "NONE" : string.Join(", ", parts);
        }

        public bool Equals(AbilityScores other) =>
            str == other.str && dex == other.dex && vit == other.vit &&
            intel == other.intel && wis == other.wis && cha == other.cha;

        public override bool Equals(object obj) => obj is AbilityScores other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(str, dex, vit, intel, wis, cha);
    }

    // Data-driven configuration for FELNA Attribute-Driven Derived Stats System (FELNA-SYS-ATTR-002 v2.0 FINAL).
    [Serializable]
    public class AttributeSystemConfig
    {
        public int normalProgressionCap = 20;
        public int absoluteHardCap = 30;
        public int absoluteMinScore = 1;

        // Core Resource & Direct Derived Stat Coefficients
        public float vitMaxHpPerMod = 0.04f;             // +4.0% Base HP per VIT modifier
        public float intMaxMpPerMod = 0.04f;             // +4.0% Base MP per INT modifier
        public float wisHealingPowerPerMod = 0.04f;      // +4.0% Base Healing per WIS modifier
        public float dexRangedAccuracyPerMod = 0.02f;    // +2.0% Ranged Accuracy per DEX modifier (Ranged only)
        public float dexEvasionPerMod = 0.02f;           // +2.0% Evasion per DEX modifier
        public float dexQteWindowPerMod = 0.03f;         // +3.0% Timing QTE Window per DEX modifier

        // 1. Defensive Statistics (Primary w1 > Secondary w2)
        // Shield Power: Primary WIS (+3.5%/mod), Secondary CHA (+1.5%/mod)
        public float wisShieldPowerPerMod = 0.035f;
        public float chaShieldPowerPerMod = 0.015f;
        public float shieldPowerMin = -0.25f;
        public float shieldPowerMax = 0.50f;

        // Damage Reduction: Primary VIT (+1.0%/mod), Secondary STR (+0.5%/mod), shared cap 25%
        public float vitDamageReductionPerMod = 0.01f;
        public float strDamageReductionPerMod = 0.005f;
        public float maxDamageReduction = 0.25f;

        // Status Resistance (non-Mental): Primary VIT (+2.0%/mod), Secondary WIS (+1.0%/mod), range [-85%, +85%]
        public float vitStatusResPerMod = 2.0f;
        public float wisStatusResPerMod = 1.0f;
        public float maxStatusResistance = 0.85f;

        // Mental Resistance (Mental Effects only): Primary WIS (+2.0%/mod), Secondary INT (+1.0%/mod), range [-85%, +85%]
        // Posture B: mirrors the Status Resistance coefficients; tune if WIS builds shrug off every Mental Effect.
        public float wisMentalResPerMod = 2.0f;
        public float intMentalResPerMod = 1.0f;

        // Stagger Resistance: Primary VIT (+2.0%/mod), Secondary STR (+1.0%/mod), cap 75%
        public float vitStaggerResPerMod = 2.0f;
        public float strStaggerResPerMod = 1.0f;
        public int maxStaggerResistance = 75;

        // Physical Defense: Primary STR (+1.5/mod), Secondary VIT (+0.75/mod)
        public float strPhysDefPerMod = 1.5f;
        public float vitPhysDefPerMod = 0.75f;

        // Magic Defense: Primary INT (+1.5/mod), Secondary WIS (+0.75/mod)
        public float intMagDefPerMod = 1.5f;
        public float wisMagDefPerMod = 0.75f;

        // Block Power: Primary STR (+2.0/mod), Secondary VIT (+1.0/mod), cap 90%
        public float strBlockPowerPerMod = 2.0f;
        public float vitBlockPowerPerMod = 1.0f;
        public int maxBlockPower = 90;

        // 2. Offensive Statistics (Physical Crit only; Elemental has no Crit Chance per GDD Bab 11 §3)
        // Physical Critical Chance: Primary DEX (+1.5%/mod), Secondary STR (+0.5%/mod), cap 95%
        public float dexCritChancePerMod = 1.5f;
        public float strCritChancePerMod = 0.5f;
        public int maxCritChance = 95;

        // Armor Penetration: Primary STR (+1.2/mod), Secondary DEX (+0.6/mod)
        public float strArmorPenPerMod = 1.2f;
        public float dexArmorPenPerMod = 0.6f;

        // Magic Penetration: Primary INT (+1.2/mod), Secondary WIS (+0.6/mod)
        public float intMagicPenPerMod = 1.2f;
        public float wisMagicPenPerMod = 0.6f;

        // Counter Power: Primary DEX (+2.5/mod), Secondary STR (+1.5/mod), cap 100%
        public float dexCounterPowerPerMod = 2.5f;
        public float strCounterPowerPerMod = 1.5f;
        public int maxCounterPower = 100;

        // Universal Break Power: Primary STR (+1.5/mod), Secondary DEX (+0.75/mod)
        public float strBreakPowerPerMod = 1.5f;
        public float dexBreakPowerPerMod = 0.75f;

        // 3. Combat Execution Statistics
        // Initiative (SPD): Primary DEX (+1.0/mod), Secondary INT (+0.5/mod)
        public float dexInitiativePerMod = 1.0f;
        public float intInitiativePerMod = 0.5f;

        // Action Speed: Primary DEX (+1.5/mod), Secondary INT (+0.75/mod)
        public float dexActionSpeedPerMod = 1.5f;
        public float intActionSpeedPerMod = 0.75f;

        // QTE Stability: Primary DEX (+2.0%/mod), Secondary WIS (+1.0%/mod), cap 50%
        public float dexQteStabilityPerMod = 2.0f;
        public float wisQteStabilityPerMod = 1.0f;
        public int maxQteStability = 50;

        // 4. Support Statistics
        // Buff Effectiveness: Primary CHA (+4.0%/mod), Secondary WIS (+1.5%/mod), clamp [-20%, +40%]
        public float chaBuffEffectivenessPerMod = 0.04f;
        public float wisBuffEffectivenessPerMod = 0.015f;
        public float chaBuffEffMin = -0.20f;
        public float chaBuffEffMax = 0.40f;

        // Debuff Effectiveness: Primary CHA (+3.5%/mod), Secondary INT (+1.5%/mod), clamp [-20%, +40%]
        public float chaDebuffEffectivenessPerMod = 0.035f;
        public float intDebuffEffectivenessPerMod = 0.015f;
        public float debuffEffMin = -0.20f;
        public float debuffEffMax = 0.40f;

        // Support Skill Power: Primary CHA (+3.0%/mod), Secondary WIS (+1.5%/mod), clamp [-20%, +50%]
        public float chaSupportPowerPerMod = 3.0f;
        public float wisSupportPowerPerMod = 1.5f;
        public int supportPowerMin = -20;
        public int supportPowerMax = 50;

        public float qteWindowMinFromAttr = -0.15f;
        public float qteWindowSharedMax = 0.25f;
        public float maxEvasion = 0.75f;

        public static readonly AttributeSystemConfig Default = new AttributeSystemConfig();
    }

    // Separate Primary Stat sources so recalculation is always clean and non-destructive.
    // Standard permanent progression, equipment, and regular temp buffs are capped at maxNormalScore (20).
    // Temporary buffs or special equipment may exceed 20 (up to maxFinalScore = 30) only when explicitly placed in cap-breaking pools.
    [Serializable]
    public class AbilityScoreSheet
    {
        public AbilityScores baseScores = AbilityScores.DefaultBase;
        public AbilityScores racialModifiers = AbilityScores.Zero;
        public AbilityScores permanentBonuses = AbilityScores.Zero;
        public AbilityScores equipmentBonuses = AbilityScores.Zero;
        public AbilityScores temporaryModifiers = AbilityScores.Zero;
        public AbilityScores capBreakingEquipmentBonuses = AbilityScores.Zero;
        public AbilityScores capBreakingTemporaryModifiers = AbilityScores.Zero;
        public int minFinalScore = 1;
        public int maxNormalScore = 20;
        public int maxFinalScore = 30;

        public AbilityScores UnmodifiedWithRace => baseScores.Plus(racialModifiers);

        public AbilityScores PermanentTotal =>
            baseScores
                .Plus(racialModifiers)
                .Plus(permanentBonuses)
                .Clamp(minFinalScore, maxNormalScore);

        public AbilityScores FinalScores
        {
            get
            {
                var normalCapped = baseScores
                    .Plus(racialModifiers)
                    .Plus(permanentBonuses)
                    .Plus(equipmentBonuses)
                    .Clamp(minFinalScore, maxNormalScore);

                var withStandardTemp = normalCapped
                    .Plus(temporaryModifiers)
                    .Clamp(minFinalScore, maxNormalScore);

                return withStandardTemp
                    .Plus(capBreakingEquipmentBonuses)
                    .Plus(capBreakingTemporaryModifiers)
                    .Clamp(minFinalScore, maxFinalScore);
            }
        }

        public AbilityScores AbilityModifiers => FinalScores.Modifiers;

        public int Score(Ability a) => FinalScores[a];
        public int Mod(Ability a) => AbilityScores.GetModifier(Score(a));
    }

    // Data-driven Point Buy configuration and cost table.
    [Serializable]
    public class PointBuyConfig
    {
        public const int DefaultBudget = 27;
        public const int DefaultBaseScore = 8;
        public const int DefaultMinScore = 8;
        public const int DefaultMaxScoreBeforeRacial = 15;
        public const int DefaultMaxProgressionScore = 20;

        public int budget = DefaultBudget;
        public int baseScore = DefaultBaseScore;
        public int minScore = DefaultMinScore;
        public int maxScoreBeforeRacial = DefaultMaxScoreBeforeRacial;

        // Score -> cumulative Point Buy cost (8->0, 9->1, 10->2, 11->3, 12->4, 13->5, 14->7, 15->9).
        public static readonly IReadOnlyDictionary<int, int> DefaultCostTable = new Dictionary<int, int>
        {
            [8] = 0,
            [9] = 1,
            [10] = 2,
            [11] = 3,
            [12] = 4,
            [13] = 5,
            [14] = 7,
            [15] = 9
        };

        public static readonly PointBuyConfig Standard = new PointBuyConfig();

        public bool IsValidScore(int score) => score >= minScore && score <= maxScoreBeforeRacial && DefaultCostTable.ContainsKey(score);

        public int GetCost(int score)
        {
            if (!IsValidScore(score))
                throw new ArgumentOutOfRangeException(nameof(score), $"Ability score {score} is outside valid Point Buy range ({minScore}-{maxScoreBeforeRacial}).");
            return DefaultCostTable[score];
        }

        public int GetTotalCost(AbilityScores baseScores)
        {
            int total = 0;
            foreach (var a in AbilityScores.AllAbilities)
                total += GetCost(baseScores[a]);
            return total;
        }

        public int TotalCost(AbilityScores baseScores) => GetTotalCost(baseScores);
        public int RemainingPoints(AbilityScores baseScores) => budget - GetTotalCost(baseScores);

        // Null when the allocation is valid; otherwise an explanation of why it is rejected.
        public string Validate(AbilityScores baseScores)
        {
            int total = 0;
            foreach (var a in AbilityScores.AllAbilities)
            {
                int s = baseScores[a];
                if (s < minScore) return $"{a} score ({s}) cannot be below {minScore}.";
                if (s > maxScoreBeforeRacial) return $"{a} score ({s}) cannot exceed {maxScoreBeforeRacial} before racial modifiers.";
                if (!DefaultCostTable.TryGetValue(s, out int cost)) return $"No Point Buy cost defined for score {s}.";
                total += cost;
            }
            if (total > budget) return $"Point Buy cost ({total}) exceeds budget ({budget}).";
            return null;
        }
    }

    // Manages Point Buy allocation and enforces all validation rules in the underlying system.
    [Serializable]
    public class PointBuyAllocation
    {
        public readonly PointBuyConfig Config;
        public AbilityScores Scores { get; private set; }

        public event Action Changed;

        public PointBuyAllocation(PointBuyConfig config = null)
        {
            Config = config ?? PointBuyConfig.Standard;
            Scores = AbilityScores.Uniform(Config.baseScore);
        }

        public int TotalSpent => Config.GetTotalCost(Scores);
        public int RemainingPoints => Config.budget - TotalSpent;
        public string ValidationError => Config.Validate(Scores);
        public bool IsValid => ValidationError == null && RemainingPoints >= 0;

        public bool IsValidForConfirmation(out string error)
        {
            error = ValidationError;
            return error == null && RemainingPoints >= 0;
        }

        public int GetScore(Ability a) => Scores[a];
        public int GetCost(Ability a) => Config.GetCost(Scores[a]);

        // Additional points required to raise this ability by 1, or -1 if already at max (15).
        public int GetIncreaseCost(Ability a)
        {
            int cur = Scores[a];
            if (cur >= Config.maxScoreBeforeRacial) return -1;
            return Config.GetCost(cur + 1) - Config.GetCost(cur);
        }

        // Points refunded when lowering this ability by 1, or 0 if already at min (8).
        public int GetDecreaseRefund(Ability a)
        {
            int cur = Scores[a];
            if (cur <= Config.minScore) return 0;
            return Config.GetCost(cur) - Config.GetCost(cur - 1);
        }

        public bool CanIncrease(Ability a)
        {
            int cost = GetIncreaseCost(a);
            return cost >= 0 && cost <= RemainingPoints;
        }

        public bool CanDecrease(Ability a) => Scores[a] > Config.minScore;

        public bool TryIncrease(Ability a)
        {
            if (!CanIncrease(a)) return false;
            Scores = Scores.Add(a, 1);
            Changed?.Invoke();
            return true;
        }

        public bool TryDecrease(Ability a)
        {
            if (!CanDecrease(a)) return false;
            Scores = Scores.Add(a, -1);
            Changed?.Invoke();
            return true;
        }

        public bool TrySetScore(Ability a, int score)
        {
            if (!Config.IsValidScore(score)) return false;
            var candidate = Scores.With(a, score);
            if (Config.Validate(candidate) != null) return false;
            Scores = candidate;
            Changed?.Invoke();
            return true;
        }

        public bool TrySetAll(AbilityScores candidate)
        {
            if (Config.Validate(candidate) != null) return false;
            Scores = candidate;
            Changed?.Invoke();
            return true;
        }

        public void SetAllOrThrow(AbilityScores candidate)
        {
            var err = Config.Validate(candidate);
            if (err != null) throw new InvalidOperationException(err);
            Scores = candidate;
            Changed?.Invoke();
        }

        public void Reset()
        {
            Scores = AbilityScores.Uniform(Config.baseScore);
            Changed?.Invoke();
        }

        public AbilityScores PreviewFinalScores(AbilityScores racialModifiers) =>
            Scores.Plus(racialModifiers);

        public AbilityScores PreviewModifiers(AbilityScores racialModifiers) =>
            PreviewFinalScores(racialModifiers).Modifiers;
    }

    // Complete set of Derived Stats calculated from Primary Ability Scores, Class, Race, Background, Equipment, and Effects.
    [Serializable]
    public struct DerivedStats
    {
        // Resource Stats
        public int maxHp;
        public int maxMp;
        public int maxShield;

        // Offensive Stats
        public int physicalPower;
        public int rangedPower;
        public int magicPower;
        public int healingPower;
        public int supportPower;            // Support Skill Power (BaseSupport + floor(3.0*CHA + 1.5*WIS))
        public int supportSkillPower;       // Explicit alias for Support Skill Power
        public int rangedAccuracyBonus;     // DEX Ranged Accuracy bonus in percentage points (e.g. 6 = +6%)
        public float healingWisMultiplier;  // 1 + 0.04 * WISMod for single-floor final healing resolution
        public int unscaledHealingBase;     // Base healing + flat bonuses before WIS % scaling
        public float shieldPowerBonus;      // clamp(0.035*WISMod + 0.015*CHAMod, -0.25, +0.50)
        public float damageReductionBonus;  // clamp(0.01*VITMod + 0.005*STRMod, 0.0, 0.25)
        public float buffEffectivenessBonus;   // clamp(0.04*CHAMod + 0.015*WISMod, -0.20, +0.40)
        public float debuffEffectivenessBonus; // clamp(0.035*CHAMod + 0.015*INTMod, -0.20, +0.40)
        public int criticalChance;   // Physical Critical Chance percentage (e.g. 5 = 5%; Elemental has no Crit)
        public int criticalDamage;   // percentage (e.g. 150 = 150%)
        public int armorPenetration;
        public int magicPenetration;

        // Defensive Stats
        public int physicalDefense;
        public int magicDefense;
        public int evasion;          // percentage (e.g. 5 = 5%)
        public int blockPower;       // percentage (e.g. 50 = 50%)
        public int statusResistance; // percentage, non-Mental statuses
        public int mentalResistance; // percentage, Mental Effects only
        public int staggerResistance;

        // Turn Stats
        public int initiative;
        public int actionSpeed;

        // QTE Stats
        public int qteTimingBonus;   // percentage (e.g. 6 = +6% timing window)
        public int qteStability;     // percentage (e.g. 7 = 7% Freeze/distortion mitigation & partial buffer)
        public int counterPower;

        // Break Stats (Universal Break Power)
        public int physicalBreakPower;
        public int magicBreakPower;

        public float CritChanceFraction => Mathf.Clamp01(criticalChance / 100f);
        public float CritMultiplier => Math.Max(1f, criticalDamage / 100f);
        public float EvasionFraction => Mathf.Clamp(evasion / 100f, 0f, 0.75f);
        public float BlockFraction => Mathf.Clamp(blockPower / 100f, 0f, 0.90f);
        public float StatusResistFraction => Mathf.Clamp(statusResistance / 100f, -0.85f, 0.85f);
        public float MentalResistFraction => Mathf.Clamp(mentalResistance / 100f, -0.85f, 0.85f);
        public float QteTimingBonusFraction => Mathf.Clamp(qteTimingBonus / 100f, -0.15f, 0.25f);
        public float QteStabilityFraction => Mathf.Clamp(qteStability / 100f, 0f, 0.50f);

        public int Get(DerivedStatId id) => id switch
        {
            DerivedStatId.MaxHP => maxHp,
            DerivedStatId.MaxMP => maxMp,
            DerivedStatId.MaxShield => maxShield,
            DerivedStatId.PhysicalPower => physicalPower,
            DerivedStatId.RangedPower => rangedPower,
            DerivedStatId.MagicPower => magicPower,
            DerivedStatId.HealingPower => healingPower,
            DerivedStatId.SupportPower => supportPower,
            DerivedStatId.CriticalChance => criticalChance,
            DerivedStatId.CriticalDamage => criticalDamage,
            DerivedStatId.ArmorPenetration => armorPenetration,
            DerivedStatId.MagicPenetration => magicPenetration,
            DerivedStatId.PhysicalDefense => physicalDefense,
            DerivedStatId.MagicDefense => magicDefense,
            DerivedStatId.Evasion => evasion,
            DerivedStatId.BlockPower => blockPower,
            DerivedStatId.StatusResistance => statusResistance,
            DerivedStatId.StaggerResistance => staggerResistance,
            DerivedStatId.Initiative => initiative,
            DerivedStatId.ActionSpeed => actionSpeed,
            DerivedStatId.QteTimingBonus => qteTimingBonus,
            DerivedStatId.QteStability => qteStability,
            DerivedStatId.CounterPower => counterPower,
            DerivedStatId.PhysicalBreakPower => physicalBreakPower,
            DerivedStatId.MagicBreakPower => magicBreakPower,
            DerivedStatId.MentalResistance => mentalResistance,
            _ => 0
        };

        public void Set(DerivedStatId id, int v)
        {
            switch (id)
            {
                case DerivedStatId.MaxHP: maxHp = v; break;
                case DerivedStatId.MaxMP: maxMp = v; break;
                case DerivedStatId.MaxShield: maxShield = v; break;
                case DerivedStatId.PhysicalPower: physicalPower = v; break;
                case DerivedStatId.RangedPower: rangedPower = v; break;
                case DerivedStatId.MagicPower: magicPower = v; break;
                case DerivedStatId.HealingPower: healingPower = v; break;
                case DerivedStatId.SupportPower: supportPower = v; break;
                case DerivedStatId.CriticalChance: criticalChance = v; break;
                case DerivedStatId.CriticalDamage: criticalDamage = v; break;
                case DerivedStatId.ArmorPenetration: armorPenetration = v; break;
                case DerivedStatId.MagicPenetration: magicPenetration = v; break;
                case DerivedStatId.PhysicalDefense: physicalDefense = v; break;
                case DerivedStatId.MagicDefense: magicDefense = v; break;
                case DerivedStatId.Evasion: evasion = v; break;
                case DerivedStatId.BlockPower: blockPower = v; break;
                case DerivedStatId.StatusResistance: statusResistance = v; break;
                case DerivedStatId.StaggerResistance: staggerResistance = v; break;
                case DerivedStatId.Initiative: initiative = v; break;
                case DerivedStatId.ActionSpeed: actionSpeed = v; break;
                case DerivedStatId.QteTimingBonus: qteTimingBonus = v; break;
                case DerivedStatId.QteStability: qteStability = v; break;
                case DerivedStatId.CounterPower: counterPower = v; break;
                case DerivedStatId.PhysicalBreakPower: physicalBreakPower = v; break;
                case DerivedStatId.MagicBreakPower: magicBreakPower = v; break;
                case DerivedStatId.MentalResistance: mentalResistance = v; break;
            }
        }

        public static bool IsPercentage(DerivedStatId id) =>
            id == DerivedStatId.SupportPower ||
            id == DerivedStatId.CriticalChance ||
            id == DerivedStatId.CriticalDamage ||
            id == DerivedStatId.Evasion ||
            id == DerivedStatId.BlockPower ||
            id == DerivedStatId.StatusResistance ||
            id == DerivedStatId.MentalResistance ||
            id == DerivedStatId.QteTimingBonus ||
            id == DerivedStatId.QteStability;

        public string FormatValue(DerivedStatId id)
        {
            int val = Get(id);
            if (id == DerivedStatId.QteTimingBonus || id == DerivedStatId.SupportPower)
                return (val >= 0 ? "+" : "") + val + "%";
            return IsPercentage(id) ? val + "%" : val.ToString();
        }

        // Synchronizes with the legacy 6-stat struct used across existing combat/run code.
        public Stats ToLegacyStats() =>
            new Stats(maxHp, maxMp, physicalPower, physicalDefense, initiative, magicPower);
    }

    // A single modifier affecting either a Primary Ability Score or a Derived Stat.
    [Serializable]
    public class StatModifier
    {
        public ModifierSource source = ModifierSource.Base;
        public string sourceName = "";
        public bool isAbilityModifier;
        public Ability ability;
        public DerivedStatId derivedStat;
        public ModifierKind kind = ModifierKind.Flat;
        public float value;

        public static StatModifier ForAbility(Ability a, int flatBonus, ModifierSource src = ModifierSource.Equipment, string name = "") =>
            new StatModifier { isAbilityModifier = true, ability = a, kind = ModifierKind.Flat, value = flatBonus, source = src, sourceName = name };

        public static StatModifier ForDerived(DerivedStatId stat, float val, ModifierKind kind = ModifierKind.Flat, ModifierSource src = ModifierSource.Equipment, string name = "") =>
            new StatModifier { isAbilityModifier = false, derivedStat = stat, kind = kind, value = val, source = src, sourceName = name };
    }

    // Data-driven schema for an Ability Score definition (Section 13.1 of PRD).
    [Serializable]
    public class AbilityScoreDef
    {
        public string abilityId;
        public Ability ability;
        public string displayName;
        public string description;
        public int baseScore = 8;
        public int minimumScore = 8;
        public int maximumScore = 20;
        public bool pointBuyEnabled = true;
    }

    // Data-driven schema for a Derived Stat definition (Section 13.2 of PRD).
    [Serializable]
    public class DerivedStatDef
    {
        public string statId;
        public DerivedStatId id;
        public string displayName;
        public string shortName;
        public string description;
        public string[] primarySources;
        public string calculationType = "formula";
        public string formulaId;
    }

    // Data-driven schema for configurable combat and derived stat formulas (Section 13.3 of PRD).
    [Serializable]
    public class FormulaDef
    {
        public string formulaId;
        public string[] inputs;
        public string calculation;
        public Ability[] scalingAbilities = Array.Empty<Ability>();
        public float[] scalingWeights = Array.Empty<float>();
        public float baseConstant;
        public int minValue;
        public int maxValue = 9999;
        public ModifierOrder modifierOrder = ModifierOrder.FlatBeforePercent;
    }

    // Configurable Attribute Progression (AP) rules — +2 AP at every Skill Tier Unlock milestone.
    // Full 9-milestone schedule up to Level 30 (18 AP total); under active Level Cap 15, Levels 4, 7, 10, 13 grant 8 AP.
    [Serializable]
    public class AbilityScoreImprovementConfig
    {
        public int[] availableAtLevels = { 4, 7, 10, 13, 16, 19, 22, 25, 28 };
        public int pointsGranted = 2;
        public int maxAbilityScore = 20;

        public bool GrantsAtLevel(int level) =>
            availableAtLevels != null && Array.IndexOf(availableAtLevels, level) >= 0;
    }

    // Staged Attribute Point (AP) allocation draft for Training Ground live preview and atomic confirmation.
    public sealed class AttributeAllocationDraft
    {
        public readonly Unit Unit;
        public readonly AbilityScoreImprovementConfig Config;
        public AbilityScores Pending { get; private set; } = AbilityScores.Zero;

        public AttributeAllocationDraft(Unit unit, AbilityScoreImprovementConfig config = null)
        {
            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
            Config = config ?? Database.AsiConfig;
        }

        public int TotalPending =>
            Pending.str + Pending.dex + Pending.vit + Pending.intel + Pending.wis + Pending.cha;

        public int RemainingPoints => Math.Max(0, Unit.unspentAsiPoints - TotalPending);
        public bool HasPendingChanges => TotalPending > 0;

        public int GetPending(Ability a) => Pending[a];
        public int GetCurrentUnbuffedScore(Ability a) => Unit.UnbuffedScore(a);
        public int GetPreviewUnbuffedScore(Ability a) => Unit.UnbuffedScore(a) + Pending[a];
        public bool IsAtCap(Ability a) => GetPreviewUnbuffedScore(a) >= Config.maxAbilityScore;

        public AbilityScoreSheet BuildPreviewSheet() => Unit.BuildPreviewAbilitySheet(Pending);
        public AbilityScores PreviewFinalScores() => BuildPreviewSheet().FinalScores;
        public AbilityScores PreviewModifiers() => BuildPreviewSheet().AbilityModifiers;
        public DerivedStats PreviewDerived() => Unit.PreviewDerivedStats(Pending);

        public bool CanIncrease(Ability a) =>
            RemainingPoints > 0 && GetPreviewUnbuffedScore(a) < Config.maxAbilityScore;

        public bool CanDecrease(Ability a) => Pending[a] > 0;

        public bool TryIncrease(Ability a)
        {
            if (!CanIncrease(a)) return false;
            Pending = Pending.Add(a, 1);
            return true;
        }

        public bool TryDecrease(Ability a)
        {
            if (!CanDecrease(a)) return false;
            Pending = Pending.Add(a, -1);
            return true;
        }

        public void Reset() => Pending = AbilityScores.Zero;

        public bool TryCommit(out int pointsSpent, out string error)
        {
            pointsSpent = 0;
            error = null;
            int total = TotalPending;
            if (total <= 0)
            {
                error = "No attribute points staged.";
                return false;
            }
            if (total > Unit.unspentAsiPoints)
            {
                error = "Staged points exceed available Attribute Points.";
                return false;
            }
            foreach (var a in AbilityScores.AllAbilities)
            {
                int add = Pending[a];
                if (add < 0)
                {
                    error = $"Invalid negative allocation for {a}.";
                    return false;
                }
                if (add > 0 && Unit.UnbuffedScore(a) + add > Config.maxAbilityScore)
                {
                    error = $"{a} cannot exceed cap {Config.maxAbilityScore}.";
                    return false;
                }
            }

            foreach (var a in AbilityScores.AllAbilities)
            {
                int add = Pending[a];
                for (int i = 0; i < add; i++)
                {
                    if (!Unit.TrySpendAsiPoint(a, Config))
                    {
                        error = $"Failed to spend Attribute Point on {a}.";
                        return false;
                    }
                    pointsSpent++;
                }
            }

            Pending = AbilityScores.Zero;
            return true;
        }
    }

    // Reusable restriction definition for Equipment (Armor, Accessories, and restricted items).
    [Serializable]
    public class EquipmentRestriction
    {
        public string[] allowedClasses = Array.Empty<string>();       // empty = cross-class
        public string[] allowedRaces = Array.Empty<string>();         // empty = all races
        public string[] allowedCharacterIds = Array.Empty<string>();   // empty = any character (GDD Section 3.1)
        public int minLevel = 1;
        public AbilityScores minAbilityScores = AbilityScores.Zero;
    }

    public enum EquipmentTrait
    {
        Standard = 0,
        Cursed = 1
    }

    [Serializable]
    public struct ElementalResistanceBonus
    {
        public ElementType element;
        public float amount; // fractional resistance, e.g. +0.08f = +8%, -0.08f = -8%

        public ElementalResistanceBonus(ElementType element, float amount)
        {
            this.element = element;
            this.amount = amount;
        }

        public static ElementalResistanceBonus[] All(float amount)
        {
            var arr = new ElementalResistanceBonus[ElementTypes.All.Length];
            for (int i = 0; i < ElementTypes.All.Length; i++)
                arr[i] = new ElementalResistanceBonus(ElementTypes.All[i], amount);
            return arr;
        }
    }

    // Data-driven Equipment definition supporting 8 slots, Strict Weapon Compatibility, Weapon Properties, and Restrictions.
    [Serializable]
    public class EquipmentDef
    {
        public string id, name, description;
        public string category = "Equipment";
        public string specificType;
        public EquipmentTrait trait = EquipmentTrait.Standard;
        public string boon;
        public string curse;
        public bool IsCursed => trait == EquipmentTrait.Cursed;
        public EquipmentType equipmentType = EquipmentType.Weapon;
        public EquipmentSlot slot = EquipmentSlot.MainHand;
        public WeaponType weaponType = WeaponType.None;
        public AttackRangeType attackRangeType = AttackRangeType.Melee;
        public bool isUnarmed;
        public EquipmentRarity rarity = EquipmentRarity.Common;
        public string requiredProficiency;
        public string iconPath;

        // Weapon & Armor properties
        public int weaponPower;            // Base Damage
        public float weaponScaling;
        public int accuracyModifier;       // Weapon Accuracy modifier
        public int breakPowerModifier;     // Weapon Break Power modifier
        public Element damageElement = Element.Physical;
        public string fixedSpecialEffect;
        public string specialEffectId;
        public int requiredCharacterLevel = 1;
        public string allowedClassesText;
        public string suggestedSource;
        public string baseStatsSummary;
        public string[] weaponProperties = Array.Empty<string>();
        public string[] weaponEffects = Array.Empty<string>();

        public int physicalDefense;
        public int magicDefense;
        public AbilityScores abilityBonuses;
        public StatModifier[] modifiers = Array.Empty<StatModifier>();
        public ElementalResistanceBonus[] elementalResistances = Array.Empty<ElementalResistanceBonus>();
        public Affinities affinities;
        public EquipmentRestriction restrictions;

        // Inventory & Equipment System progression and economy properties
        public int equipmentLevel = 1;
        public int maxUpgradeLevel = 5;
        public int baseValue = 50;
        public string legendaryEffectId;
        public string mythicEffectId;
        public string affixPoolId;

        public EquipmentType GetEquipmentCategory() => slot switch
        {
            EquipmentSlot.MainHand => EquipmentType.Weapon,
            EquipmentSlot.SecondHand => EquipmentType.OffHand,
            EquipmentSlot.HeadArmor => EquipmentType.Head,
            EquipmentSlot.BodyArmor => EquipmentType.Body,
            EquipmentSlot.LegArmor => EquipmentType.Legs,
            EquipmentSlot.FootArmor => EquipmentType.Feet,
            _ => EquipmentType.Accessory
        };
    }

    // Reusable validator enforcing Strict Weapon Compatibility and Equipment Restrictions.
    public static class EquipmentValidator
    {
        public static bool IsAccessorySlot(EquipmentSlot slot) =>
            slot == EquipmentSlot.Accessory1 || slot == EquipmentSlot.Accessory2;

        public static bool SlotMatches(EquipmentDef item, EquipmentSlot targetSlot, ClassDef classDef = null)
        {
            if (item == null) return false;
            if (IsAccessorySlot(targetSlot) && IsAccessorySlot(item.slot)) return true;

            // Off-hand / Dual-wielding weapon exception:
            // e.g., Barbarian with 1-Handed Axe in Second Hand, or Rogue with Dagger in Second Hand
            if (targetSlot == EquipmentSlot.SecondHand && item.slot == EquipmentSlot.MainHand)
            {
                if (classDef != null && classDef.secondHandWeapons != null && classDef.secondHandWeapons.Contains(item.weaponType))
                    return true;
            }

            return item.slot == targetSlot;
        }

        // Returns null when the item can be equipped in targetSlot by the character; otherwise a descriptive error.
        // Enforces Strict Compatibility on MainHand and SecondHand with zero exceptions (even for Legendary items).
        public static string Validate(
            EquipmentDef item,
            EquipmentSlot targetSlot,
            ClassDef classDef,
            RaceDef raceDef = null,
            int level = 1,
            AbilityScores? finalScores = null,
            string characterId = null)
        {
            if (item == null) return "Equipment item is null.";
            if (!SlotMatches(item, targetSlot, classDef))
                return $"{item.name} ({EquipmentSlots.DisplayName(item.slot)}) cannot be equipped in {EquipmentSlots.DisplayName(targetSlot)}.";

            // 1. Strict Class Compatibility (Prompt Section 5: Main Hand & Second Hand compatibility must follow Allowed Classes)
            var r = item.restrictions;
            if (r != null && r.allowedClasses != null && r.allowedClasses.Length > 0)
            {
                if (classDef == null || !r.allowedClasses.Contains(classDef.id))
                    return $"{item.name} is not compatible with class {classDef?.name ?? "Unknown"} (requires class {string.Join(", ", r.allowedClasses)}).";
            }
            else
            {
                // Fallback to class weapon compatibility matrix if item does not define explicit allowed classes
                if (targetSlot == EquipmentSlot.MainHand)
                {
                    if (classDef != null && classDef.mainHandWeapons != null && classDef.mainHandWeapons.Length > 0)
                    {
                        if (item.weaponType == WeaponType.None || !classDef.mainHandWeapons.Contains(item.weaponType))
                            return $"Incompatible Main Hand weapon ({item.weaponType}) for {classDef.name}.";
                    }
                }
                else if (targetSlot == EquipmentSlot.SecondHand)
                {
                    if (classDef != null && classDef.secondHandWeapons != null && classDef.secondHandWeapons.Length > 0)
                    {
                        if (item.weaponType == WeaponType.None || !classDef.secondHandWeapons.Contains(item.weaponType))
                            return $"Incompatible Second Hand weapon ({item.weaponType}) for {classDef.name}.";
                    }
                }
            }

            // 2. Item-specific restrictions (Race, Character, Level, Ability Score requirements)
            if (r != null)
            {
                if (r.allowedRaces != null && r.allowedRaces.Length > 0)
                {
                    if (raceDef == null || !r.allowedRaces.Contains(raceDef.id))
                        return $"{item.name} requires race: {string.Join("/", r.allowedRaces)}.";
                }
                if (r.allowedCharacterIds != null && r.allowedCharacterIds.Length > 0)
                {
                    if (string.IsNullOrEmpty(characterId) || !r.allowedCharacterIds.Contains(characterId))
                        return $"{item.name} is restricted to specific characters: {string.Join("/", r.allowedCharacterIds)}.";
                }
                if (level < r.minLevel)
                    return $"{item.name} requires level {r.minLevel} (current: {level}).";

                if (finalScores.HasValue)
                {
                    var scores = finalScores.Value;
                    foreach (var a in AbilityScores.AllAbilities)
                    {
                        int req = r.minAbilityScores[a];
                        if (req > 0 && scores[a] < req)
                            return $"{item.name} requires {a} {req} (current: {scores[a]}).";
                    }
                }
            }

            return null;
        }

        static int allowedInterpolationClassesCount(this EquipmentRestriction _, string[] arr) => arr?.Length ?? 0;
    }

    // Data-driven Passive Skill definition supporting Starter Passives and conditional class effects.
    [Serializable]
    public class PassiveDef
    {
        public string id, name, description;
        public string classId;
        public bool isStarterPassive;
        public int tier = 1;
        public int maxRank = 3;
        public AbilityScores abilityBonuses;
        public StatModifier[] modifiers = Array.Empty<StatModifier>();
        public ElementalResistanceBonus[] elementalResistances = Array.Empty<ElementalResistanceBonus>();
        public Affinities affinities;

        // Configurable Starter Passive effect parameters (Section 5 & Section 9)
        public int weaponAttackPowerBonus;         // Fighter — Weapon Proficiency
        public int lowHpPhysicalPowerBonus;        // Barbarian — Savage Instinct
        public float lowHpThreshold = 0.5f;        // 50% HP threshold for Savage Instinct
        public int unarmedBreakPowerBonus;         // Martial Artist — Martial Discipline
        public int critChanceVsDebuffedBonus;      // Rogue — Opportunist
        public int rangedAccuracyBonus;            // Ranger — Hunter's Instinct (Ranged basic attacks & ranged active skills only)
        public int clericHealingBonus;             // Cleric — Divine Grace
        public int arcaneMpCostReduction;          // Wizard — Arcane Affinity
        public int pactMagicPowerBonus;            // Warlock — Pact Affinity
        public int natureMagicAndHealBonus;        // Druid — Nature's Attunement
    }

    // Configurable Accuracy & Hit Chance system (Section 9).
    // Hit Chance = Base Hit Chance + Attacker Accuracy - Target Evasion, clamped to [minHitChance, maxHitChance].
    // Accuracy and QTE Performance are calculated independently; a successful QTE never guarantees a 100% hit.
    [Serializable]
    public class AccuracyConfig
    {
        public float baseHitChance = 85f;
        public float minHitChance = 5f;
        public float maxHitChance = 95f;
        public float dexAccuracyScaling = 2f;
        // GDD Bab 5 §7 & Bab 12: QTE does NOT alter Hit Chance. Base bonuses default to 0.
        public float perfectQteHitBonus = 0f;
        public float goodQteHitBonus = 0f;
        public float partialQteHitBonus = 0f;
        public float missQteHitBonus = 0f;

        public static readonly AccuracyConfig Default = new AccuracyConfig();
    }

    public struct AttackExecutionEvaluation
    {
        public AttackCategory category;
        public float attackerAccuracy;
        public float targetEvasion;
        public float qteHitBonus;
        public float hitChance;          // clamped to [minHitChance, maxHitChance], e.g. [5%, 95%]
        public float qteDamageMultiplier;
        public bool isHit;
    }

    public static class AccuracySystem
    {
        // Determines whether an action is Melee, Ranged, or Magic.
        public static AttackCategory DetermineCategory(Unit attackerUnit, SkillDef skill = null)
        {
            if (skill != null)
            {
                if (skill.kind == SkillKind.Magic) return AttackCategory.Magic;
                if (skill.isRanged) return AttackCategory.Ranged;
                return AttackCategory.Melee;
            }
            if (attackerUnit != null && attackerUnit.equipped.TryGetValue(EquipmentSlot.MainHand, out var mainHand) && mainHand != null)
            {
                if (mainHand.attackRangeType == AttackRangeType.Ranged)
                    return AttackCategory.Ranged;
            }
            return AttackCategory.Melee;
        }

        public static AttackCategory DetermineCategory(Combatant attacker, SkillDef skill = null) =>
            DetermineCategory(attacker?.unit, skill);

        // Calculates Attacker Accuracy for the given AttackCategory.
        // DEX Ranged Accuracy Bonus (+2% per DEX Modifier) and Ranger's Hunter's Instinct apply strictly
        // to AttackCategory.Ranged (ranged basic attacks & ranged active skills), never Melee or Elemental/Magic.
        public static float CalculateAttackerAccuracy(Unit attackerUnit, AttackCategory category, SkillDef skill = null, AccuracyConfig config = null)
        {
            if (attackerUnit == null) return 0f;
            var cfg = config ?? AccuracyConfig.Default;
            float acc = category == AttackCategory.Ranged
                ? attackerUnit.Mod(Ability.DEX) * cfg.dexAccuracyScaling
                : 0f;

            foreach (var eq in attackerUnit.equipped.Values)
            {
                if (eq != null) acc += eq.accuracyModifier;
            }

            foreach (var p in attackerUnit.passives)
            {
                if (p == null) continue;
                // Hunter's Instinct: Ranged Accuracy bonus applies strictly to Ranged attacks/skills
                if (p.rangedAccuracyBonus != 0 && category == AttackCategory.Ranged)
                    acc += p.rangedAccuracyBonus;
            }

            if (attackerUnit.background != null)
            {
                var bgRank = attackerUnit.background.GetRank(attackerUnit.level);
                if (bgRank != null && bgRank.accuracyBonus > 0)
                    acc += bgRank.accuracyBonus;
            }

            return acc;
        }

        public static float CalculateAttackerAccuracy(Combatant attacker, AttackCategory category, SkillDef skill = null, AccuracyConfig config = null) =>
            CalculateAttackerAccuracy(attacker?.unit, category, skill, config);

        public static float GetQteHitBonus(QteResult? qteResult, AccuracyConfig config = null)
        {
            if (!qteResult.HasValue) return 0f;
            var cfg = config ?? AccuracyConfig.Default;
            return qteResult.Value switch
            {
                QteResult.Perfect => cfg.perfectQteHitBonus,
                QteResult.Good => cfg.goodQteHitBonus,
                _ => cfg.missQteHitBonus
            };
        }

        // Conceptual formula: Hit Chance = Base Hit Chance + Attacker Accuracy (+ optional QTE bonus) - Target Evasion
        // Always clamped to [minHitChance, maxHitChance] so a successful QTE never guarantees a hit.
        public static float CalculateHitChance(
            Unit attackerUnit,
            int targetEvasion,
            AttackCategory category,
            QteResult? qteResult = null,
            SkillDef skill = null,
            AccuracyConfig config = null)
        {
            var cfg = config ?? AccuracyConfig.Default;
            float attackerAcc = CalculateAttackerAccuracy(attackerUnit, category, skill, cfg);
            float qteBonus = GetQteHitBonus(qteResult, cfg);
            float raw = cfg.baseHitChance + attackerAcc + qteBonus - targetEvasion;
            return Math.Clamp(raw, cfg.minHitChance, cfg.maxHitChance);
        }

        public static float CalculateHitChance(
            Combatant attacker,
            Combatant target,
            AttackCategory category,
            QteResult? qteResult = null,
            SkillDef skill = null,
            AccuracyConfig config = null)
        {
            int targetEva = target != null ? target.EffectiveDerived.evasion : 0;
            return CalculateHitChance(attacker?.unit, targetEva, category, qteResult, skill, config);
        }

        // Evaluates Accuracy (Hit Chance & hit roll) and QTE Performance (damage multiplier) independently.
        // rollPercent is in [0, 100]: an attack hits if rollPercent <= hitChance.
        // Because hitChance <= maxHitChance (default 95%), rolls above maxHitChance miss even on a Perfect QTE.
        public static AttackExecutionEvaluation EvaluateAttack(
            Combatant attacker,
            Combatant target,
            SkillDef skill,
            QteResult? qteResult,
            float rollPercent,
            AccuracyConfig config = null)
        {
            var cfg = config ?? AccuracyConfig.Default;
            var category = DetermineCategory(attacker, skill);
            float attackerAcc = CalculateAttackerAccuracy(attacker, category, skill, cfg);
            float targetEva = target != null ? target.EffectiveDerived.evasion : 0f;
            float qteHitBonus = GetQteHitBonus(qteResult, cfg);
            float hitChance = Math.Clamp(cfg.baseHitChance + attackerAcc + qteHitBonus - targetEva, cfg.minHitChance, cfg.maxHitChance);
            float qteDamageMult = qteResult.HasValue ? QteConfig.Offense(qteResult.Value) : 1f;
            bool isHit = rollPercent <= hitChance;

            return new AttackExecutionEvaluation
            {
                category = category,
                attackerAccuracy = attackerAcc,
                targetEvasion = targetEva,
                qteHitBonus = qteHitBonus,
                hitChance = hitChance,
                qteDamageMultiplier = qteDamageMult,
                isHit = isHit
            };
        }
    }

    // Detailed breakdown of how a Derived Stat was calculated, used by UI tooltips and tests.
    public class StatBreakdown
    {
        public DerivedStatId statId;
        public string displayName;
        public string description;
        public string primarySources;
        public string formulaSummary;
        public int baseAndClassValue;
        public int abilityModifierContribution;
        public int raceAndBackgroundBonus;
        public int equipmentBonus;
        public int permanentBonus;
        public int temporaryBonus;
        public int finalValue;

        public string FormatTooltip()
        {
            string valStr = DerivedStats.IsPercentage(statId) ? $"{finalValue}%" : finalValue.ToString();
            var parts = new List<string>
            {
                $"{displayName.ToUpperInvariant()}: {valStr} (SRC: {primarySources})",
                description.ToUpperInvariant(),
                $"FORMULA: {formulaSummary.ToUpperInvariant()}"
            };
            var contrib = new List<string>();
            contrib.Add($"BASE {baseAndClassValue}");
            if (abilityModifierContribution != 0) contrib.Add($"MOD {(abilityModifierContribution >= 0 ? "+" : "")}{abilityModifierContribution}");
            if (raceAndBackgroundBonus != 0) contrib.Add($"TRAIT {(raceAndBackgroundBonus >= 0 ? "+" : "")}{raceAndBackgroundBonus}");
            if (equipmentBonus != 0) contrib.Add($"EQP {(equipmentBonus >= 0 ? "+" : "")}{equipmentBonus}");
            if (permanentBonus != 0) contrib.Add($"PERM {(permanentBonus >= 0 ? "+" : "")}{permanentBonus}");
            if (temporaryBonus != 0) contrib.Add($"BUFF {(temporaryBonus >= 0 ? "+" : "")}{temporaryBonus}");
            parts.Add("SOURCES: " + string.Join(" ", contrib));
            return string.Join("\n", parts);
        }
    }

    // Reusable, safe calculation engine for Derived Stats and Combat Resolution (FELNA-SYS-ATTR-001 FINAL).
    public static class StatCalculator
    {
        public static ModifierOrder DefaultModifierOrder = ModifierOrder.FlatBeforePercent;
        const float FloorEpsilon = 1e-4f;

        public static int FloorInt(float value) => (int)Math.Floor(value + FloorEpsilon);

        // Pure finalized formula helpers (FELNA-SYS-ATTR-001 Section 4 & 5)
        public static float CalculatePhysicalSkillBaseDamage(float skillPower, int rawStr, float scaling) =>
            skillPower + (rawStr * scaling);

        public static float CalculateElementalSkillBaseDamage(float skillPower, int rawInt, float scaling) =>
            skillPower + (rawInt * scaling);

        public static int CalculateMaxHp(float baseHp, int vitModifier, float extraBasePercentAdd = 0f, float flatBonus = 0f, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float val = baseHp * Math.Max(0f, 1f + cfg.vitMaxHpPerMod * vitModifier + extraBasePercentAdd) + flatBonus;
            return Math.Max(1, FloorInt(val));
        }

        public static int CalculateMaxMp(float baseMp, int intModifier, float extraBasePercentAdd = 0f, float flatBonus = 0f, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float val = baseMp * Math.Max(0f, 1f + cfg.intMaxMpPerMod * intModifier + extraBasePercentAdd) + flatBonus;
            return Math.Max(0, FloorInt(val));
        }

        public static float CalculateRangedAccuracyBonus(int dexModifier, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return cfg.dexRangedAccuracyPerMod * 100f * dexModifier;
        }

        public static float CalculateEvasionBonus(int dexModifier, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return cfg.dexEvasionPerMod * 100f * dexModifier;
        }

        public static float CalculateQteWindowBonus(int dexModifier, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return Math.Clamp(cfg.dexQteWindowPerMod * 100f * dexModifier, cfg.qteWindowMinFromAttr * 100f, cfg.qteWindowSharedMax * 100f);
        }

        public static int CalculateHealingOutput(float baseHealing, int wisModifier, float extraBasePercentAdd = 0f, float healingReceivedPercentAdd = 0f, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float val = baseHealing * Math.Max(0f, 1f + cfg.wisHealingPowerPerMod * wisModifier + extraBasePercentAdd) * Math.Max(0f, 1f + healingReceivedPercentAdd);
            return Math.Max(0, FloorInt(val));
        }

        // 1. Defensive Attribute-Driven Helpers (Primary w1 > Secondary w2)
        public static float CalculateShieldPowerBonus(int wisModifier, int chaModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float raw = cfg.wisShieldPowerPerMod * wisModifier + cfg.chaShieldPowerPerMod * chaModifier;
            return Math.Clamp(raw, cfg.shieldPowerMin, cfg.shieldPowerMax);
        }

        public static int CalculateShieldOutput(float baseShield, int wisModifier, int chaModifier = 0, float extraBasePercentAdd = 0f, float flatBonus = 0f, AttributeSystemConfig config = null)
        {
            float bonus = CalculateShieldPowerBonus(wisModifier, chaModifier, config);
            float val = baseShield * Math.Max(0f, 1f + bonus + extraBasePercentAdd) + flatBonus;
            return Math.Max(0, FloorInt(val));
        }

        public static float CalculateDamageReductionBonus(int vitModifier, int strModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float raw = cfg.vitDamageReductionPerMod * vitModifier + cfg.strDamageReductionPerMod * strModifier;
            return Math.Clamp(raw, 0f, cfg.maxDamageReduction);
        }

        public static int CalculateStatusResistanceBonus(int vitModifier, int wisModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.vitStatusResPerMod * vitModifier + cfg.wisStatusResPerMod * wisModifier);
        }

        public static int CalculateMentalResistanceBonus(int wisModifier, int intModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.wisMentalResPerMod * wisModifier + cfg.intMentalResPerMod * intModifier);
        }

        public static int CalculateStaggerResistanceBonus(int vitModifier, int strModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.vitStaggerResPerMod * vitModifier + cfg.strStaggerResPerMod * strModifier);
        }

        public static int CalculatePhysicalDefenseBonus(int strModifier, int vitModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.strPhysDefPerMod * strModifier + cfg.vitPhysDefPerMod * vitModifier);
        }

        public static int CalculateMagicDefenseBonus(int intModifier, int wisModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.intMagDefPerMod * intModifier + cfg.wisMagDefPerMod * wisModifier);
        }

        public static int CalculateBlockPowerBonus(int strModifier, int vitModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.strBlockPowerPerMod * strModifier + cfg.vitBlockPowerPerMod * vitModifier);
        }

        // 2. Offensive Attribute-Driven Helpers (Physical Crit only; Elemental has no Crit Chance)
        public static int CalculatePhysicalCritChanceBonus(int dexModifier, int strModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.dexCritChancePerMod * dexModifier + cfg.strCritChancePerMod * strModifier);
        }

        public static int CalculateArmorPenetrationBonus(int strModifier, int dexModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.strArmorPenPerMod * strModifier + cfg.dexArmorPenPerMod * dexModifier);
        }

        public static int CalculateMagicPenetrationBonus(int intModifier, int wisModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.intMagicPenPerMod * intModifier + cfg.wisMagicPenPerMod * wisModifier);
        }

        public static int CalculateCounterPowerBonus(int dexModifier, int strModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.dexCounterPowerPerMod * dexModifier + cfg.strCounterPowerPerMod * strModifier);
        }

        public static int CalculateUniversalBreakPowerBonus(int strModifier, int dexModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.strBreakPowerPerMod * strModifier + cfg.dexBreakPowerPerMod * dexModifier);
        }

        // 3. Combat Execution Attribute-Driven Helpers
        public static int CalculateInitiativeBonus(int dexModifier, int intModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.dexInitiativePerMod * dexModifier + cfg.intInitiativePerMod * intModifier);
        }

        public static int CalculateActionSpeedBonus(int dexModifier, int intModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.dexActionSpeedPerMod * dexModifier + cfg.intActionSpeedPerMod * intModifier);
        }

        public static int CalculateQteStabilityBonus(int dexModifier, int wisModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.dexQteStabilityPerMod * dexModifier + cfg.wisQteStabilityPerMod * wisModifier);
        }

        // 4. Support Attribute-Driven Helpers (CHA Primary + WIS/INT Secondary)
        public static float CalculateBuffEffectivenessBonus(int chaModifier, AttributeSystemConfig config) =>
            CalculateBuffEffectivenessBonus(chaModifier, 0, config);

        public static float CalculateBuffEffectivenessBonus(int chaModifier, int wisModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float raw = cfg.chaBuffEffectivenessPerMod * chaModifier + cfg.wisBuffEffectivenessPerMod * wisModifier;
            return Math.Clamp(raw, cfg.chaBuffEffMin, cfg.chaBuffEffMax);
        }

        public static float CalculateFinalBuffMagnitude(float baseBuffMagnitude, int chaModifier, AttributeSystemConfig config) =>
            CalculateFinalBuffMagnitude(baseBuffMagnitude, chaModifier, 0, config);

        public static float CalculateFinalBuffMagnitude(float baseBuffMagnitude, int chaModifier, int wisModifier = 0, AttributeSystemConfig config = null) =>
            baseBuffMagnitude * (1f + CalculateBuffEffectivenessBonus(chaModifier, wisModifier, config));

        public static float CalculateDebuffEffectivenessBonus(int chaModifier, int intModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            float raw = cfg.chaDebuffEffectivenessPerMod * chaModifier + cfg.intDebuffEffectivenessPerMod * intModifier;
            return Math.Clamp(raw, cfg.debuffEffMin, cfg.debuffEffMax);
        }

        public static float CalculateFinalDebuffMagnitude(float baseDebuffMagnitude, int chaModifier, int intModifier = 0, AttributeSystemConfig config = null) =>
            baseDebuffMagnitude * (1f + CalculateDebuffEffectivenessBonus(chaModifier, intModifier, config));

        public static int CalculateSupportSkillPowerBonus(int chaModifier, int wisModifier = 0, AttributeSystemConfig config = null)
        {
            var cfg = config ?? AttributeSystemConfig.Default;
            return FloorInt(cfg.chaSupportPowerPerMod * chaModifier + cfg.wisSupportPowerPerMod * wisModifier);
        }

        // D20 Attribute Check Evaluation (FELNA-SYS-EVT-D20-001):
        // Check Result = D20 Roll + Party Highest Attribute Modifier.
        // Natural 20 always yields Critical Success; Natural 1 always yields Critical Failure;
        // Natural 2-19 compares Check Result against Difficulty Class (DC).
        public static AttributeCheckResultCategory EvaluateD20AttributeCheck(
            int d20Roll,
            int partyHighestModifier,
            int difficultyClass,
            out int checkResult)
        {
            checkResult = d20Roll + partyHighestModifier;
            if (d20Roll >= 20) return AttributeCheckResultCategory.CriticalSuccess;
            if (d20Roll <= 1) return AttributeCheckResultCategory.CriticalFailure;
            return checkResult >= difficultyClass
                ? AttributeCheckResultCategory.Success
                : AttributeCheckResultCategory.Failure;
        }

        public static string FormatAttributeCheckCategory(AttributeCheckResultCategory category) => category switch
        {
            AttributeCheckResultCategory.CriticalSuccess => "CRITICAL SUCCESS",
            AttributeCheckResultCategory.Success => "SUCCESS",
            AttributeCheckResultCategory.Failure => "FAILURE",
            AttributeCheckResultCategory.CriticalFailure => "CRITICAL FAILURE",
            _ => "FAILURE"
        };

        // Legacy passive social formula superseded by D20 Attribute Check System (FELNA-SYS-EVT-D20-001).
        public static int CalculateSocialCheckValue(int chaModifier, int socialBonus = 0) =>
            10 + chaModifier + socialBonus;

        // Evaluates a base value with flat, percentage, and multiplier modifiers using unified floor() rounding.
        public static int EvaluateModifiers(
            float baseValue,
            IEnumerable<StatModifier> modifiers,
            ModifierOrder order,
            int minValue = 0,
            int maxValue = 9999)
        {
            float flat = 0f;
            float percentAdd = 0f;
            float mult = 1f;

            if (modifiers != null)
            {
                foreach (var m in modifiers)
                {
                    switch (m.kind)
                    {
                        case ModifierKind.Flat: flat += m.value; break;
                        case ModifierKind.PercentAdd: percentAdd += m.value; break;
                        case ModifierKind.Multiplier: mult *= m.value; break;
                    }
                }
            }

            float result = order == ModifierOrder.FlatBeforePercent
                ? (baseValue + flat) * Math.Max(0f, 1f + percentAdd) * mult
                : (baseValue * Math.Max(0f, 1f + percentAdd) + flat) * mult;

            return Math.Clamp(FloorInt(result), minValue, maxValue);
        }

        // Non-compounding Base Value evaluation for percentage-scaled attribute stats (MaxHP, MaxMP, HealingPower).
        public static int EvaluateBasePercentModifiers(
            float baseValue,
            float attributePercentAdd,
            float preFlatBonus,
            IEnumerable<StatModifier> modifiers,
            int minValue = 0,
            int maxValue = 9999)
        {
            float flat = preFlatBonus;
            float percentAdd = attributePercentAdd;
            float mult = 1f;

            if (modifiers != null)
            {
                foreach (var m in modifiers)
                {
                    switch (m.kind)
                    {
                        case ModifierKind.Flat: flat += m.value; break;
                        case ModifierKind.PercentAdd: percentAdd += m.value; break;
                        case ModifierKind.Multiplier: mult *= m.value; break;
                    }
                }
            }

            float result = (baseValue * Math.Max(0f, 1f + percentAdd) + flat) * mult;
            return Math.Clamp(FloorInt(result), minValue, maxValue);
        }

        // Calculates all Derived Stats from an AbilityScoreSheet, ClassDef, level, equipment, passives, and modifiers.
        public static DerivedStats Calculate(
            AbilityScoreSheet abilities,
            ClassDef classDef,
            int level = 1,
            IEnumerable<EquipmentDef> equipment = null,
            IEnumerable<StatModifier> modifiers = null,
            Stats permanentLegacyBonuses = default,
            IEnumerable<PassiveDef> passives = null,
            IReadOnlyDictionary<EquipmentSlot, EquipmentDef> equippedSlots = null)
        {
            var cfg = AttributeSystemConfig.Default;
            var scores = abilities.FinalScores;
            var mods = abilities.AbilityModifiers;
            var c = classDef ?? Database.Classes["knight"];
            int lvl = Math.Max(1, level);
            var eqList = equipment?.Where(e => e != null).ToList() ?? new List<EquipmentDef>();
            var passiveList = passives?.Where(p => p != null).ToList() ?? new List<PassiveDef>();
            var allMods = new List<StatModifier>();
            if (modifiers != null) allMods.AddRange(modifiers);
            foreach (var eq in eqList)
                if (eq.modifiers != null) allMods.AddRange(eq.modifiers);

            var mainHand = equippedSlots != null && equippedSlots.TryGetValue(EquipmentSlot.MainHand, out var mh)
                ? mh
                : eqList.FirstOrDefault(e => e.slot == EquipmentSlot.MainHand);
            bool hasWeapon = mainHand != null && !mainHand.isUnarmed && mainHand.weaponType != WeaponType.None;
            bool isUnarmed = mainHand == null || mainHand.isUnarmed || mainHand.weaponType == WeaponType.Fist;

            foreach (var p in passiveList)
            {
                if (p.weaponAttackPowerBonus != 0 && hasWeapon)
                    allMods.Add(StatModifier.ForDerived(DerivedStatId.PhysicalPower, p.weaponAttackPowerBonus, ModifierKind.Flat, ModifierSource.Passive, p.name));
                if (p.unarmedBreakPowerBonus != 0 && isUnarmed)
                    allMods.Add(StatModifier.ForDerived(DerivedStatId.PhysicalBreakPower, p.unarmedBreakPowerBonus, ModifierKind.Flat, ModifierSource.Passive, p.name));
                if (p.clericHealingBonus != 0)
                    allMods.Add(StatModifier.ForDerived(DerivedStatId.HealingPower, p.clericHealingBonus, ModifierKind.Flat, ModifierSource.Passive, p.name));
                if (p.pactMagicPowerBonus != 0)
                    allMods.Add(StatModifier.ForDerived(DerivedStatId.MagicPower, p.pactMagicPowerBonus, ModifierKind.Flat, ModifierSource.Passive, p.name));
                if (p.natureMagicAndHealBonus != 0)
                {
                    allMods.Add(StatModifier.ForDerived(DerivedStatId.MagicPower, p.natureMagicAndHealBonus, ModifierKind.Flat, ModifierSource.Passive, p.name));
                    allMods.Add(StatModifier.ForDerived(DerivedStatId.HealingPower, p.natureMagicAndHealBonus, ModifierKind.Flat, ModifierSource.Passive, p.name));
                }
            }

            int eqWeaponPower = 0;
            float eqWeaponScaling = 0f;
            int eqBreakBonus = 0;
            int eqPhysDef = 0;
            int eqMagDef = 0;

            if (equippedSlots != null)
            {
                foreach (var kvp in equippedSlots)
                {
                    var slot = kvp.Key;
                    var e = kvp.Value;
                    if (e == null) continue;

                    if (slot == EquipmentSlot.SecondHand)
                        eqWeaponPower += FloorInt(e.weaponPower * 0.5f);
                    else
                        eqWeaponPower += e.weaponPower;

                    eqWeaponScaling += e.weaponScaling;
                    eqBreakBonus += e.breakPowerModifier;
                    eqPhysDef += e.physicalDefense;
                    eqMagDef += e.magicDefense;
                }
            }
            else
            {
                foreach (var e in eqList)
                {
                    if (e.slot == EquipmentSlot.SecondHand)
                        eqWeaponPower += FloorInt(e.weaponPower * 0.5f);
                    else
                        eqWeaponPower += e.weaponPower;

                    eqWeaponScaling += e.weaponScaling;
                    eqBreakBonus += e.breakPowerModifier;
                    eqPhysDef += e.physicalDefense;
                    eqMagDef += e.magicDefense;
                }
            }

            int Eval(DerivedStatId id, float baseVal, int minVal = 0, int maxVal = 9999)
            {
                var statMods = allMods.Where(m => !m.isAbilityModifier && m.derivedStat == id);
                var order = Database.Formulas.TryGetValue(Database.DerivedStatDefs[id].formulaId, out var f)
                    ? f.modifierOrder
                    : DefaultModifierOrder;
                return EvaluateModifiers(baseVal, statMods, order, minVal, maxVal);
            }

            int EvalBasePct(DerivedStatId id, float baseVal, float attrPct, float preFlat, int minVal = 0, int maxVal = 9999)
            {
                var statMods = allMods.Where(m => !m.isAbilityModifier && m.derivedStat == id);
                return EvaluateBasePercentModifiers(baseVal, attrPct, preFlat, statMods, minVal, maxVal);
            }

            // 1. Resource Stats (Base Value Reference — non-compounding, floor once)
            float baseHp = c.baseHp + (lvl - 1) * c.levelHpGrowth;
            float baseMp = c.baseMp + (lvl - 1) * c.levelMpGrowth;
            // Shield Power: Primary WIS (+3.5%/mod), Secondary CHA (+1.5%/mod) — separate from Healing Power (GDD Bab 8 §8.1)
            float shieldBonusPct = CalculateShieldPowerBonus(mods.wis, mods.cha, cfg);
            float baseShield = c.baseShield;

            // 2. Offensive & Support Stats
            // STR -> Raw STR Physical scaling; INT -> Raw INT Elemental scaling (no double scaling)
            float weaponPower = c.baseWeaponPower + eqWeaponPower + permanentLegacyBonuses.atk;
            float rawStrScaling = (c.weaponScaling + eqWeaponScaling) * 0.25f;
            float rawPhysPower = weaponPower + (scores.str * rawStrScaling);
            float rawRangedPower = c.baseRangedPower + eqWeaponPower + permanentLegacyBonuses.atk;
            float spellPower = c.baseSpellPower + permanentLegacyBonuses.mag;
            float rawIntScaling = c.spellScaling * 0.25f;
            float rawMagPower = spellPower + (scores.intel * rawIntScaling);

            // WIS -> Healing Power (+4% Base Healing per WIS Modifier, strictly separate from Shield Power & DR)
            float flatHealMods = permanentLegacyBonuses.mag + allMods.Where(m => !m.isAbilityModifier && m.derivedStat == DerivedStatId.HealingPower && m.kind == ModifierKind.Flat).Sum(m => m.value);
            float baseHealForWis = c.baseHealing + flatHealMods;
            float healWisMult = Math.Max(0f, 1f + cfg.wisHealingPowerPerMod * mods.wis);
            var nonFlatHealMods = allMods.Where(m => !m.isAbilityModifier && m.derivedStat == DerivedStatId.HealingPower && m.kind != ModifierKind.Flat);
            int finalHealPower = EvaluateBasePercentModifiers(baseHealForWis, cfg.wisHealingPowerPerMod * mods.wis, 0f, nonFlatHealMods, 1, 9999);

            // CHA -> Buff Effectiveness (Primary CHA +4%/mod, Secondary WIS +1.5%/mod),
            //        Debuff Effectiveness (Primary CHA +3.5%/mod, Secondary INT +1.5%/mod),
            //        Support Skill Power (Primary CHA +3%/mod, Secondary WIS +1.5%/mod)
            float buffEffBonus = CalculateBuffEffectivenessBonus(mods.cha, mods.wis, cfg);
            float debuffEffBonus = CalculateDebuffEffectivenessBonus(mods.cha, mods.intel, cfg);
            float rawSupportSkillPower = c.baseSupportPower + CalculateSupportSkillPowerBonus(mods.cha, mods.wis, cfg);
            int finalSupportPower = Eval(DerivedStatId.SupportPower, rawSupportSkillPower, cfg.supportPowerMin, cfg.supportPowerMax);

            // Physical Critical Chance: Primary DEX (+1.5%/mod), Secondary STR (+0.5%/mod); Elemental has no Critical Chance
            float rawCritChance = c.baseCritChance + CalculatePhysicalCritChanceBonus(mods.dex, mods.str, cfg);
            float rawCritDamage = c.baseCritDamage;
            // Armor Penetration: Primary STR (+1.2/mod), Secondary DEX (+0.6/mod)
            float rawArmorPen = c.baseArmorPen + CalculateArmorPenetrationBonus(mods.str, mods.dex, cfg);
            // Magic Penetration: Primary INT (+1.2/mod), Secondary WIS (+0.6/mod)
            float rawMagicPen = c.baseMagicPen + CalculateMagicPenetrationBonus(mods.intel, mods.wis, cfg);

            // 3. Defensive Stats (Connected Primary + Secondary Attribute Modifiers)
            // Physical Defense: Primary STR (+1.5/mod), Secondary VIT (+0.75/mod)
            float rawPhysDef = c.basePhysicalDefense + eqPhysDef + permanentLegacyBonuses.def + CalculatePhysicalDefenseBonus(mods.str, mods.vit, cfg);
            // Magic Defense: Primary INT (+1.5/mod), Secondary WIS (+0.75/mod)
            float rawMagDef = c.baseMagicDefense + eqMagDef + CalculateMagicDefenseBonus(mods.intel, mods.wis, cfg);
            // Evasion: Primary DEX (+2.0%/mod), cap 75%
            float rawEvasion = c.baseEvasion + CalculateEvasionBonus(mods.dex, cfg);
            // Block Power: Primary STR (+2.0/mod), Secondary VIT (+1.0/mod), cap 90%
            float rawBlock = c.baseBlockPower + CalculateBlockPowerBonus(mods.str, mods.vit, cfg);
            // Status Resistance: Primary VIT (+2.0%/mod), Secondary WIS (+1.0%/mod), range [-85%, +85%]
            float rawStatusRes = c.baseStatusResistance + CalculateStatusResistanceBonus(mods.vit, mods.wis, cfg);
            // Mental Resistance: Primary WIS (+2.0%/mod), Secondary INT (+1.0%/mod), range [-85%, +85%]
            float rawMentalRes = c.baseMentalResistance + CalculateMentalResistanceBonus(mods.wis, mods.intel, cfg);
            // Stagger Resistance: Primary VIT (+2.0%/mod), Secondary STR (+1.0%/mod), cap 75%
            float rawStaggerRes = c.baseStaggerResistance + CalculateStaggerResistanceBonus(mods.vit, mods.str, cfg);
            // Damage Reduction: Primary VIT (+1.0%/mod), Secondary STR (+0.5%/mod), shared cap 25%
            float drBonus = CalculateDamageReductionBonus(mods.vit, mods.str, cfg);

            // 4. Turn & Execution Stats (Primary DEX, Secondary INT — never grants extra turns)
            float rawInitiative = c.baseInitiative + permanentLegacyBonuses.spd + CalculateInitiativeBonus(mods.dex, mods.intel, cfg);
            float rawActionSpeed = c.baseActionSpeed + CalculateActionSpeedBonus(mods.dex, mods.intel, cfg);

            // 5. QTE & Reaction Stats
            // Timing QTE Window: DEX only (+3%/mod, floor -15%, shared cap +25%)
            float rawQteTiming = c.baseQteTimingBonus + CalculateQteWindowBonus(mods.dex, cfg);
            // QTE Stability: Primary DEX (+2.0%/mod), Secondary WIS (+1.0%/mod), cap 50%
            float rawQteStability = c.baseQteStability + CalculateQteStabilityBonus(mods.dex, mods.wis, cfg);
            // Counter Power: Primary DEX (+2.5/mod), Secondary STR (+1.5/mod), cap 100%
            float rawCounterPower = c.baseCounterPower + CalculateCounterPowerBonus(mods.dex, mods.str, cfg);

            // 6. Universal Break Power: Primary STR (+1.5/mod), Secondary DEX (+0.75/mod)
            int univBreakBonus = CalculateUniversalBreakPowerBonus(mods.str, mods.dex, cfg);
            float rawPhysBreak = c.baseBreakPower + eqBreakBonus + univBreakBonus;
            float rawMagBreak = c.baseBreakPower + eqBreakBonus + univBreakBonus;

            return new DerivedStats
            {
                maxHp = EvalBasePct(DerivedStatId.MaxHP, baseHp, cfg.vitMaxHpPerMod * mods.vit, permanentLegacyBonuses.maxHp, 1, 9999),
                maxMp = EvalBasePct(DerivedStatId.MaxMP, baseMp, cfg.intMaxMpPerMod * mods.intel, permanentLegacyBonuses.maxMp, 0, 9999),
                maxShield = EvalBasePct(DerivedStatId.MaxShield, baseShield, shieldBonusPct, 0f, 0, 9999),
                shieldPowerBonus = shieldBonusPct,
                damageReductionBonus = drBonus,
                physicalPower = Eval(DerivedStatId.PhysicalPower, rawPhysPower, 1, 9999),
                rangedPower = Eval(DerivedStatId.RangedPower, rawRangedPower, 1, 9999),
                magicPower = Eval(DerivedStatId.MagicPower, rawMagPower, 1, 9999),
                healingPower = finalHealPower,
                unscaledHealingBase = Math.Max(1, FloorInt(baseHealForWis)),
                healingWisMultiplier = healWisMult,
                supportPower = finalSupportPower,
                supportSkillPower = finalSupportPower,
                buffEffectivenessBonus = buffEffBonus,
                debuffEffectivenessBonus = debuffEffBonus,
                rangedAccuracyBonus = FloorInt(CalculateRangedAccuracyBonus(mods.dex, cfg)),
                criticalChance = Eval(DerivedStatId.CriticalChance, rawCritChance, 0, cfg.maxCritChance),
                criticalDamage = Eval(DerivedStatId.CriticalDamage, rawCritDamage, 100, 300),
                armorPenetration = Eval(DerivedStatId.ArmorPenetration, rawArmorPen, 0, 999),
                magicPenetration = Eval(DerivedStatId.MagicPenetration, rawMagicPen, 0, 999),
                physicalDefense = Eval(DerivedStatId.PhysicalDefense, rawPhysDef, 0, 999),
                magicDefense = Eval(DerivedStatId.MagicDefense, rawMagDef, 0, 999),
                evasion = Eval(DerivedStatId.Evasion, rawEvasion, 0, 75),
                blockPower = Eval(DerivedStatId.BlockPower, rawBlock, 0, cfg.maxBlockPower),
                statusResistance = Eval(DerivedStatId.StatusResistance, rawStatusRes, -85, 85),
                mentalResistance = Eval(DerivedStatId.MentalResistance, rawMentalRes, -85, 85),
                staggerResistance = Eval(DerivedStatId.StaggerResistance, rawStaggerRes, 0, cfg.maxStaggerResistance),
                initiative = Eval(DerivedStatId.Initiative, rawInitiative, 1, 999),
                actionSpeed = Eval(DerivedStatId.ActionSpeed, rawActionSpeed, 1, 999),
                qteTimingBonus = Eval(DerivedStatId.QteTimingBonus, rawQteTiming, -15, 25),
                qteStability = Eval(DerivedStatId.QteStability, rawQteStability, 0, cfg.maxQteStability),
                counterPower = Eval(DerivedStatId.CounterPower, rawCounterPower, 0, cfg.maxCounterPower),
                physicalBreakPower = Eval(DerivedStatId.PhysicalBreakPower, rawPhysBreak, 1, 999),
                magicBreakPower = Eval(DerivedStatId.MagicBreakPower, rawMagBreak, 1, 999),
            };
        }

        // Builds a complete StatBreakdown for tooltips on the Character Status Screen.
        public static StatBreakdown Explain(
            DerivedStatId statId,
            AbilityScoreSheet abilities,
            ClassDef classDef,
            int level = 1,
            IEnumerable<EquipmentDef> equipment = null,
            IEnumerable<StatModifier> modifiers = null,
            Stats permanentLegacyBonuses = default,
            IEnumerable<PassiveDef> passives = null,
            IReadOnlyDictionary<EquipmentSlot, EquipmentDef> equippedSlots = null)
        {
            var cfg = AttributeSystemConfig.Default;
            var def = Database.DerivedStatDefs[statId];
            var formula = Database.Formulas[def.formulaId];
            var c = classDef ?? Database.Classes["knight"];
            var scores = abilities.FinalScores;
            var mods = abilities.AbilityModifiers;
            int lvl = Math.Max(1, level);
            var eqList = equipment?.Where(e => e != null).ToList() ?? new List<EquipmentDef>();
            var allMods = new List<StatModifier>();
            if (modifiers != null) allMods.AddRange(modifiers);
            foreach (var eq in eqList)
                if (eq.modifiers != null) allMods.AddRange(eq.modifiers);

            var derived = Calculate(abilities, c, lvl, eqList, modifiers, permanentLegacyBonuses, passives, equippedSlots);

            int baseVal = 0;
            int abilityContrib = 0;
            int eqContrib = 0;
            int permContrib = 0;

            int CalculateEqPower()
            {
                int total = 0;
                if (equippedSlots != null)
                {
                    foreach (var kvp in equippedSlots)
                    {
                        if (kvp.Value == null) continue;
                        total += kvp.Key == EquipmentSlot.SecondHand ? FloorInt(kvp.Value.weaponPower * 0.5f) : kvp.Value.weaponPower;
                    }
                }
                else
                {
                    foreach (var e in eqList)
                        total += e.slot == EquipmentSlot.SecondHand ? FloorInt(e.weaponPower * 0.5f) : e.weaponPower;
                }
                return total;
            }

            switch (statId)
            {
                case DerivedStatId.MaxHP:
                    baseVal = c.baseHp + (lvl - 1) * c.levelHpGrowth;
                    abilityContrib = FloorInt(baseVal * (1f + cfg.vitMaxHpPerMod * mods.vit)) - baseVal;
                    permContrib = permanentLegacyBonuses.maxHp;
                    break;
                case DerivedStatId.MaxMP:
                    baseVal = c.baseMp + (lvl - 1) * c.levelMpGrowth;
                    abilityContrib = FloorInt(baseVal * (1f + cfg.intMaxMpPerMod * mods.intel)) - baseVal;
                    permContrib = permanentLegacyBonuses.maxMp;
                    break;
                case DerivedStatId.MaxShield:
                    baseVal = c.baseShield;
                    abilityContrib = FloorInt(c.baseShield * (1f + CalculateShieldPowerBonus(mods.wis, mods.cha, cfg))) - c.baseShield;
                    break;
                case DerivedStatId.PhysicalPower:
                    baseVal = c.baseWeaponPower;
                    eqContrib = CalculateEqPower();
                    abilityContrib = FloorInt(scores.str * ((c.weaponScaling + eqList.Sum(e => e.weaponScaling)) * 0.25f));
                    permContrib = permanentLegacyBonuses.atk;
                    break;
                case DerivedStatId.RangedPower:
                    baseVal = c.baseRangedPower;
                    eqContrib = CalculateEqPower();
                    permContrib = permanentLegacyBonuses.atk;
                    break;
                case DerivedStatId.MagicPower:
                    baseVal = c.baseSpellPower;
                    abilityContrib = FloorInt(scores.intel * (c.spellScaling * 0.25f));
                    permContrib = permanentLegacyBonuses.mag;
                    break;
                case DerivedStatId.HealingPower:
                    baseVal = c.baseHealing;
                    abilityContrib = FloorInt(c.baseHealing * (1f + cfg.wisHealingPowerPerMod * mods.wis)) - c.baseHealing;
                    permContrib = permanentLegacyBonuses.mag;
                    break;
                case DerivedStatId.SupportPower:
                    baseVal = c.baseSupportPower;
                    abilityContrib = CalculateSupportSkillPowerBonus(mods.cha, mods.wis, cfg);
                    break;
                case DerivedStatId.CriticalChance:
                    baseVal = c.baseCritChance;
                    abilityContrib = CalculatePhysicalCritChanceBonus(mods.dex, mods.str, cfg);
                    break;
                case DerivedStatId.CriticalDamage:
                    baseVal = c.baseCritDamage;
                    break;
                case DerivedStatId.ArmorPenetration:
                    baseVal = c.baseArmorPen;
                    abilityContrib = CalculateArmorPenetrationBonus(mods.str, mods.dex, cfg);
                    break;
                case DerivedStatId.MagicPenetration:
                    baseVal = c.baseMagicPen;
                    abilityContrib = CalculateMagicPenetrationBonus(mods.intel, mods.wis, cfg);
                    break;
                case DerivedStatId.PhysicalDefense:
                    baseVal = c.basePhysicalDefense;
                    eqContrib = eqList.Sum(e => e.physicalDefense);
                    abilityContrib = CalculatePhysicalDefenseBonus(mods.str, mods.vit, cfg);
                    permContrib = permanentLegacyBonuses.def;
                    break;
                case DerivedStatId.MagicDefense:
                    baseVal = c.baseMagicDefense;
                    eqContrib = eqList.Sum(e => e.magicDefense);
                    abilityContrib = CalculateMagicDefenseBonus(mods.intel, mods.wis, cfg);
                    break;
                case DerivedStatId.Evasion:
                    baseVal = c.baseEvasion;
                    abilityContrib = FloorInt(CalculateEvasionBonus(mods.dex, cfg));
                    break;
                case DerivedStatId.BlockPower:
                    baseVal = c.baseBlockPower;
                    abilityContrib = CalculateBlockPowerBonus(mods.str, mods.vit, cfg);
                    break;
                case DerivedStatId.StatusResistance:
                    baseVal = c.baseStatusResistance;
                    abilityContrib = CalculateStatusResistanceBonus(mods.vit, mods.wis, cfg);
                    break;
                case DerivedStatId.MentalResistance:
                    baseVal = c.baseMentalResistance;
                    abilityContrib = CalculateMentalResistanceBonus(mods.wis, mods.intel, cfg);
                    break;
                case DerivedStatId.StaggerResistance:
                    baseVal = c.baseStaggerResistance;
                    abilityContrib = CalculateStaggerResistanceBonus(mods.vit, mods.str, cfg);
                    break;
                case DerivedStatId.Initiative:
                    baseVal = c.baseInitiative;
                    abilityContrib = CalculateInitiativeBonus(mods.dex, mods.intel, cfg);
                    permContrib = permanentLegacyBonuses.spd;
                    break;
                case DerivedStatId.ActionSpeed:
                    baseVal = c.baseActionSpeed;
                    abilityContrib = CalculateActionSpeedBonus(mods.dex, mods.intel, cfg);
                    break;
                case DerivedStatId.QteTimingBonus:
                    baseVal = c.baseQteTimingBonus;
                    abilityContrib = FloorInt(CalculateQteWindowBonus(mods.dex, cfg));
                    break;
                case DerivedStatId.QteStability:
                    baseVal = c.baseQteStability;
                    abilityContrib = CalculateQteStabilityBonus(mods.dex, mods.wis, cfg);
                    break;
                case DerivedStatId.CounterPower:
                    baseVal = c.baseCounterPower;
                    abilityContrib = CalculateCounterPowerBonus(mods.dex, mods.str, cfg);
                    break;
                case DerivedStatId.PhysicalBreakPower:
                    baseVal = c.baseBreakPower;
                    eqContrib = eqList.Sum(e => e.breakPowerModifier);
                    abilityContrib = CalculateUniversalBreakPowerBonus(mods.str, mods.dex, cfg);
                    break;
                case DerivedStatId.MagicBreakPower:
                    baseVal = c.baseBreakPower;
                    eqContrib = eqList.Sum(e => e.breakPowerModifier);
                    abilityContrib = CalculateUniversalBreakPowerBonus(mods.str, mods.dex, cfg);
                    break;
            }

            var relevantMods = allMods.Where(m => !m.isAbilityModifier && m.derivedStat == statId).ToList();
            int raceBgContrib = FloorInt(relevantMods.Where(m => m.source == ModifierSource.Race || m.source == ModifierSource.Background).Sum(m => m.value));
            eqContrib += FloorInt(relevantMods.Where(m => m.source == ModifierSource.Equipment).Sum(m => m.value));
            permContrib += FloorInt(relevantMods.Where(m => m.source == ModifierSource.Passive || m.source == ModifierSource.Upgrade || m.source == ModifierSource.Relic || m.source == ModifierSource.Talent).Sum(m => m.value));
            int tempContrib = FloorInt(relevantMods.Where(m => m.source == ModifierSource.Buff || m.source == ModifierSource.Debuff).Sum(m => m.value));

            return new StatBreakdown
            {
                statId = statId,
                displayName = def.displayName,
                description = def.description,
                primarySources = string.Join("+", def.primarySources),
                formulaSummary = formula.calculation,
                baseAndClassValue = baseVal,
                abilityModifierContribution = abilityContrib,
                raceAndBackgroundBonus = raceBgContrib,
                equipmentBonus = eqContrib,
                permanentBonus = permContrib,
                temporaryBonus = tempContrib,
                finalValue = derived.Get(statId)
            };
        }

        // Defense mitigation formula from PRD Section 8.8:
        // DamageAfterDefense = RawDamage * (100 / (100 + EffectiveDefense))
        public static float MitigateByDefense(float rawDamage, int defense, int penetration = 0)
        {
            int effectiveDefense = Math.Max(0, defense - Math.Max(0, penetration));
            return rawDamage * (100f / (100f + effectiveDefense));
        }
    }
}
