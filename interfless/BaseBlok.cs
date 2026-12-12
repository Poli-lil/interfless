using interfless;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Blocks
{
    internal class BaseBlock : IDamageable
    {
        private double _maxHealth = 10;
        public double Health { get; private set; }

        public void GetDamage(double amount)
        {
            if (Health <= 0)
            {
                Console.WriteLine("Block alredy broken!");
            }

            Health -= amount;

            Console.WriteLine("Keep hitting this block to brake it!");

            Thread.Sleep(100);

            Health += _maxHealth;
        }
    }
}
