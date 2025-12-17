namespace Lab2.Items;

using Lab2.Core;
using Lab2.Behaviors;

public class QuestItem(string name, string desc) : BaseItem(name, ItemType.Quest)
{
    private string _desc = desc;

    public override void Use(Player player)
    {
        new NoActionStrategy().Use(this, player);
    }

    public override string GetDescription() => $"QUEST: {Name} ({_desc})";
    
    public override IItem Clone() => new QuestItem(Name, _desc);
}