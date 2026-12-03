using Day04.PaymentService;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.App.PaymentService
{
    public class GiftCardPayment : IPaymentMethod
    {
        public bool Pay(decimal amount)
        {
            if (0<= amount && amount <= 750m)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
