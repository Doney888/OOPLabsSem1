namespace Lab2.Tests;

using Xunit;
using Lab2.Creation;
using Lab2.Items;
using Lab2.Core;

public class CreationTests
{
    [Fact]
    public void Builder_ShouldCreateCorrectWeapon()
    {
        // Arrange
        var builder = new EquipmentBuilder();

        // Act
        IItem item = builder
            .CreateWeapon()
            .Named("Fire Sword")
            .WithStats(50, 200)
            .Build();

        // Assert
        Assert.IsType<Weapon>(item);
        Assert.Equal("Fire Sword", item.Name);
        Assert.Equal(50, item.Value);
    }

    [Fact]
    public void Factory_Warrior_ShouldCreateWeaponAndArmor()
    {
        // Arrange
        IClassKitFactory factory = new WarriorFactory();

        // Act
        var weapon = factory.CreateWeapon();
        var armor = factory.CreateArmor();

        // Assert
        Assert.Equal(ItemType.Weapon, weapon.Type);
        Assert.Equal(ItemType.Armor, armor.Type);
        Assert.Equal("Battle Axe", weapon.Name); // Проверяем дефолтное имя из фабрики
    }
}