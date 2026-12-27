using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.PaymentService
{
    public interface IPaymentMethod
    {
        bool Pay(decimal amount);
    }
}
