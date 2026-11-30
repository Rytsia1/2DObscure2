using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Obscure
{
    public enum AffixCategory
    {
        PrimaryStats,
        SecondaryStats,
        Physical,
        Elemental,
        Defense,
        ElementalResistance,
        StatusResistance
    }

    public enum AffixModifierType
    {
        Flat,
        Percent
    }

    [Serializable]
    public class AffixDef
    {
        public string id;
        public string name;
        public AffixCategory category;
        public AffixModifierType modifierType = AffixModifierType.Flat;
        public bool isAbility;
        public Ability ability;
        public DerivedStatId derivedStat;
        public bool isElementalResistance;
        public ElementType resistanceElement;
        public float baseMinValue;
        public float baseMaxValue;
        public int weight = 10;
        public EquipmentRarity minRarity = EquipmentRarity.Uncommon;
        public EquipmentSlot[] validSlots; // null = any slot
        public string descriptionFormat;   // e.g. "+{0} STR" or "+{0}% Crit Chance"

        public bool IsValidForSlot(EquipmentSlot slot)
        {
            if (validSlots == null || validSlots.Length == 0) return true;
            return validSlots.Contains(slot);
        }
    }

    [Serializable]
    public class GeneratedAffix
    {
        public string affixId;
        public float value;

        public AffixDef Definition => Database.Affixes.TryGetValue(affixId, out var def) ? def : null;

        public GeneratedAffix() { }

        public GeneratedAffix(string affixId, float value)
        {
            this.affixId = affixId;
            this.value = value;
        }

        public StatModifier ToStatModifier(string sourceName = "Affix")
        {
            var def = Definition;
            if (def == null || def.isElementalResistance) return null;

            if (def.isAbility)
            {
                return StatModifier.ForAbility(def.ability, (int)Math.Round(value), ModifierSource.Equipment, sourceName);
            }
            else
            {
                var kind = def.modifierType == AffixModifierType.Percent ? ModifierKind.PercentAdd : ModifierKind.Flat;
                float modVal = def.modifierType == AffixModifierType.Percent ? (value / 100f) : value;
                return StatModifier.ForDerived(def.derivedStat, modVal, kind, ModifierSource.Equipment, sourceName);
            }
        }

        public bool TryGetElementalResistance(out ElementType element, out float fraction)
        {
            var def = Definition;
            if (def != null && def.isElementalResistance && def.resistanceElement.IsValidElement())
            {
                element = def.resistanceElement;
                fraction = value / 100f;
                return true;
            }
            element = ElementType.None;
            fraction = 0f;
            return false;
        }

        public string GetDescription()
        {
            var def = Definition;
            if (def == null) return $"Affix ({affixId}): +{value}";
            string valStr = def.modifierType == AffixModifierType.Percent ? $"{Math.Round(value, 1)}%" : $"{Math.Round(value)}";
            if (!string.IsNullOrEmpty(def.descriptionFormat))
                return string.Format(def.descriptionFormat, valStr);
            return $"+{valStr} {def.name}";
        }
    }

    [Serializable]
    public class SpecialEffectDef
    {
        public string id;
        public string name;
        public string description;
        public EquipmentRarity rarity = EquipmentRarity.Legendary;
        public StatModifier[] statModifiers = Array.Empty<StatModifier>();
        public AbilityScores abilityBonuses;

        // Combat triggers/hooks
        public float burnChance;
        public float freezeBonusDamage;
        public float startBattleHealPercent;
        public int bonusBreakPower;
        public int qteTimingWindowBonus;
    }

    [Serializable]
    public class EquipmentInstance
    {
        public string instanceId;
        public string definitionId;
        public int level = 1;
        public EquipmentRarity rarity = EquipmentRarity.Common;
        public int upgradeLevel = 0;
        public List<GeneratedAffix> affixes = new List<GeneratedAffix>();
        public string specialEffectId;
        public string boundCharacterId;
        public bool isEquipped;

        [System.NonSerialized]
        private EquipmentDef _localDef;

        public EquipmentDef Definition =>
            (!string.IsNullOrEmpty(definitionId) && Database.Equipment.TryGetValue(definitionId, out var def))
                ? def
                : _localDef;

        public SpecialEffectDef SpecialEffect =>
            !string.IsNullOrEmpty(specialEffectId) && Database.SpecialEffects.TryGetValue(specialEffectId, out var se)
                ? se
                : null;

        public bool IsCursed => Definition != null && Definition.IsCursed;
        public string Boon => Definition?.boon;
        public string Curse => Definition?.curse;

        public EquipmentInstance()
        {
            instanceId = Guid.NewGuid().ToString("N");
        }

        public EquipmentInstance(EquipmentDef def, EquipmentRarity rarity = EquipmentRarity.Common, int level = 1)
        {
            instanceId = Guid.NewGuid().ToString("N");
            definitionId = def != null ? def.id : "";
            _localDef = def;
            this.level = Math.Max(1, level);
            this.rarity = rarity;
            this.upgradeLevel = 0;
        }

        // Upgrade increases Base Stats by +5% per upgrade level (+0..+5) per GDD Section 9.2
        public float UpgradeMultiplier => 1f + (upgradeLevel * 0.05f);

        public int EffectiveWeaponPower
        {
            get
            {
                var def = Definition;
                if (def == null) return 0;
                return (int)Math.Round(def.weaponPower * UpgradeMultiplier);
            }
        }

        public int EffectivePhysicalDefense
        {
            get
            {
                var def = Definition;
                if (def == null) return 0;
                return (int)Math.Round(def.physicalDefense * UpgradeMultiplier);
            }
        }

        public int EffectiveMagicDefense
        {
            get
            {
                var def = Definition;
                if (def == null) return 0;
                return (int)Math.Round(def.magicDefense * UpgradeMultiplier);
            }
        }

        public int EffectiveBreakPowerModifier
        {
            get
            {
                var def = Definition;
                if (def == null) return 0;
                int baseVal = (int)Math.Round(def.breakPowerModifier * UpgradeMultiplier);
                if (SpecialEffect != null) baseVal += SpecialEffect.bonusBreakPower;
                return baseVal;
            }
        }

        public AbilityScores EffectiveAbilityBonuses
        {
            get
            {
                var def = Definition;
                var bonuses = def != null ? def.abilityBonuses : AbilityScores.Zero;
                if (upgradeLevel > 0)
                {
                    // Base stat multiplier applies to base ability bonuses
                    bonuses = new AbilityScores(
                        (int)Math.Round(bonuses.str * UpgradeMultiplier),
                        (int)Math.Round(bonuses.dex * UpgradeMultiplier),
                        (int)Math.Round(bonuses.vit * UpgradeMultiplier),
                        (int)Math.Round(bonuses.intel * UpgradeMultiplier),
                        (int)Math.Round(bonuses.wis * UpgradeMultiplier),
                        (int)Math.Round(bonuses.cha * UpgradeMultiplier));
                }

                // Add affix ability bonuses (affixes are NOT scaled by upgrades per GDD Section 9)
                foreach (var af in affixes)
                {
                    var adef = af.Definition;
                    if (adef != null && adef.isAbility)
                    {
                        bonuses = bonuses.Add(adef.ability, (int)Math.Round(af.value));
                    }
                }

                if (SpecialEffect != null && !SpecialEffect.abilityBonuses.IsZero)
                    bonuses = bonuses.Plus(SpecialEffect.abilityBonuses);

                return bonuses;
            }
        }

        public List<StatModifier> GetAllModifiers()
        {
            var list = new List<StatModifier>();
            var def = Definition;
            if (def != null && def.modifiers != null)
            {
                foreach (var m in def.modifiers)
                {
                    if (m.kind == ModifierKind.Flat && !m.isAbilityModifier)
                    {
                        float upgraded = (float)Math.Round(m.value * UpgradeMultiplier);
                        list.Add(StatModifier.ForDerived(m.derivedStat, upgraded, m.kind, ModifierSource.Equipment, def.name));
                    }
                    else
                    {
                        list.Add(m);
                    }
                }
            }

            foreach (var af in affixes)
            {
                var sm = af.ToStatModifier(def != null ? def.name : "Equipment");
                if (sm != null && !sm.isAbilityModifier) list.Add(sm);
            }

            if (SpecialEffect != null && SpecialEffect.statModifiers != null)
            {
                list.AddRange(SpecialEffect.statModifiers);
            }

            return list;
        }

        public List<ElementalResistanceBonus> GetAllElementalResistances()
        {
            var totals = new Dictionary<ElementType, float>();
            void Add(ElementType elem, float delta)
            {
                if (!elem.IsValidElement() || Math.Abs(delta) < 1e-6f) return;
                totals[elem] = totals.TryGetValue(elem, out float cur) ? cur + delta : delta;
            }

            var def = Definition;
            if (def?.elementalResistances != null)
            {
                for (int i = 0; i < def.elementalResistances.Length; i++)
                    Add(def.elementalResistances[i].element, def.elementalResistances[i].amount);
            }
            if (affixes != null)
            {
                for (int i = 0; i < affixes.Count; i++)
                    if (affixes[i] != null && affixes[i].TryGetElementalResistance(out var el, out float frac))
                        Add(el, frac);
            }

            var list = new List<ElementalResistanceBonus>(totals.Count);
            foreach (var el in ElementTypes.All)
                if (totals.TryGetValue(el, out float val) && Math.Abs(val) >= 1e-6f)
                    list.Add(new ElementalResistanceBonus(el, val));
            return list;
        }

        public int CalculateSellValue()
        {
            var def = Definition;
            int baseVal = def != null && def.baseValue > 0 ? def.baseValue : 50;
            float rarityMult = EquipmentRarities.GetSellMultiplier(rarity);
            float levelMult = 1f + Math.Max(0, level - 1) * 0.1f;
            float upgradeMult = 1f + (upgradeLevel * 0.15f);
            return Math.Max(1, (int)Math.Round(baseVal * rarityMult * levelMult * upgradeMult));
        }

        public bool CanUpgrade(out string reason)
        {
            var def = Definition;
            int maxLvl = def != null ? def.maxUpgradeLevel : 5;
            if (upgradeLevel >= maxLvl)
            {
                reason = $"Already at maximum upgrade level (+{maxLvl}).";
                return false;
            }
            reason = null;
            return true;
        }

        public int GetUpgradeCostGold()
        {
            int baseCost = 100 * level;
            return (int)Math.Round(baseCost * (1f + upgradeLevel * 0.5f));
        }

        public int GetUpgradeCostMaterials()
        {
            return 1 + upgradeLevel;
        }

        public bool TryUpgrade(out string error)
        {
            if (!CanUpgrade(out error)) return false;
            upgradeLevel++;
            return true;
        }

        public EquipmentInstanceSaveData ToSaveData(EquipmentSlot? slot = null)
        {
            return new EquipmentInstanceSaveData
            {
                instanceId = instanceId,
                definitionId = definitionId,
                level = level,
                rarity = (int)rarity,
                upgradeLevel = upgradeLevel,
                affixes = affixes != null ? affixes.Select(a => new GeneratedAffixSaveData { affixId = a.affixId, value = a.value }).ToArray() : Array.Empty<GeneratedAffixSaveData>(),
                specialEffectId = specialEffectId,
                boundCharacterId = boundCharacterId,
                isEquipped = isEquipped,
                slot = slot.HasValue ? (int)slot.Value : -1
            };
        }

        public static EquipmentInstance FromSaveData(EquipmentInstanceSaveData data)
        {
            if (data == null) return null;
            var inst = new EquipmentInstance
            {
                instanceId = !string.IsNullOrEmpty(data.instanceId) ? data.instanceId : Guid.NewGuid().ToString("N"),
                definitionId = data.definitionId,
                level = Math.Max(1, data.level),
                rarity = (EquipmentRarity)data.rarity,
                upgradeLevel = Math.Max(0, data.upgradeLevel),
                specialEffectId = data.specialEffectId,
                boundCharacterId = data.boundCharacterId,
                isEquipped = data.isEquipped
            };
            if (data.affixes != null)
            {
                foreach (var a in data.affixes)
                {
                    if (a != null && !string.IsNullOrEmpty(a.affixId))
                        inst.affixes.Add(new GeneratedAffix(a.affixId, a.value));
                }
            }
            return inst;
        }

        // Produces an effective EquipmentDef for full backward compatibility with legacy systems
        public EquipmentDef ToEffectiveDef()
        {
            var def = Definition;
            if (def == null) return null;

            var copy = new EquipmentDef
            {
                id = def.id,
                name = upgradeLevel > 0 ? $"{def.name} +{upgradeLevel}" : def.name,
                description = def.description,
                slot = def.slot,
                equipmentType = def.equipmentType,
                iconPath = def.iconPath,
                weaponType = def.weaponType,
                attackRangeType = def.attackRangeType,
                isUnarmed = def.isUnarmed,
                rarity = rarity,
                requiredProficiency = def.requiredProficiency,
                weaponPower = EffectiveWeaponPower,
                weaponScaling = def.weaponScaling,
                accuracyModifier = def.accuracyModifier,
                breakPowerModifier = EffectiveBreakPowerModifier,
                weaponProperties = def.weaponProperties,
                weaponEffects = def.weaponEffects,
                physicalDefense = EffectivePhysicalDefense,
                magicDefense = EffectiveMagicDefense,
                abilityBonuses = EffectiveAbilityBonuses,
                modifiers = GetAllModifiers().ToArray(),
                elementalResistances = GetAllElementalResistances().ToArray(),
                affinities = def.affinities,
                restrictions = def.restrictions,
                equipmentLevel = level,
                maxUpgradeLevel = def.maxUpgradeLevel,
                baseValue = CalculateSellValue(),
                legendaryEffectId = def.legendaryEffectId,
                mythicEffectId = def.mythicEffectId,
                affixPoolId = def.affixPoolId
            };
            return copy;
        }
    }

    [Serializable]
    public class ConsumableStack
    {
        public string itemId;
        public int count;
        public int maxStack = 99;

        public ItemDef Definition =>
            !string.IsNullOrEmpty(itemId) && Database.Items.TryGetValue(itemId, out var def) ? def : null;

        public ConsumableStack() { }

        public ConsumableStack(string itemId, int count, int maxStack = 99)
        {
            this.itemId = itemId;
            this.count = count;
            this.maxStack = maxStack;
        }
    }

    public enum InventoryCategory
    {
        Equipment,
        Consumables,
        Materials,
        KeyItems
    }

    public enum EquipmentSortMode
    {
        RarityDesc,
        RarityAsc,
        LevelDesc,
        Slot,
        Name,
        SellValueDesc
    }

    [Serializable]
    public class InventoryRuntime
    {
        public const int MaxEquipmentCapacity = 100;

        public readonly List<EquipmentInstance> equipment = new List<EquipmentInstance>();
        public readonly List<ConsumableStack> consumables = new List<ConsumableStack>();
        public readonly Dictionary<string, int> materials = new Dictionary<string, int>();
        public readonly HashSet<string> keyItems = new HashSet<string>();

        public int EquipmentCount => equipment.Count(e => !e.isEquipped);
        public bool IsEquipmentFull => EquipmentCount >= MaxEquipmentCapacity;

        public bool CanAddEquipment => !IsEquipmentFull;

        public bool TryAddEquipment(EquipmentInstance item, out string error)
        {
            if (item == null)
            {
                error = "Item is null.";
                return false;
            }
            if (IsEquipmentFull)
            {
                error = "Inventory is full (100/100 slots).";
                return false;
            }
            item.isEquipped = false;
            equipment.Add(item);
            error = null;
            return true;
        }

        public bool RemoveEquipment(string instanceId)
        {
            int idx = equipment.FindIndex(e => e.instanceId == instanceId);
            if (idx >= 0)
            {
                equipment.RemoveAt(idx);
                return true;
            }
            return false;
        }

        public EquipmentInstance FindEquipment(string instanceId) =>
            equipment.FirstOrDefault(e => e.instanceId == instanceId);

        public bool ContainsInstance(string instanceId) =>
            equipment.Any(e => e.instanceId == instanceId);

        public IEnumerable<EquipmentInstance> GetEquippedEquipment(string characterId = null) =>
            equipment.Where(e => e.isEquipped && (string.IsNullOrEmpty(characterId) || e.boundCharacterId == characterId));

        public IEnumerable<EquipmentInstance> GetUnequippedEquipment() =>
            equipment.Where(e => !e.isEquipped);

        public bool TryDiscardEquipment(string instanceId, out string error)
        {
            var item = FindEquipment(instanceId);
            if (item == null)
            {
                error = "Item not found in inventory.";
                return false;
            }
            if (item.isEquipped)
            {
                error = $"Cannot discard '{item.Definition?.name ?? item.definitionId}' because it is currently equipped by character '{item.boundCharacterId}'. Unequip it first.";
                return false;
            }
            RemoveEquipment(instanceId);
            error = null;
            return true;
        }

        public bool TrySellEquipment(string instanceId, out int goldValue, out string error)
        {
            goldValue = 0;
            var item = FindEquipment(instanceId);
            if (item == null)
            {
                error = "Item not found in inventory.";
                return false;
            }
            if (item.isEquipped)
            {
                error = $"Cannot sell '{item.Definition?.name ?? item.definitionId}' because it is currently equipped by character '{item.boundCharacterId}'. Unequip it first.";
                return false;
            }
            goldValue = item.CalculateSellValue();
            RemoveEquipment(instanceId);
            error = null;
            return true;
        }

        public void AddConsumable(string itemId, int amount = 1)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0) return;
            var existing = consumables.FirstOrDefault(c => c.itemId == itemId && c.count < c.maxStack);
            if (existing != null)
            {
                int space = existing.maxStack - existing.count;
                if (amount <= space)
                {
                    existing.count += amount;
                    return;
                }
                existing.count = existing.maxStack;
                amount -= space;
            }
            consumables.Add(new ConsumableStack(itemId, amount));
        }

        public bool RemoveConsumable(string itemId, int amount = 1)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0) return false;
            var stack = consumables.FirstOrDefault(c => c.itemId == itemId);
            if (stack == null || stack.count < amount) return false;
            stack.count -= amount;
            if (stack.count <= 0) consumables.Remove(stack);
            return true;
        }

        public int GetConsumableCount(string itemId) =>
            consumables.Where(c => c.itemId == itemId).Sum(c => c.count);

        // Bab 9 §5: Talent Respec — Scroll of Emptiness
        public bool UseScrollOfEmptiness(Unit target, out string error)
        {
            if (target == null)
            {
                error = "Target character is null.";
                return false;
            }

            if (!RemoveConsumable("CON_SCROLL_OF_EMPTINESS", 1) && !RemoveConsumable("scroll_of_emptiness", 1))
            {
                error = "No Scroll of Emptiness in inventory.";
                return false;
            }

            TalentSystem.Respec(target);
            error = null;
            return true;
        }

        public void AddMaterial(string materialId, int amount = 1)
        {
            if (string.IsNullOrEmpty(materialId) || amount <= 0) return;
            if (materials.ContainsKey(materialId))
                materials[materialId] += amount;
            else
                materials[materialId] = amount;
        }

        public bool RemoveMaterial(string materialId, int amount = 1)
        {
            if (string.IsNullOrEmpty(materialId) || amount <= 0) return false;
            if (!materials.TryGetValue(materialId, out int current) || current < amount) return false;
            materials[materialId] -= amount;
            if (materials[materialId] <= 0) materials.Remove(materialId);
            return true;
        }

        public int GetMaterialCount(string materialId) =>
            materials.TryGetValue(materialId, out int val) ? val : 0;

        public bool AddKeyItem(string keyItemId)
        {
            if (string.IsNullOrEmpty(keyItemId)) return false;
            return keyItems.Add(keyItemId);
        }

        public bool HasKeyItem(string keyItemId) =>
            !string.IsNullOrEmpty(keyItemId) && keyItems.Contains(keyItemId);

        public IEnumerable<EquipmentInstance> GetFilteredEquipment(
            EquipmentSlot? slotFilter = null,
            EquipmentRarity? rarityFilter = null,
            ClassDef classFilter = null)
        {
            var query = equipment.Where(e => !e.isEquipped);
            if (slotFilter.HasValue)
            {
                query = query.Where(e => e.Definition != null && EquipmentValidator.SlotMatches(e.Definition, slotFilter.Value, classFilter));
            }
            if (rarityFilter.HasValue)
            {
                query = query.Where(e => e.rarity == rarityFilter.Value);
            }
            return query;
        }

        public List<EquipmentInstance> GetSortedEquipment(
            EquipmentSortMode mode,
            EquipmentSlot? slotFilter = null,
            EquipmentRarity? rarityFilter = null,
            ClassDef classFilter = null)
        {
            var list = GetFilteredEquipment(slotFilter, rarityFilter, classFilter).ToList();
            switch (mode)
            {
                case EquipmentSortMode.RarityDesc:
                    list.Sort((a, b) => b.rarity.CompareTo(a.rarity));
                    break;
                case EquipmentSortMode.RarityAsc:
                    list.Sort((a, b) => a.rarity.CompareTo(b.rarity));
                    break;
                case EquipmentSortMode.LevelDesc:
                    list.Sort((a, b) => b.level.CompareTo(a.level));
                    break;
                case EquipmentSortMode.Slot:
                    list.Sort((a, b) => (a.Definition?.slot ?? EquipmentSlot.MainHand).CompareTo(b.Definition?.slot ?? EquipmentSlot.MainHand));
                    break;
                case EquipmentSortMode.Name:
                    list.Sort((a, b) => string.Compare(a.Definition?.name ?? "", b.Definition?.name ?? "", StringComparison.OrdinalIgnoreCase));
                    break;
                case EquipmentSortMode.SellValueDesc:
                    list.Sort((a, b) => b.CalculateSellValue().CompareTo(a.CalculateSellValue()));
                    break;
            }
            return list;
        }

        public InventorySaveData ToSaveData()
        {
            return new InventorySaveData
            {
                equipment = equipment.Select(e => e.ToSaveData()).ToArray(),
                consumables = consumables.Select(c => new ConsumableStackSaveData
                {
                    itemId = c.itemId,
                    count = c.count,
                    maxStack = c.maxStack
                }).ToArray(),
                materials = materials.Select(kv => new MaterialEntrySaveData
                {
                    materialId = kv.Key,
                    count = kv.Value
                }).ToArray(),
                keyItems = keyItems.ToArray()
            };
        }

        public void RestoreFromSave(InventorySaveData data)
        {
            if (data == null) return;
            equipment.Clear();
            if (data.equipment != null)
            {
                foreach (var eqSave in data.equipment)
                {
                    var inst = EquipmentInstance.FromSaveData(eqSave);
                    if (inst != null) equipment.Add(inst);
                }
            }

            consumables.Clear();
            if (data.consumables != null)
            {
                foreach (var cSave in data.consumables)
                {
                    if (cSave != null && !string.IsNullOrEmpty(cSave.itemId))
                        consumables.Add(new ConsumableStack(cSave.itemId, cSave.count, cSave.maxStack > 0 ? cSave.maxStack : 99));
                }
            }

            materials.Clear();
            if (data.materials != null)
            {
                foreach (var mSave in data.materials)
                {
                    if (mSave != null && !string.IsNullOrEmpty(mSave.materialId))
                        materials[mSave.materialId] = mSave.count;
                }
            }

            keyItems.Clear();
            if (data.keyItems != null)
            {
                foreach (var k in data.keyItems)
                {
                    if (!string.IsNullOrEmpty(k)) keyItems.Add(k);
                }
            }
        }
    }

    public static class EquipmentManager
    {
        public static bool EquipFromInventory(Unit unit, EquipmentSlot slot, EquipmentInstance instance, InventoryRuntime inventory, out string error)
        {
            if (unit == null) { error = "Unit is null."; return false; }
            if (instance == null) { error = "Item is null."; return false; }

            if (!EquipmentValidator.SlotMatches(instance.Definition, slot, unit.classDef))
            {
                error = $"{instance.Definition?.name ?? "Item"} cannot be equipped in {EquipmentSlots.DisplayName(slot)}.";
                return false;
            }

            var valErr = EquipmentValidator.Validate(instance.Definition, slot, unit.classDef, unit.race, unit.level, unit.FinalScores, unit.id);
            if (valErr != null)
            {
                error = valErr;
                return false;
            }

            // Exclusive ownership check across characters:
            if (instance.isEquipped && !string.IsNullOrEmpty(instance.boundCharacterId) && instance.boundCharacterId != unit.id)
            {
                error = $"Item '{instance.Definition?.name ?? instance.definitionId}' is already equipped by another character ({instance.boundCharacterId}).";
                return false;
            }

            // Prevent equipping same instance in another slot on the same character:
            if (unit.equippedInstances.Any(kv => kv.Key != slot && kv.Value != null && kv.Value.instanceId == instance.instanceId))
            {
                var otherSlot = unit.equippedInstances.First(kv => kv.Key != slot && kv.Value != null && kv.Value.instanceId == instance.instanceId).Key;
                error = $"Item '{instance.Definition?.name ?? instance.definitionId}' is already equipped in another slot ({EquipmentSlots.DisplayName(otherSlot)}).";
                return false;
            }

            bool hasOld = unit.equippedInstances.TryGetValue(slot, out var oldItem) && oldItem != null;

            if (hasOld && oldItem != null)
            {
                oldItem.isEquipped = false;
                oldItem.boundCharacterId = null;
                if (inventory != null && !inventory.equipment.Contains(oldItem))
                {
                    inventory.equipment.Add(oldItem);
                }
            }

            if (!unit.TryEquip(slot, instance, out error))
            {
                return false;
            }

            if (inventory != null && !inventory.equipment.Contains(instance))
            {
                inventory.equipment.Add(instance);
            }
            return true;
        }

        public static bool UnequipToInventory(Unit unit, EquipmentSlot slot, InventoryRuntime inventory, out string error)
        {
            if (unit == null) { error = "Unit is null."; return false; }
            if (!unit.equippedInstances.TryGetValue(slot, out var current) || current == null)
            {
                if (!unit.equipped.TryGetValue(slot, out var def) || def == null)
                {
                    error = "Slot is empty.";
                    return false;
                }
                current = new EquipmentInstance(def, def.rarity, def.equipmentLevel);
            }

            if (inventory != null && inventory.IsEquipmentFull)
            {
                error = "Cannot unequip: Inventory is full (100/100 slots).";
                return false;
            }

            unit.Unequip(slot);
            if (inventory != null)
            {
                current.isEquipped = false;
                current.boundCharacterId = null;
                if (!inventory.equipment.Contains(current))
                    inventory.equipment.Add(current);
            }
            error = null;
            return true;
        }

        public static bool AutoEquipAccessory(Unit unit, EquipmentInstance instance, InventoryRuntime inventory, out string error)
        {
            if (unit == null) { error = "Unit is null."; return false; }
            if (instance?.Definition == null) { error = "Item is null."; return false; }

            if (instance.Definition.GetEquipmentCategory() != EquipmentType.Accessory &&
                !EquipmentValidator.IsAccessorySlot(instance.Definition.slot))
            {
                error = $"{instance.Definition.name} is not an accessory.";
                return false;
            }

            EquipmentSlot targetSlot;
            bool hasSlot1 = unit.equippedInstances.ContainsKey(EquipmentSlot.Accessory1) || unit.equipped.ContainsKey(EquipmentSlot.Accessory1);
            bool hasSlot2 = unit.equippedInstances.ContainsKey(EquipmentSlot.Accessory2) || unit.equipped.ContainsKey(EquipmentSlot.Accessory2);

            if (!hasSlot1)
            {
                targetSlot = EquipmentSlot.Accessory1;
            }
            else if (!hasSlot2)
            {
                targetSlot = EquipmentSlot.Accessory2;
            }
            else
            {
                targetSlot = EquipmentSlot.Accessory1;
            }

            return EquipFromInventory(unit, targetSlot, instance, inventory, out error);
        }

        public static bool AutoEquipWeapon(Unit unit, EquipmentInstance instance, InventoryRuntime inventory, out string error)
        {
            if (unit == null) { error = "Unit is null."; return false; }
            if (instance?.Definition == null) { error = "Item is null."; return false; }

            var def = instance.Definition;
            bool canMain = EquipmentValidator.SlotMatches(def, EquipmentSlot.MainHand, unit.classDef) &&
                           EquipmentValidator.Validate(def, EquipmentSlot.MainHand, unit.classDef, unit.race, unit.level, unit.FinalScores, unit.id) == null;
            bool canSecond = EquipmentValidator.SlotMatches(def, EquipmentSlot.SecondHand, unit.classDef) &&
                             EquipmentValidator.Validate(def, EquipmentSlot.SecondHand, unit.classDef, unit.race, unit.level, unit.FinalScores, unit.id) == null;

            if (!canMain && !canSecond)
            {
                error = $"{def.name} is not a compatible weapon or off-hand for {unit.name} ({unit.classDef?.name}).";
                return false;
            }

            EquipmentSlot targetSlot;
            bool hasMain = unit.equippedInstances.ContainsKey(EquipmentSlot.MainHand) || unit.equipped.ContainsKey(EquipmentSlot.MainHand);
            bool hasSecond = unit.equippedInstances.ContainsKey(EquipmentSlot.SecondHand) || unit.equipped.ContainsKey(EquipmentSlot.SecondHand);

            if (!hasMain && canMain)
            {
                targetSlot = EquipmentSlot.MainHand;
            }
            else if (!hasSecond && canSecond)
            {
                targetSlot = EquipmentSlot.SecondHand;
            }
            else if (canMain)
            {
                targetSlot = EquipmentSlot.MainHand;
            }
            else
            {
                targetSlot = EquipmentSlot.SecondHand;
            }

            return EquipFromInventory(unit, targetSlot, instance, inventory, out error);
        }

        public static bool QuickEquip(Unit unit, EquipmentInstance instance, InventoryRuntime inventory, out string error)
        {
            if (unit == null) { error = "Unit is null."; return false; }
            if (instance?.Definition == null) { error = "Item is null."; return false; }

            var def = instance.Definition;
            var category = def.GetEquipmentCategory();

            if (category == EquipmentType.Accessory || EquipmentValidator.IsAccessorySlot(def.slot))
            {
                return AutoEquipAccessory(unit, instance, inventory, out error);
            }

            if (category == EquipmentType.Weapon || category == EquipmentType.OffHand || def.slot == EquipmentSlot.MainHand || def.slot == EquipmentSlot.SecondHand)
            {
                return AutoEquipWeapon(unit, instance, inventory, out error);
            }

            return EquipFromInventory(unit, def.slot, instance, inventory, out error);
        }

        public static bool TransferEquipment(Unit fromUnit, EquipmentSlot fromSlot, Unit toUnit, EquipmentSlot toSlot, InventoryRuntime inventory, out string error)
        {
            if (fromUnit == null) { error = "Source unit is null."; return false; }
            if (toUnit == null) { error = "Destination unit is null."; return false; }

            if (!fromUnit.equippedInstances.TryGetValue(fromSlot, out var item) || item == null)
            {
                error = $"No item equipped in {EquipmentSlots.DisplayName(fromSlot)} on {fromUnit.name}.";
                return false;
            }

            var valErr = EquipmentValidator.Validate(item.Definition, toSlot, toUnit.classDef, toUnit.race, toUnit.level, toUnit.FinalScores, toUnit.id);
            if (valErr != null)
            {
                error = $"Cannot transfer to {toUnit.name}: {valErr}";
                return false;
            }

            bool toHasItem = toUnit.equippedInstances.TryGetValue(toSlot, out var destItem) && destItem != null;
            if (toHasItem)
            {
                return SwapEquipmentBetweenUnits(fromUnit, fromSlot, toUnit, toSlot, out error);
            }

            fromUnit.Unequip(fromSlot);
            if (!toUnit.TryEquip(toSlot, item, out error))
            {
                fromUnit.TryEquip(fromSlot, item, out _);
                return false;
            }

            if (inventory != null && !inventory.equipment.Contains(item))
            {
                inventory.equipment.Add(item);
            }

            error = null;
            return true;
        }

        public static bool SwapEquipmentBetweenUnits(
            Unit unitA,
            EquipmentSlot slotA,
            Unit unitB,
            EquipmentSlot slotB,
            out string error)
        {
            if (unitA == null) { error = "Unit A is null."; return false; }
            if (unitB == null) { error = "Unit B is null."; return false; }

            if (unitA == unitB && slotA == slotB)
            {
                error = null;
                return true;
            }

            if (!unitA.equippedInstances.TryGetValue(slotA, out var instA) || instA == null)
            {
                if (unitA.equipped.TryGetValue(slotA, out var defA) && defA != null)
                {
                    instA = new EquipmentInstance(defA, defA.rarity, defA.equipmentLevel) { boundCharacterId = unitA.id, isEquipped = true };
                    unitA.equippedInstances[slotA] = instA;
                }
            }
            if (!unitB.equippedInstances.TryGetValue(slotB, out var instB) || instB == null)
            {
                if (unitB.equipped.TryGetValue(slotB, out var defB) && defB != null)
                {
                    instB = new EquipmentInstance(defB, defB.rarity, defB.equipmentLevel) { boundCharacterId = unitB.id, isEquipped = true };
                    unitB.equippedInstances[slotB] = instB;
                }
            }

            if (instA == null && instB == null)
            {
                error = "Both slots are empty.";
                return false;
            }

            // Validate instA on unitB in slotB
            if (instA != null)
            {
                var valErrA = EquipmentValidator.Validate(instA.Definition, slotB, unitB.classDef, unitB.race, unitB.level, unitB.FinalScores, unitB.id);
                if (valErrA != null)
                {
                    error = $"Cannot equip {instA.Definition.name} to {unitB.name}: {valErrA}";
                    return false;
                }
                if (unitB.equippedInstances.Any(kv => kv.Key != slotB && (unitA != unitB || kv.Key != slotA) && kv.Value != null && kv.Value.instanceId == instA.instanceId))
                {
                    error = $"Item '{instA.Definition.name}' is already equipped in another slot on {unitB.name}.";
                    return false;
                }
            }

            // Validate instB on unitA in slotA
            if (instB != null)
            {
                var valErrB = EquipmentValidator.Validate(instB.Definition, slotA, unitA.classDef, unitA.race, unitA.level, unitA.FinalScores, unitA.id);
                if (valErrB != null)
                {
                    error = $"Cannot equip {instB.Definition.name} to {unitA.name}: {valErrB}";
                    return false;
                }
                if (unitA.equippedInstances.Any(kv => kv.Key != slotA && (unitA != unitB || kv.Key != slotB) && kv.Value != null && kv.Value.instanceId == instB.instanceId))
                {
                    error = $"Item '{instB.Definition.name}' is already equipped in another slot on {unitA.name}.";
                    return false;
                }
            }

            // Perform atomic swap
            unitA.Unequip(slotA);
            unitB.Unequip(slotB);

            if (instA != null)
            {
                unitB.TryEquip(slotB, instA, out _);
            }
            if (instB != null)
            {
                unitA.TryEquip(slotA, instB, out _);
            }

            error = null;
            return true;
        }

        public static int CalculateStatDelta(Unit unit, EquipmentSlot slot, EquipmentInstance candidate, DerivedStatId statId)
        {
            if (unit == null) return 0;
            int currentVal = unit.Derived.Get(statId);

            var candidateDef = candidate != null ? candidate.ToEffectiveDef() : null;
            var simEquipped = new Dictionary<EquipmentSlot, EquipmentDef>(unit.equipped);
            if (candidateDef != null)
            {
                candidateDef.slot = slot;
                simEquipped[slot] = candidateDef;
            }
            else
                simEquipped.Remove(slot);

            var simAbil = AbilityScores.Zero;
            foreach (var eq in simEquipped.Values)
                if (eq != null) simAbil = simAbil.Plus(eq.abilityBonuses);
            foreach (var p in unit.passives)
                if (p != null) simAbil = simAbil.Plus(p.abilityBonuses);

            var tempSheet = new AbilityScoreSheet
            {
                baseScores = unit.BaseScores,
                racialModifiers = unit.RacialModifiers,
                permanentBonuses = unit.PermanentAbilityBonuses,
                equipmentBonuses = simAbil,
                temporaryModifiers = unit.TemporaryAbilityModifiers
            };

            var simDerived = StatCalculator.Calculate(
                tempSheet,
                unit.classDef,
                unit.level,
                simEquipped.Values,
                unit.GatherAllDerivedModifiers(),
                default,
                unit.passives,
                simEquipped);

            return simDerived.Get(statId) - currentVal;
        }

        public static Dictionary<DerivedStatId, int> CalculateAllStatDeltas(Unit unit, EquipmentSlot slot, EquipmentInstance candidate)
        {
            var result = new Dictionary<DerivedStatId, int>();
            if (unit == null) return result;

            var candidateDef = candidate != null ? candidate.ToEffectiveDef() : null;
            var simEquipped = new Dictionary<EquipmentSlot, EquipmentDef>(unit.equipped);
            if (candidateDef != null)
            {
                candidateDef.slot = slot;
                simEquipped[slot] = candidateDef;
            }
            else
                simEquipped.Remove(slot);

            var simAbil = AbilityScores.Zero;
            foreach (var eq in simEquipped.Values)
                if (eq != null) simAbil = simAbil.Plus(eq.abilityBonuses);
            foreach (var p in unit.passives)
                if (p != null) simAbil = simAbil.Plus(p.abilityBonuses);

            var tempSheet = new AbilityScoreSheet
            {
                baseScores = unit.BaseScores,
                racialModifiers = unit.RacialModifiers,
                permanentBonuses = unit.PermanentAbilityBonuses,
                equipmentBonuses = simAbil,
                temporaryModifiers = unit.TemporaryAbilityModifiers
            };

            var simDerived = StatCalculator.Calculate(
                tempSheet,
                unit.classDef,
                unit.level,
                simEquipped.Values,
                unit.GatherAllDerivedModifiers(),
                default,
                unit.passives,
                simEquipped);

            foreach (DerivedStatId statId in Enum.GetValues(typeof(DerivedStatId)))
            {
                result[statId] = simDerived.Get(statId) - unit.Derived.Get(statId);
            }
            return result;
        }

        public static int CalculateAbilityScoreDelta(Unit unit, EquipmentSlot slot, EquipmentInstance candidate, Ability ability)
        {
            if (unit == null) return 0;
            int currentVal = unit.FinalScores[ability];

            var candidateDef = candidate != null ? candidate.ToEffectiveDef() : null;
            var simEquipped = new Dictionary<EquipmentSlot, EquipmentDef>(unit.equipped);
            if (candidateDef != null)
                simEquipped[slot] = candidateDef;
            else
                simEquipped.Remove(slot);

            var simAbil = AbilityScores.Zero;
            foreach (var eq in simEquipped.Values)
                if (eq != null) simAbil = simAbil.Plus(eq.abilityBonuses);
            foreach (var p in unit.passives)
                if (p != null) simAbil = simAbil.Plus(p.abilityBonuses);

            var tempSheet = new AbilityScoreSheet
            {
                baseScores = unit.BaseScores,
                racialModifiers = unit.RacialModifiers,
                permanentBonuses = unit.PermanentAbilityBonuses,
                equipmentBonuses = simAbil,
                temporaryModifiers = unit.TemporaryAbilityModifiers
            };

            return tempSheet.Score(ability) - currentVal;
        }
    }

    public static class EquipmentLootGenerator
    {
        public static EquipmentInstance GenerateLoot(
            int dungeonTier,
            Tier enemyTier = Tier.Normal,
            System.Random rng = null,
            EquipmentSlot? targetSlot = null,
            EquipmentRarity? guaranteedMinRarity = null)
        {
            var rand = rng ?? new System.Random();

            int minLvl = dungeonTier switch
            {
                1 => 1,
                2 => 3,
                3 => 6,
                4 => 9,
                5 => 12,
                _ => 1
            };
            int maxLvl = dungeonTier switch
            {
                1 => 2,
                2 => 5,
                3 => 8,
                4 => 11,
                5 => 15,
                _ => 2
            };
            int level = rand.Next(minLvl, maxLvl + 1);

            var rarity = RollRarity(dungeonTier, enemyTier, rand, guaranteedMinRarity);

            var candidates = Database.Equipment.Values.Where(e => !e.isUnarmed).ToList();
            if (targetSlot.HasValue)
            {
                candidates = candidates.Where(e => EquipmentValidator.SlotMatches(e, targetSlot.Value)).ToList();
            }
            if (candidates.Count == 0) candidates = Database.Equipment.Values.ToList();
            var baseDef = candidates[rand.Next(candidates.Count)];

            return CreateInstance(baseDef, rarity, level, rand);
        }

        public static EquipmentRarity RollRarity(int dungeonTier, Tier enemyTier, System.Random rand, EquipmentRarity? minRarity = null)
        {
            int[] weights = enemyTier switch
            {
                Tier.Boss => new[] { 0, 5, 40, 35, 15, 5 },
                Tier.Elite => new[] { 5, 25, 45, 20, 5, 0 },
                _ => new[] { 50, 35, 12, 3, 0, 0 }
            };

            if (dungeonTier >= 3)
            {
                weights[2] += 5;
                weights[3] += 5;
                if (dungeonTier >= 4) weights[4] += 5;
                if (dungeonTier >= 5) weights[5] += 2;
            }

            int total = weights.Sum();
            int roll = rand.Next(total);
            int accum = 0;
            EquipmentRarity rolled = EquipmentRarity.Common;
            for (int i = 0; i < weights.Length; i++)
            {
                accum += weights[i];
                if (roll < accum)
                {
                    rolled = (EquipmentRarity)i;
                    break;
                }
            }

            if (minRarity.HasValue && rolled < minRarity.Value)
                rolled = minRarity.Value;

            return rolled;
        }

        public static EquipmentInstance CreateInstance(EquipmentDef baseDef, EquipmentRarity rarity, int level, System.Random rand)
        {
            var inst = new EquipmentInstance(baseDef, rarity, level);

            int affixCount = EquipmentRarities.GetAffixCount(rarity);
            if (affixCount > 0)
            {
                var availableAffixes = Database.Affixes.Values
                    .Where(a => a.IsValidForSlot(baseDef.slot) && rarity >= a.minRarity)
                    .ToList();

                var chosen = new HashSet<string>();
                for (int i = 0; i < affixCount && availableAffixes.Count > chosen.Count; i++)
                {
                    var pool = availableAffixes.Where(a => !chosen.Contains(a.id)).ToList();
                    int weightSum = pool.Sum(a => a.weight);
                    int roll = rand.Next(weightSum);
                    int acc = 0;
                    AffixDef selected = pool[0];
                    foreach (var a in pool)
                    {
                        acc += a.weight;
                        if (roll < acc)
                        {
                            selected = a;
                            break;
                        }
                    }
                    chosen.Add(selected.id);

                    float rarityScale = 1f + ((int)rarity * 0.15f);
                    float levelScale = 1f + ((level - 1) * 0.10f);
                    float valRoll = (float)(rand.NextDouble() * (selected.baseMaxValue - selected.baseMinValue) + selected.baseMinValue);
                    float finalVal = (float)Math.Round(valRoll * rarityScale * levelScale);
                    finalVal = Math.Max(selected.baseMinValue, finalVal);

                    inst.affixes.Add(new GeneratedAffix(selected.id, finalVal));
                }
            }

            if (rarity == EquipmentRarity.Legendary)
            {
                if (!string.IsNullOrEmpty(baseDef.legendaryEffectId) && Database.SpecialEffects.ContainsKey(baseDef.legendaryEffectId))
                    inst.specialEffectId = baseDef.legendaryEffectId;
                else
                {
                    var pool = Database.SpecialEffects.Values.Where(s => s.rarity == EquipmentRarity.Legendary).ToList();
                    if (pool.Count > 0) inst.specialEffectId = pool[rand.Next(pool.Count)].id;
                }
            }
            else if (rarity == EquipmentRarity.Mythic)
            {
                if (!string.IsNullOrEmpty(baseDef.mythicEffectId) && Database.SpecialEffects.ContainsKey(baseDef.mythicEffectId))
                    inst.specialEffectId = baseDef.mythicEffectId;
                else
                {
                    var pool = Database.SpecialEffects.Values.Where(s => s.rarity == EquipmentRarity.Mythic).ToList();
                    if (pool.Count > 0) inst.specialEffectId = pool[rand.Next(pool.Count)].id;
                }
            }

            return inst;
        }
    }

    // ---- Save Data Structures (GDD Section 16) ----
    [Serializable]
    public class GeneratedAffixSaveData
    {
        public string affixId;
        public float value;
    }

    [Serializable]
    public class EquipmentInstanceSaveData
    {
        public string instanceId;
        public string definitionId;
        public int level;
        public int rarity;
        public int upgradeLevel;
        public GeneratedAffixSaveData[] affixes;
        public string specialEffectId;
        public string boundCharacterId;
        public bool isEquipped;
        public int slot = -1;
    }

    [Serializable]
    public class ConsumableStackSaveData
    {
        public string itemId;
        public int count;
        public int maxStack;
    }

    [Serializable]
    public class MaterialEntrySaveData
    {
        public string materialId;
        public int count;
    }

    [Serializable]
    public class ShopItemSaveData
    {
        public string shopItemId;
        public EquipmentInstanceSaveData item;
        public int cost;
        public bool isSold;
    }

    [Serializable]
    public class ShopItem
    {
        public string shopItemId;
        public EquipmentInstance item;
        public int cost;
        public bool isSold;

        public ShopItem()
        {
            shopItemId = Guid.NewGuid().ToString("N");
        }

        public ShopItem(EquipmentInstance item, int cost)
        {
            shopItemId = Guid.NewGuid().ToString("N");
            this.item = item;
            this.cost = Math.Max(1, cost);
            this.isSold = false;
        }

        public ShopItemSaveData ToSaveData() => new ShopItemSaveData
        {
            shopItemId = shopItemId,
            item = item?.ToSaveData(),
            cost = cost,
            isSold = isSold
        };

        public static ShopItem FromSaveData(ShopItemSaveData data)
        {
            if (data == null) return null;
            return new ShopItem
            {
                shopItemId = !string.IsNullOrEmpty(data.shopItemId) ? data.shopItemId : Guid.NewGuid().ToString("N"),
                item = EquipmentInstance.FromSaveData(data.item),
                cost = Math.Max(1, data.cost),
                isSold = data.isSold
            };
        }
    }

    [Serializable]
    public class ShopInventory
    {
        public int dungeonTier = 1;
        public List<ShopItem> items = new List<ShopItem>();

        public ShopInventory() { }
        public ShopInventory(int dungeonTier)
        {
            this.dungeonTier = dungeonTier;
        }

        public ShopItem FindItem(string shopItemId) =>
            items.FirstOrDefault(i => i.shopItemId == shopItemId);
    }

    public static class EquipmentShopManager
    {
        public const float DefaultBuyMarkup = 1.6f;

        public static ShopInventory GenerateShop(int dungeonTier, System.Random rng = null, int itemCount = 6)
        {
            var rand = rng ?? new System.Random();
            var shop = new ShopInventory(dungeonTier);
            int count = Math.Max(1, itemCount);

            for (int i = 0; i < count; i++)
            {
                var loot = EquipmentLootGenerator.GenerateLoot(dungeonTier, Tier.Normal, rand);
                int baseVal = loot.CalculateSellValue();
                int buyCost = Math.Max(25, (int)Math.Round(baseVal * DefaultBuyMarkup));
                shop.items.Add(new ShopItem(loot, buyCost));
            }
            return shop;
        }

        public static bool TryBuyEquipment(
            RunState run,
            ShopInventory shop,
            string shopItemId,
            out EquipmentInstance boughtItem,
            out string error,
            bool allowDragonbornDiscount = false)
        {
            boughtItem = null;
            if (run == null) { error = "RunState is null."; return false; }
            if (shop == null) { error = "Shop is null."; return false; }

            var shopItem = shop.FindItem(shopItemId);
            if (shopItem == null)
            {
                error = "Item not found in shop.";
                return false;
            }

            if (shopItem.isSold)
            {
                error = "Item is already sold out.";
                return false;
            }

            int effectiveCost = allowDragonbornDiscount ? run.GetDungeonShopDiscountedPrice(shopItem.cost) : shopItem.cost;
            if (run.Gold < effectiveCost)
            {
                error = $"Not enough spoils. Requires {effectiveCost} spoils, but party only has {run.Gold}.";
                return false;
            }

            if (run.Inventory != null && run.Inventory.IsEquipmentFull)
            {
                error = "Cannot buy: Inventory is full (100/100 slots).";
                return false;
            }

            run.Gold -= effectiveCost;
            if (allowDragonbornDiscount)
                run.TryConsumeDragonbornShopDiscount();
            shopItem.isSold = true;
            boughtItem = shopItem.item;

            if (run.Inventory != null)
            {
                run.Inventory.TryAddEquipment(boughtItem, out _);
            }

            error = null;
            return true;
        }

        public static bool TrySellEquipment(
            RunState run,
            string instanceId,
            out int goldGained,
            out string error)
        {
            goldGained = 0;
            if (run == null) { error = "RunState is null."; return false; }
            if (run.Inventory == null) { error = "Inventory is null."; return false; }

            if (!run.Inventory.TrySellEquipment(instanceId, out goldGained, out error))
            {
                return false;
            }

            run.Gold += goldGained;
            run.Stats.goldEarned += goldGained;
            error = null;
            return true;
        }
    }

    [Serializable]
    public class InventorySaveData
    {
        public EquipmentInstanceSaveData[] equipment;
        public ConsumableStackSaveData[] consumables;
        public MaterialEntrySaveData[] materials;
        public string[] keyItems;
    }
}
