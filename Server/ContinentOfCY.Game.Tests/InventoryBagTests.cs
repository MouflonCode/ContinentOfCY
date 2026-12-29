using ContinentOfCY.Shared.Inventory;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class InventoryBagTests
{
    [Fact]
    public void SwordUsesATallMuFootprint()
    {
        var sword = Need(ItemId.PlaceholderSword);
        Assert.Equal(1, sword.Width);
        Assert.Equal(3, sword.Height);
        Assert.False(sword.Stackable);
    }

    [Fact]
    public void ArmorUsesAWideMuFootprint()
    {
        var armor = Need(ItemId.PlaceholderArmor);
        Assert.Equal(2, armor.Width);
        Assert.Equal(3, armor.Height);
        Assert.False(armor.Stackable);
    }

    [Fact]
    public void PotionStacksUpTo9999()
    {
        var potion = Need(ItemId.SmallHealingPotion);
        Assert.True(potion.Stackable);
        Assert.Equal(InventoryLimits.MaxStack, potion.MaxStack);
    }

    [Fact]
    public void GearDoesNotStack()
    {
        var bag = new InventoryBag();
        bag.Add(ItemId.PlaceholderSword, 2);
        Assert.Equal(2, bag.Count);
        Assert.False(bag.TryMove(bag[0].InstanceId, bag[1].X, bag[1].Y));
    }

    [Fact]
    public void SamePotionsJoinOneStack()
    {
        var bag = new InventoryBag();
        bag.Add(ItemId.SmallHealingPotion, 50);
        bag.Add(ItemId.SmallHealingPotion, 20);
        Assert.Equal(1, bag.Count);
        Assert.Equal(70, bag[0].Count);
    }

    [Fact]
    public void JewelsKeepTheirOwnStack()
    {
        var bag = StackedPair();
        Assert.Equal(2, bag.Count);
        Assert.Equal(ItemId.JewelOfBless, bag[0].ItemId);
    }

    [Fact]
    public void ArrowsKeepTheirOwnStack()
    {
        var bag = StackedPair();
        Assert.Equal(120, bag[1].Count);
        Assert.Equal(ItemId.Arrows, bag[1].ItemId);
    }

    [Fact]
    public void FullArrowStackOpensANewPile()
    {
        var bag = OverflowArrows();
        Assert.Equal(2, bag.Count);
        Assert.Equal(InventoryLimits.MaxStack, bag[0].Count);
    }

    [Fact]
    public void OverflowArrowsKeepTheRemainder()
    {
        var bag = OverflowArrows();
        Assert.Equal(5, bag[1].Count);
    }

    [Fact]
    public void ArmorOccupiesItsRectangle()
    {
        var bag = ArmorBag();
        var armor = bag[0];
        Assert.Equal(armor.InstanceId, bag.Occupant(1, 2));
        Assert.Equal(0, bag.Occupant(2, 0));
    }

    [Fact]
    public void ArmorCannotHangOffTheGrid()
    {
        var bag = ArmorBag();
        Assert.False(bag.TryMove(bag[0].InstanceId, 7, 0));
    }

    [Fact]
    public void ArmorMovesWhenTheTargetRectangleIsFree()
    {
        var bag = ArmorBag();
        var armor = bag[0];
        Assert.True(bag.CanMove(armor.InstanceId, 6, 5));
        Assert.True(bag.TryMove(armor.InstanceId, 6, 5));
        Assert.Equal(armor.InstanceId, bag.Occupant(7, 7));
    }

    [Fact]
    public void ArmorCannotPreviewABlockedDrop()
    {
        var bag = StarterBag.Create();
        Assert.True(bag.TryGetAt(0, 0, out var sword));
        Assert.False(bag.CanMove(sword.InstanceId, 1, 0));
    }

    [Fact]
    public void DroppingAStackOntoTheSameItemMerges()
    {
        var bag = TwoManaPiles();
        var first = bag[0];
        Assert.True(bag.TryMove(bag[1].InstanceId, first.X, first.Y));
        Assert.Equal(1, bag.Count);
        Assert.Equal(16, first.Count);
    }

    [Fact]
    public void StarterBagPlacesTheSwordOnTheFirstCells()
    {
        var bag = StarterBag.Create();
        Assert.True(bag.TryGetAt(0, 0, out var first));
        Assert.Equal(ItemId.PlaceholderSword, first.ItemId);
        Assert.Equal(first.InstanceId, bag.Occupant(0, 2));
    }

    private static InventoryBag StackedPair()
    {
        var bag = new InventoryBag();
        bag.Add(ItemId.JewelOfBless, 3);
        bag.Add(ItemId.Arrows, 120);
        return bag;
    }

    private static InventoryBag OverflowArrows()
    {
        var bag = new InventoryBag();
        bag.Add(ItemId.Arrows, InventoryLimits.MaxStack);
        bag.Add(ItemId.Arrows, 5);
        return bag;
    }

    private static InventoryBag ArmorBag()
    {
        var bag = new InventoryBag();
        bag.Add(ItemId.PlaceholderArmor, 1);
        return bag;
    }

    private static InventoryBag TwoManaPiles()
    {
        var bag = new InventoryBag();
        bag.TryPlace(ItemId.SmallManaPotion, 10, 0, 0);
        bag.TryPlace(ItemId.SmallManaPotion, 6, 2, 0);
        return bag;
    }

    private static ItemDef Need(int itemId)
    {
        Assert.True(ItemCatalog.TryGet(itemId, out var item));
        return item;
    }
}
