using interfless;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Player
{
    internal class Player : IDamageable
    {
        public double Health { get; private set; }

        public void GetDamage(double amount)
        {
            if (Health <= 0)
            {
                Console.WriteLine("You lost!");
                // Show deathscreen
                // Restart | Quit
            }

            Health -= amount;

            if (Health <= 0)
            {
                Console.WriteLine("You lost!");
                // Show deathscreen
                // Restart | Quit
            }
        }
    }
}