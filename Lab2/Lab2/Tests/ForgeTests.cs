namespace Lab2.Tests;

using Xunit;
using Lab2.Systems;
using Lab2.Items;
using Lab2.Behaviors;

public class ForgeTests
{
    [Fact]
    public void Upgrade_ShouldIncreaseStats()
    {
        // Arrange
        var forge = new Forge();
        var sword = new Weapon("Sword", 10, 100);

        // Act
        bool success = forge.UpgradeItem(sword);

        // Assert
        Assert.True(success);
        Assert.Equal(20, sword.Value); // 10 + 10 = 20
    }

    [Fact]
    public void Repair_ShouldFixBrokenItem()
    {
        // Arrange
        var forge = new Forge();
        var sword = new Weapon("Sword", 10, 0);
        sword.State = new BrokenState(); // Ломаем

        // Act
        forge.RepairItem(sword);

        // Assert
        Assert.IsType<NormalState>(sword.State); // Должен стать нормальным
        Assert.True(sword.State.CanUse());
    }
}