namespace Lab2.Items;

using Lab2.Core;
using Lab2.Behaviors;
public class Armor : BaseItem
{
    public Armor(string name, int defense, int durability) : base(name, ItemType.Armor)
    {
        Value = defense;
        Strategy = new EquipStrategy();
        State = new NormalState(durability);
    }

    public override IItem Clone() => new Armor(Name, Value, 100);
}