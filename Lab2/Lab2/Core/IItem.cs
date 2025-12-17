namespace Lab2.Core;

public interface IItem
{
    string Name { get; }
    ItemType Type { get; }
    int Value { get; set; }
    
    IUseStrategy? Strategy { get; set; }
    IItemState? State { get; set; }

    
    void Use(Player player);
    string GetDescription();
    IItem Clone();
}