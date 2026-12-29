using ContinentOfCY.Shared.Inventory;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ItemPowerTests
{
    public ItemPowerTests()
    {
        ItemCatalogFixture.EnsureLoaded();
    }

    [Fact]
    public void NewInstancesDefaultToPlusZero()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.PlaceholderSword, 1);
        Assert.Equal(0, bag[0].ItemLevel);
    }

    [Fact]
    public void ScaledStatsKeepCatalogBaseAtPlusZero()
    {
        var sword = Need(ItemKey.PlaceholderSword);
        Assert.Equal(sword.AttackMin, ItemScaledStats.AttackMin(sword, 0));
        Assert.Equal(sword.AttackMax, ItemScaledStats.AttackMax(sword, 0));
    }

    [Fact]
    public void ScaledStatsRiseAtPlusFifteen()
    {
        var sword = Need(ItemKey.PlaceholderSword);
        Assert.True(ItemScaledStats.AttackMin(sword, 15) > sword.AttackMin);
        Assert.True(ItemScaledStats.AttackMax(sword, 15) > sword.AttackMax);
        var armor = Need(ItemKey.PlaceholderArmor);
        Assert.True(ItemScaledStats.Defense(armor, 15) > armor.Defense);
        var staff = Need(ItemKey.HolyCrossStaff);
        Assert.True(ItemScaledStats.SpellDamage(staff, 15) > staff.SpellDamage);
    }

    [Fact]
    public void DropRollsStayAtMostFourUniqueOptions()
    {
        var rng = new Random(7);
        for (var i = 0; i < 40; i++)
        {
            var roll = ItemOptionRoll.Roll(ItemKey.PlaceholderSword, rng);
            Assert.True(roll.OptionKeys.Length <= 4);
            Assert.Equal(roll.OptionKeys.Length, Distinct(roll.OptionKeys));
        }
    }

    [Fact]
    public void LaterOptionCapIsSeven()
    {
        Assert.True(ItemOptionPools.TryGet("sword", out var pool));
        Assert.Equal(7, pool.MaxOptions);
        Assert.Equal(4, pool.MaxDropOptions);
    }

    [Fact]
    public void SwordAxeAndStaffCarryNamedSkillTags()
    {
        Assert.Equal("slash", Skill("sword"));
        Assert.Equal("hack", Skill("axe"));
        Assert.Equal("power_wave", Skill("staff"));
        AssertRolledSkill(ItemKey.PlaceholderSword, "slash");
        AssertRolledSkill(ItemKey.LongAxe, "hack");
        AssertRolledSkill(ItemKey.HolyCrossStaff, "power_wave");
    }

    [Fact]
    public void UnnamedWeaponTypesOmitSkillTags()
    {
        Assert.Equal(string.Empty, Skill("hammer"));
        Assert.Equal(string.Empty, Skill("scythe"));
        Assert.Equal(string.Empty, Skill("bow"));
        Assert.Equal(string.Empty, Skill("claw"));
        Assert.Equal(string.Empty, Skill("wand"));
        Assert.Equal(string.Empty, Skill("spellbook"));
        Assert.Equal(string.Empty, ItemOptionRoll.Roll(ItemKey.GreatHammer, new Random(2)).Skill);
    }

    [Fact]
    public void OptionBonusesSumDamageHealthAndDefense()
    {
        var item = new BagItem
        {
            Key = ItemKey.PlaceholderSword,
            OptionKeys = new[] { "physical_attack", "max_hp", "defense" }
        };
        var bonus = ItemOptionBonus.Sum(item);
        Assert.Equal(4, bonus.PhysicalAttack);
        Assert.Equal(8, bonus.MaxHp);
        Assert.Equal(2, bonus.Defense);
        Assert.Equal(0, bonus.MagicAttack);
    }

    [Fact]
    public void SuppliesSkipOptionRolls()
    {
        var roll = ItemOptionRoll.Roll(ItemKey.SmallHealingPotion, new Random(3));
        Assert.Empty(roll.OptionKeys);
        Assert.Equal(string.Empty, roll.Skill);
    }

    private static void AssertRolledSkill(string itemKey, string skill)
    {
        var sawSkill = false;
        var sawEmpty = false;
        var rng = new Random(11);
        for (var i = 0; i < 40; i++)
        {
            var rolled = ItemOptionRoll.Roll(itemKey, rng).Skill;
            Assert.True(rolled == skill || rolled == string.Empty);
            sawSkill |= rolled == skill;
            sawEmpty |= rolled == string.Empty;
        }

        Assert.True(sawSkill);
        Assert.True(sawEmpty);
    }

    private static string Skill(string poolKey)
    {
        Assert.True(ItemOptionPools.TryGet(poolKey, out var pool));
        return pool.Skill;
    }

    private static int Distinct(string[] keys)
    {
        return new HashSet<string>(keys).Count;
    }

    private static ItemDef Need(string key)
    {
        Assert.True(ItemCatalog.TryGet(key, out var item));
        return item;
    }
}
