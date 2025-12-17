namespace Lab2.Tests;

using Xunit; // Главная библиотека для тестов
using Lab2.Core;
using Lab2.Items;
using Lab2.Systems;

public class InventoryTests
{
    [Fact]
    public void AddItem_ShouldIncreaseCount()
    {
        // Arrange (Подготовка)
        var inventory = new Inventory();
        var sword = new Weapon("Sword", 10, 100);

        // Act (Действие)
        inventory.Add(sword);

        // Assert (Проверка)
        Assert.Equal(1, inventory.Count);
        Assert.Equal(sword, inventory.GetItem(0));
    }

    [Fact]
    public void UsePotion_ShouldRemoveItFromInventory()
    {
        // Arrange
        var player = new Player();
        // Снижаем здоровье, чтобы зелье сработало наглядно
        player.TakeDamage(50); 
        
        var inventory = new Inventory();
        var potion = new Potion("Health", 20);
        inventory.Add(potion);

        // Act: Используем предмет под индексом 0
        inventory.UseItem(0, player);

        // Assert
        // Зелье должно исчезнуть, так как оно одноразовое
        Assert.Equal(0, inventory.Count); 
        // Здоровье должно вырасти (100 - 50 + 20 = 70)
        Assert.Equal(70, player.Health);
    }
}