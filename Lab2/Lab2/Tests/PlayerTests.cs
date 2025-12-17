namespace Lab2.Tests;

using Xunit;
using Lab2.Core;
using Lab2.Items;
using Lab2.Behaviors;

public class PlayerTests
{
    [Fact]
    public void Attack_WithWeapon_ShouldDealBonusDamage()
    {
        // Arrange
        var player = new Player();
        var sword = new Weapon("Excalibur", 10, 100);
        player.EquippedWeapon = sword;

        // Act
        int damage = player.Attack();

        // Assert: 1 (база) -> 10 (меч)
        Assert.Equal(10, damage);
    }

    [Fact]
    public void TakeDamage_WithArmor_ShouldReduceDamage()
    {
        // Arrange
        var player = new Player(); // 100 HP
        var armor = new Armor("Plate", 5, 100);
        player.EquippedArmor = armor;

        // Act: Бьем на 20 урона
        player.TakeDamage(20);

        // Assert: Урон 20 - 5 (броня) = 15.
        // Здоровье: 100 - 15 = 85.
        Assert.Equal(85, player.Health);
    }

    [Fact]
    public void Weapon_ShouldLoseDurability_OnAttack()
    {
        // Arrange
        var player = new Player();
        var sword = new Weapon("Sword", 10, 100); // 100 прочности
        player.EquippedWeapon = sword;

        // Act
        player.Attack();

        // Assert
        // Нам нужно привести State к NormalState, чтобы проверить прочность
        var state = (NormalState)sword.State!; 
        Assert.Equal(90, state.CurrentDurability); // 100 - 10 = 90
    }
}