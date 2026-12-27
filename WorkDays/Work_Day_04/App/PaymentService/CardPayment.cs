using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.PaymentService
{
    public class CardPayment : IPaymentMethod
    {
        public bool Pay(decimal amount) // =>amount  > 0 && amount <= 1000;
        {
            if( amount <= 0 )
            {
                return false;
            }
            else if (amount > 1000)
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
