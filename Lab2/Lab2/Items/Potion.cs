namespace Lab2.Items;

using Lab2.Core;
using Lab2.Behaviors;

public class Potion : BaseItem
{
    public Potion(string name, int heal) : base(name, ItemType.Potion)
    {
        Value = heal;
        Strategy = new ConsumeStrategy();
        State = new OneTimeState();
    }

    public override IItem Clone() => new Potion(Name, Value);
}