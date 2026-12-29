using ContinentOfCY.Shared.Inventory;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class InventoryBagTests
{
    public InventoryBagTests()
    {
        ItemCatalogFixture.EnsureLoaded();
    }

    [Fact]
    public void SwordUsesATallMuFootprint()
    {
        var sword = Need(ItemKey.PlaceholderSword);
        Assert.Equal(1, sword.Width);
        Assert.Equal(3, sword.Height);
        Assert.False(sword.Stackable);
    }

    [Fact]
    public void ArmorUsesAWideMuFootprint()
    {
        var armor = Need(ItemKey.PlaceholderArmor);
        Assert.Equal(2, armor.Width);
        Assert.Equal(3, armor.Height);
        Assert.False(armor.Stackable);
    }

    [Fact]
    public void PotionStacksUpTo9999()
    {
        var potion = Need(ItemKey.SmallHealingPotion);
        Assert.True(potion.Stackable);
        Assert.Equal(InventoryLimits.MaxStack, potion.MaxStack);
    }

    [Fact]
    public void GearDoesNotStack()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.PlaceholderSword, 2);
        Assert.Equal(2, bag.Count);
        Assert.False(bag.TryMove(bag[0].InstanceId, bag[1].X, bag[1].Y));
    }

    [Fact]
    public void SamePotionsJoinOneStack()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.SmallHealingPotion, 50);
        bag.Add(ItemKey.SmallHealingPotion, 20);
        Assert.Equal(1, bag.Count);
        Assert.Equal(70, bag[0].Count);
    }

    [Fact]
    public void JewelsKeepTheirOwnStack()
    {
        var bag = StackedPair();
        Assert.Equal(2, bag.Count);
        Assert.Equal(ItemKey.JewelOfBless, bag[0].Key);
    }

    [Fact]
    public void ArrowsKeepTheirOwnStack()
    {
        var bag = StackedPair();
        Assert.Equal(120, bag[1].Count);
        Assert.Equal(ItemKey.BasicArrow, bag[1].Key);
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
    public void StarterBagPlacesTheIronSwordOnTheFirstCells()
    {
        var bag = StarterBag.Create();
        Assert.True(bag.TryGetAt(0, 0, out var first));
        Assert.Equal(ItemKey.IronSword, first.Key);
        Assert.Equal(first.InstanceId, bag.Occupant(1, 2));
    }

    [Fact]
    public void StarterBagHoldsTheNamedEquipItems()
    {
        var bag = StarterBag.Create();
        Assert.True(HasKey(bag, ItemKey.BasicArrow));
        Assert.True(HasKey(bag, ItemKey.Quiver));
        Assert.True(HasKey(bag, ItemKey.IronSword));
        Assert.True(HasKey(bag, ItemKey.SilverSword));
        Assert.True(HasKey(bag, ItemKey.WoodenShield));
        Assert.True(HasKey(bag, ItemKey.TraineeBow));
    }

    [Fact]
    public void StarterBagItemsStayPlusZeroWithNoOptions()
    {
        var bag = StarterBag.Create();
        Assert.Equal(0, bag[0].ItemLevel);
        Assert.Empty(bag[0].OptionKeys);
        Assert.Equal(string.Empty, bag[0].Skill);
    }

    [Fact]
    public void StackMergeNeedsMatchingInstanceOptions()
    {
        var bag = new InventoryBag();
        Assert.True(bag.TryPlace(Potion(0, Array.Empty<string>(), 0, 0)));
        Assert.True(bag.TryPlace(Potion(1, Array.Empty<string>(), 2, 0)));
        Assert.False(bag.TryMove(bag[1].InstanceId, 0, 0));
        Assert.Equal(2, bag.Count);
    }

    private static BagItem Potion(int itemLevel, string[] options, int x, int y)
    {
        return new BagItem
        {
            Key = ItemKey.SmallHealingPotion,
            Count = 4,
            X = x,
            Y = y,
            ItemLevel = itemLevel,
            OptionKeys = options
        };
    }

    private static InventoryBag StackedPair()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.JewelOfBless, 3);
        bag.Add(ItemKey.BasicArrow, 120);
        return bag;
    }

    private static InventoryBag OverflowArrows()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.BasicArrow, InventoryLimits.MaxStack);
        bag.Add(ItemKey.BasicArrow, 5);
        return bag;
    }

    private static InventoryBag ArmorBag()
    {
        var bag = new InventoryBag();
        bag.Add(ItemKey.PlaceholderArmor, 1);
        return bag;
    }

    private static InventoryBag TwoManaPiles()
    {
        var bag = new InventoryBag();
        bag.TryPlace(ItemKey.SmallManaPotion, 10, 0, 0);
        bag.TryPlace(ItemKey.SmallManaPotion, 6, 2, 0);
        return bag;
    }

    private static bool HasKey(InventoryBag bag, string key)
    {
        for (var i = 0; i < bag.Count; i++)
        {
            if (bag[i].Key == key)
            {
                return true;
            }
        }

        return false;
    }

    private static ItemDef Need(string key)
    {
        Assert.True(ItemCatalog.TryGet(key, out var item));
        return item;
    }
}
