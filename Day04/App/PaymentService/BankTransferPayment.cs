using System;
using System.Collections.Generic;
using System.Text;

namespace Day03.G03 
{
    internal class BankTransferPayment : IPaymentMethod
    {
        public bool Pay(decimal amount)
        {
            if (amount <= 0 )
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
