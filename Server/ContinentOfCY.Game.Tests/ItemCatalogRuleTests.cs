using ContinentOfCY.Shared.Inventory;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ItemCatalogRuleTests
{
    public ItemCatalogRuleTests()
    {
        ItemCatalogFixture.EnsureLoaded();
    }

    [Fact]
    public void ArrowStacksAndStoresInAQuiver()
    {
        var arrow = Need(ItemKey.BasicArrow);
        Assert.True(arrow.Stackable);
        Assert.True(arrow.StoresInQuiver);
        Assert.Equal(InventoryLimits.MaxStack, arrow.MaxStack);
    }

    [Fact]
    public void ArrowIsRangerOnly()
    {
        var arrow = Need(ItemKey.BasicArrow);
        Assert.True(ItemClass.Allows(arrow.Classes, ItemClass.Ranger));
        Assert.False(ItemClass.Allows(arrow.Classes, ItemClass.Knight));
    }

    [Fact]
    public void QuiverNeedsABowAndHoldsAFullStack()
    {
        var quiver = Need(ItemKey.Quiver);
        Assert.True(quiver.NeedsEquippedBow);
        Assert.Equal(ItemHands.One, quiver.Hands);
        Assert.Equal(InventoryLimits.MaxStack, quiver.HoldCount);
    }

    [Fact]
    public void TraineeBowPairsWithAQuiver()
    {
        var bow = Need(ItemKey.TraineeBow);
        Assert.Equal(ItemHands.One, bow.Hands);
        Assert.True(bow.PairsWithQuiver);
        Assert.True(ItemClass.Allows(bow.Classes, ItemClass.Ranger));
    }

    [Fact]
    public void LongAxeIsTwoHandedKnightBladeGear()
    {
        var axe = Need(ItemKey.LongAxe);
        Assert.True(axe.TwoHanded);
        Assert.True(ItemClass.Allows(axe.Classes, ItemClass.Knight));
        Assert.True(ItemClass.Allows(axe.Classes, ItemClass.MageBlade));
    }

    [Fact]
    public void LongAxeStaysOffWizardAndRanger()
    {
        var axe = Need(ItemKey.LongAxe);
        Assert.False(ItemClass.Allows(axe.Classes, ItemClass.Wizard));
        Assert.False(ItemClass.Allows(axe.Classes, ItemClass.Ranger));
    }

    [Fact]
    public void OpenGearIsAllowedForEveryClass()
    {
        Assert.Equal(ItemClass.All, Need(ItemKey.WoodenShield).Classes);
        Assert.Equal(ItemClass.All, Need(ItemKey.FistClaw).Classes);
        Assert.True(Need(ItemKey.HpPotion).Stackable);
    }

    [Fact]
    public void MagicWeaponsStayOnTheMagicClasses()
    {
        Assert.Equal(ItemClass.MagicUsers, Need(ItemKey.TraineeSpellbook).Classes);
        Assert.Equal(ItemClass.MagicUsers, Need(ItemKey.TraineeWand).Classes);
        Assert.True(Need(ItemKey.HolyCrossStaff).TwoHanded);
    }

    private static ItemDef Need(string key)
    {
        Assert.True(ItemCatalog.TryGet(key, out var item));
        return item;
    }
}
