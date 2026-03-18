using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Custromer :User
    {
        public decimal Balance
        {
            get { return _balance; }
            set
            {
                if (value > 0)
                {
                    _balance = value;
                }
                else Console.WriteLine("Amount cannot be negative");

            }
        }
        private decimal _balance;
        
    }
}

        