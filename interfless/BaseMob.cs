using interfless;
using System;
using System.Collections.Generic;
using System.Text;

internal class BaseMob : IDamageable
{
    public double Health { get; set; }

    public void GetDamage(double amount)
    {
        if (Health <= 0)
        {
            Console.WriteLine("This mob is already dead!");
            return;
        }

        Health -= amount;

        if (Health <= 0)
        {
            Console.WriteLine("Mob killed!");
            return;
        }
    }
}
