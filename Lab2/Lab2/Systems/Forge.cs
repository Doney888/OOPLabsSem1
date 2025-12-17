namespace Lab2.Systems;

using Lab2.Core;
using Lab2.Items;
using Lab2.Behaviors;

public class Forge
{
    public bool UpgradeItem(IItem item)
    {
        if (item.State != null && !item.State.CanUse()) return false;

        if (item is Weapon w)
        {
            w.Value += 10; 
            return true;
        }
        
        if (item is Armor a)
        {
            a.Value += 5;
            return true;
        }

        return false;
    }

    public void RepairItem(IItem item)
    {
        if (item.State is BrokenState)
        {
            item.State = new NormalState(100);
        }
    }
}