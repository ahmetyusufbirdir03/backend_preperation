using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.PaymentService
{
    public class BankTransferPayment : IPaymentMethod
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
