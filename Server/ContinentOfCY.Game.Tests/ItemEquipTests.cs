using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ItemEquipTests
{
    public ItemEquipTests()
    {
        ItemCatalogFixture.EnsureLoaded();
    }

    [Fact]
    public void OneHandedSwordEquipsInTheSwordSlot()
    {
        var bag = BagWith(ItemKey.PlaceholderSword);
        var wear = new EquipmentWear();
        Assert.True(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.MainHand));
        Assert.Equal(ItemKey.PlaceholderSword, wear.Key(EquipmentSlot.MainHand));
        Assert.Equal(0, bag.Count);
    }

    [Fact]
    public void OneHandedSwordCanDualWieldInTheShieldSlot()
    {
        var bag = TwoSwords();
        var wear = new EquipmentWear();
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.PlaceholderSword, 0), EquipmentSlot.MainHand));
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.PlaceholderSword, 0), EquipmentSlot.OffHand));
        Assert.Equal(ItemKey.PlaceholderSword, wear.Key(EquipmentSlot.OffHand));
    }

    [Fact]
    public void ShieldEquipsOnlyInTheShieldSlot()
    {
        var bag = BagWith(ItemKey.PlaceholderShield);
        var wear = new EquipmentWear();
        Assert.False(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.MainHand));
        Assert.True(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.OffHand));
        Assert.Equal(ItemKey.PlaceholderShield, wear.Key(EquipmentSlot.OffHand));
    }

    [Fact]
    public void BowEquipsOnlyInTheSwordSlot()
    {
        var bag = BagWith(ItemKey.TraineeBow);
        var wear = new EquipmentWear();
        Assert.False(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.OffHand));
        Assert.True(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.MainHand));
        Assert.Equal(ItemKey.TraineeBow, wear.Key(EquipmentSlot.MainHand));
    }

    [Fact]
    public void QuiverNeedsABowInTheSwordSlot()
    {
        var bag = BagWith(ItemKey.Quiver);
        var wear = new EquipmentWear();
        Assert.False(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.OffHand));
        bag.Add(ItemKey.TraineeBow, 1);
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.TraineeBow, 0), EquipmentSlot.MainHand));
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.Quiver, 0), EquipmentSlot.OffHand));
        Assert.Equal(ItemKey.Quiver, wear.Key(EquipmentSlot.OffHand));
    }

    [Fact]
    public void QuiverStaysOutOfTheSwordSlot()
    {
        var bag = BagWith(ItemKey.Quiver);
        var wear = new EquipmentWear();
        Assert.False(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.MainHand));
    }

    [Fact]
    public void ClawStaysOutOfTheShieldSlot()
    {
        var bag = BagWith(ItemKey.FistClaw);
        var wear = new EquipmentWear();
        Assert.True(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.MainHand));
        bag.Add(ItemKey.FistClaw, 1);
        Assert.False(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.OffHand));
    }

    [Fact]
    public void TwoHandedWeaponClearsTheShieldSlot()
    {
        var bag = BagWith(ItemKey.PlaceholderShield);
        bag.Add(ItemKey.PlaceholderBow, 1);
        var wear = new EquipmentWear();
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.PlaceholderShield, 0), EquipmentSlot.OffHand));
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.PlaceholderBow, 0), EquipmentSlot.MainHand));
        Assert.False(wear.Has(EquipmentSlot.OffHand));
        Assert.Equal(ItemKey.PlaceholderShield, bag[0].Key);
    }

    [Fact]
    public void UnequipReturnsTheSameInstanceToTheBag()
    {
        var bag = BagWith(ItemKey.PlaceholderSword);
        var wear = new EquipmentWear();
        var id = bag[0].InstanceId;
        Assert.True(ItemEquipMove.TryEquip(bag, wear, id, EquipmentSlot.MainHand));
        Assert.True(ItemEquipMove.TryUnequip(bag, wear, EquipmentSlot.MainHand));
        Assert.True(bag.TryGet(id, out var item));
        Assert.Equal(ItemKey.PlaceholderSword, item.Key);
        Assert.False(wear.Has(EquipmentSlot.MainHand));
    }

    [Fact]
    public void UnequippingABowAlsoReturnsTheQuiver()
    {
        var bag = BagWith(ItemKey.TraineeBow);
        bag.Add(ItemKey.Quiver, 1);
        var wear = new EquipmentWear();
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.TraineeBow, 0), EquipmentSlot.MainHand));
        Assert.True(ItemEquipMove.TryEquip(bag, wear, Id(bag, ItemKey.Quiver, 0), EquipmentSlot.OffHand));
        Assert.True(ItemEquipMove.TryUnequip(bag, wear, EquipmentSlot.MainHand));
        Assert.False(wear.Has(EquipmentSlot.MainHand));
        Assert.False(wear.Has(EquipmentSlot.OffHand));
        Assert.Equal(2, bag.Count);
    }

    [Fact]
    public void BowStanceFollowsTheEquippedBow()
    {
        var bag = BagWith(ItemKey.TraineeBow);
        var wear = new EquipmentWear();
        Assert.True(ItemEquipMove.TryEquip(bag, wear, bag[0].InstanceId, EquipmentSlot.MainHand));
        Assert.Equal(ContinentOfCY.Shared.Combat.WeaponStance.Bow, ItemEquipStance.FromWear(wear));
    }

    private static InventoryBag BagWith(string key)
    {
        var bag = new InventoryBag();
        bag.Add(key, 1);
        return bag;
    }

    private static InventoryBag TwoSwords()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.PlaceholderSword, 1);
        bag.Add(ItemKey.PlaceholderSword, 1);
        return bag;
    }

    private static int Id(InventoryBag bag, string key, int skip)
    {
        var seen = 0;
        for (var i = 0; i < bag.Count; i++)
        {
            if (bag[i].Key != key)
            {
                continue;
            }

            if (seen == skip)
            {
                return bag[i].InstanceId;
            }

            seen++;
        }

        return 0;
    }
}
