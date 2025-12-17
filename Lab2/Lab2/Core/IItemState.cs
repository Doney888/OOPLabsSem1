namespace Lab2.Core;

public interface IItemState
{
    bool CanUse();
    void OnUse(IItem item);
    string GetStateName();
}