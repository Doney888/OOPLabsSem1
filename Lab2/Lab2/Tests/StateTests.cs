namespace Lab2.Tests;

using Xunit;
using Lab2.Items;
using Lab2.Behaviors;
using Lab2.Core;

public class StateTests
{
    [Fact]
    public void Item_ShouldBreak_WhenDurabilityReachesZero()
    {
        // Arrange
        // Создаем меч с прочностью 10 (на 1 удар)
        var sword = new Weapon("Weak Sword", 5, 10);
        var player = new Player();
        player.EquippedWeapon = sword;

        // Act
        player.Attack(); // Прочность 10 -> 0. Должен сломаться.

        // Assert
        Assert.IsType<BrokenState>(sword.State); // Проверяем, что класс состояния изменился
        Assert.False(sword.State.CanUse());
    }

    [Fact]
    public void BrokenItem_ShouldNotGiveBonus()
    {
        // Arrange
        var sword = new Weapon("Broken Sword", 10, 0); // Сразу 0 прочности
        // Принудительно ставим сломанное состояние (симуляция)
        sword.State = new BrokenState(); 
        
        var player = new Player();
        player.EquippedWeapon = sword;

        // Act
        int damage = player.Attack();

        // Assert
        // Урон должен быть 1 (кулак), бонус меча (10) не учитывается
        Assert.Equal(1, damage);
    }
}