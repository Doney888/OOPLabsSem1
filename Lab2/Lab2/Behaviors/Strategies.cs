namespace Lab2.Behaviors;

using Lab2.Core;

public class EquipStrategy : IUseStrategy
{
    public void Use(IItem item, Player player)
    {
        if (item.Type == ItemType.Weapon)
        {
            player.EquippedWeapon = item;
        }
        else if (item.Type == ItemType.Armor)
        {
            player.EquippedArmor = item;
        }
    }
}

public class ConsumeStrategy : IUseStrategy
{
    public void Use(IItem item, Player player)
    {
        player.Heal(item.Value);
        item.State?.OnUse(item);
    }
}

public class NoActionStrategy : IUseStrategy
{
    public void Use(IItem item, Player player) { }
}