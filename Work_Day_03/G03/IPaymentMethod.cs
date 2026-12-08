using System;
using System.Collections.Generic;
using System.Text;

namespace Day03.G03
{
    public interface IPaymentMethod
    {
        bool Pay(decimal amount);
    }
}
