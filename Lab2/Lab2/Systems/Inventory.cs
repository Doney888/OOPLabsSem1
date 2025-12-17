namespace Lab2.Systems;

using System.Collections.Generic;
using Lab2.Core;
using Lab2.Behaviors;

public class Inventory
{
    private readonly List<IItem> _items = new ();

    public int Count => _items.Count;

    public void Add(IItem item) => _items.Add(item);

    public void Remove(int index)
    {
        if (index >= 0 && index < _items.Count)
            _items.RemoveAt(index);
    }

    public void UseItem(int index, Player player)
    {
        if (index < 0 || index >= _items.Count) return;

        var item = _items[index];
        
        item.Use(player);

        if (item.Type == ItemType.Potion && 
            item.State is OneTimeState state && 
            !state.CanUse())
        {
            _items.RemoveAt(index);
        }
    }

    public IItem GetItem(int index) => _items[index];
    public List<IItem> GetAllItems() => _items;
}