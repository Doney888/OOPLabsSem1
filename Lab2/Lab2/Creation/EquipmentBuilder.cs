namespace Lab2.Creation;

using System;
using Lab2.Core;
using Lab2.Items;

public class EquipmentBuilder
{
    private string _name = "Unknown";
    private int _value = 1;
    private int _durability = 100;
    private ItemType _targetType = ItemType.Weapon;

    public EquipmentBuilder CreateWeapon()
    {
        _targetType = ItemType.Weapon;
        return this;
    }

    public EquipmentBuilder CreateArmor()
    {
        _targetType = ItemType.Armor;
        return this;
    }

    public EquipmentBuilder Named(string name)
    {
        _name = name;
        return this;
    }

    public EquipmentBuilder WithStats(int value, int durability)
    {
        _value = value;
        _durability = durability;
        return this;
    }

    public IItem Build()
    {
        if (_targetType == ItemType.Weapon)
        {
            return new Weapon(_name, _value, _durability);
        }
        
        if (_targetType == ItemType.Armor)
        {
            return new Armor(_name, _value, _durability);
        }

        throw new InvalidOperationException("Type not selected");
    }
}