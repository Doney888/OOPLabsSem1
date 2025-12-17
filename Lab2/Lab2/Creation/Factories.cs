namespace Lab2.Creation;

using Lab2.Core;
using Lab2.Items;

public interface IClassKitFactory
{
    IItem CreateWeapon();
    IItem CreateArmor();
    IItem CreatePotion();
}

public class WarriorFactory : IClassKitFactory
{
    public IItem CreateWeapon() => new Weapon("Battle Axe", 50, 150);
    public IItem CreateArmor() => new Armor("Steel Plate", 40, 200);
    public IItem CreatePotion() => new Potion("Small Heal", 20);
}

public class MageFactory : IClassKitFactory
{
    public IItem CreateWeapon() => new Weapon("Magic Staff", 20, 50);
    public IItem CreateArmor() => new Armor("Mage Robe", 5, 40);
    public IItem CreatePotion() => new Potion("Big Mana", 50);
}