using System;
using System.Collections.Generic;
using System.Text;

namespace Day03.G01
{
    public class Customer
    {
        //variables
        private int id;
        private string name;

        //Getters & Setters
        public int Id 
        { 
            get { return id; }
            private set
            {
                if(value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value) ,"Customer Id must be greater than 0!");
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
                    throw new ArgumentNullException("Customer name must be filled!");
                }
                else
                {
                    name = value;
                }
            }
        }

        //Methods & Constructors
        public Customer(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
