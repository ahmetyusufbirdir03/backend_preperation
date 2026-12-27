using System;
using System.Collections.Generic;
using System.Text;

namespace Day03
{
    internal class Account
    {
        public string Owner { get; }
        public decimal Balance { get; private set; }
        public Account(string owner) { Owner = owner; } // Constructor
        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
        }
    }
}
