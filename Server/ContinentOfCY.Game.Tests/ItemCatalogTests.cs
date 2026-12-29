using ContinentOfCY.Shared.Inventory;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ItemCatalogTests
{
    public ItemCatalogTests()
    {
        ItemCatalogFixture.EnsureLoaded();
    }

    [Fact]
    public void ArrowKeyMatchesThePrefabName()
    {
        Assert.Equal(ItemKey.BasicArrow, Need(ItemKey.BasicArrow).Key);
        Assert.Equal("Arrow", Need(ItemKey.BasicArrow).Name);
    }

    [Fact]
    public void WeaponKeysMatchThePrefabNames()
    {
        Assert.Equal(ItemKey.LongAxe, Need(ItemKey.LongAxe).Key);
        Assert.Equal(ItemKey.TraineeBow, Need(ItemKey.TraineeBow).Key);
        Assert.Equal(ItemKey.SilverSword, Need(ItemKey.SilverSword).Key);
    }

    [Fact]
    public void OffhandAndPotionKeysMatchThePrefabNames()
    {
        Assert.Equal(ItemKey.Quiver, Need(ItemKey.Quiver).Key);
        Assert.Equal(ItemKey.HpPotion, Need(ItemKey.HpPotion).Key);
        Assert.Equal(ItemKey.WoodenShield, Need(ItemKey.WoodenShield).Key);
    }

    [Fact]
    public void StaffKeyFindsTheHolyCrossStaff()
    {
        Assert.True(ItemCatalog.TryGet(ItemKey.HolyCrossStaff, out var staff));
        Assert.Equal(ItemKey.HolyCrossStaff, staff.Key);
        Assert.True(staff.TwoHanded);
    }

    [Fact]
    public void AllTwentyFiveItemsLoad()
    {
        Assert.Equal(25, ItemCatalog.Count);
        foreach (var key in AllKeys())
        {
            Assert.True(ItemCatalog.TryGet(key, out _));
        }
    }

    [Fact]
    public void CatalogKeysStayUnique()
    {
        var seen = new HashSet<string>();
        foreach (var key in AllKeys())
        {
            Assert.True(seen.Add(Need(key).Key));
        }
    }

    [Fact]
    public void MissingCatalogFileFails()
    {
        Assert.Throws<ItemCatalogException>(() => ItemCatalog.Load(string.Empty, ItemCatalogFixture.Read("item_option_pools.json")));
    }

    private static ItemDef Need(string key)
    {
        Assert.True(ItemCatalog.TryGet(key, out var item));
        return item;
    }

    internal static string[] AllKeys()
    {
        return new[]
        {
            ItemKey.PlaceholderSword, ItemKey.PlaceholderBow, ItemKey.PlaceholderHelmet,
            ItemKey.PlaceholderArmor, ItemKey.PlaceholderGloves, ItemKey.PlaceholderBoots,
            ItemKey.PlaceholderShield, ItemKey.SmallHealingPotion, ItemKey.SmallManaPotion,
            ItemKey.JewelOfBless, ItemKey.BasicArrow, ItemKey.LongAxe, ItemKey.Quiver,
            ItemKey.WoodenShield, ItemKey.TraineeBow, ItemKey.FistClaw, ItemKey.GreatHammer,
            ItemKey.GreatScythe, ItemKey.TraineeSpellbook, ItemKey.HpPotion, ItemKey.IronShield,
            ItemKey.IronSword, ItemKey.HolyCrossStaff, ItemKey.TraineeWand, ItemKey.SilverSword
        };
    }
}
