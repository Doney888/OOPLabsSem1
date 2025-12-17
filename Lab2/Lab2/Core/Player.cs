namespace Lab2.Core;

using Lab2.Systems;

public class Player
{
    public int Health { get; private set; } = 100;
    public int MaxHealth { get; private set; } = 100;

    public IItem? EquippedWeapon { get; set; }
    public IItem? EquippedArmor { get; set; }

    public Inventory Backpack { get; } = new Inventory();

    public void Heal(int amount)
    {
        Health += amount;
        if (Health > MaxHealth) Health = MaxHealth;
    }
    
    public void IncreaseMaxHealth(int amount)
    {
        if (amount > 0)
        {
            MaxHealth += amount;
            Health += amount; 
        }
    }

    public int Attack()
    {
        int damage = 1; 

        if (EquippedWeapon != null && EquippedWeapon.State.CanUse())
        {
            damage = EquippedWeapon.Value;
            EquippedWeapon.State.OnUse(EquippedWeapon);
        }

        return damage;
    }

    public void TakeDamage(int damage)
    {
        if (EquippedArmor != null && EquippedArmor.State.CanUse())
        {
            damage -= EquippedArmor.Value;
            if (damage < 0) damage = 0;
            
            EquippedArmor.State.OnUse(EquippedArmor);
        }

        Health -= damage;
        if (Health < 0) Health = 0;
    }
}