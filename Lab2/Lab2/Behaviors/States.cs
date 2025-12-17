namespace Lab2.Behaviors;

using Lab2.Core;

public class NormalState(int maxDurability) : IItemState
{
    public int CurrentDurability { get; private set; } = maxDurability;

    public bool CanUse() => CurrentDurability > 0;

    public void OnUse(IItem item)
    {
        CurrentDurability -= 10;
        
        if (CurrentDurability <= 0)
        {
            CurrentDurability = 0;
            item.State = new BrokenState();
        }
    }

    public string GetStateName() => $"Прочность: {CurrentDurability}";
}

public class BrokenState : IItemState
{
    public bool CanUse() => false;
    
    public void OnUse(IItem item) { }
    
    public string GetStateName() => "Сломано";
}

public class OneTimeState : IItemState
{
    public bool IsUsed { get; private set; } = false;

    public bool CanUse() => !IsUsed;

    public void OnUse(IItem item)
    {
        IsUsed = true;
    }

    public string GetStateName() => IsUsed ? "Пусто" : "Полное";
}