namespace Lab2.Items;

using Lab2.Core;

public abstract class BaseItem(string name, ItemType type) : IItem
{
    public string Name { get; init; } = name;
    public ItemType Type { get; init; } = type;
    public int Value { get; set; } = 0;

    public IUseStrategy? Strategy { get; set; }
    public IItemState? State { get; set; }

    public virtual void Use(Player player)
    {
        if (State != null && !State.CanUse()) return;

        Strategy?.Use(this, player);
    }

    public virtual string GetDescription()
    {
        string stateInfo = State != null ? State.GetStateName() : "";
        return $"{Name} [{Type}] Val:{Value} {stateInfo}";
    }

    public abstract IItem Clone();
}