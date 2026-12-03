using Day04.OrderService;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.App
{
    public static class OrderSummaryFormatter
    {
        public static string Format(Order order)
        {
            if(order is null)
            {
                throw new ArgumentNullException(nameof(order),"No Order!");
            }
            string formattedMessage = "Order ID: " + order.Id + "\n"
                + "ItemCount: " + order.ItemCount + "\n" 
                + "Total: " + order.Total;

            return formattedMessage;
        }
    }
}
