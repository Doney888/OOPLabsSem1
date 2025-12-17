namespace Lab2.Items;

using  Lab2.Core;
using Lab2.Behaviors;

public class Weapon : BaseItem
{
    public Weapon(string name, int damage, int durability) : base(name, ItemType.Weapon)
    {
        Value = damage;
        Strategy = new EquipStrategy();
        State = new NormalState(durability);
    }
    
    private Weapon(string name) : base(name, ItemType.Weapon) { }

    public override IItem Clone() => new Weapon(Name, Value, 100);
}