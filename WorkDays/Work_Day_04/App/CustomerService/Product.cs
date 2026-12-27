using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.CustomerService
{
    public class Product
    {
        //variables
        private int id;
        private string name;
        private decimal price;
        private string category;

        //  Getters & Setters
        public int Id
        {
            get { return id; }
            private set
            {
                if(value <= 0)
                {
                    throw new ArgumentOutOfRangeException("Id must be greater than 0!");
                }
                else
                {
                    id = value;
                }
            }
        }
        public string Name 
        {
            get { return name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name Error!");
                }
                else
                {
                    name = value;
                }
            } 
        }
        public decimal Price 
        { 
            get { return price; }
            private set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException("Price can't be negative!");
                }
                else
                {
                    price = value;
                }
            }
        }
        public string Category 
        {
            get { return category; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Category Error!");
                }
                else
                {
                    category = value;
                }
            }
        }

        //Methods & Constructors
        public Product(int id, string name, decimal price, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }

        public void ChangePrice(decimal newPrice)
        {
            Price = newPrice;
        }
    }
}
