using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Product
    {
        public string Name { get; set; }
        private decimal _price;
        private int _stock;


        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price must be greater than 0");
                    return;
                }

                _price = value;
            }
        }

        public int Stock
        {
            get => _stock;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Stock cannot be negative");
                    return;
                }

                _stock = value;
            }
        }

        public Product(string name,decimal _price,int _stock)
        {
            Name = name;
            Price = _price;
            Stock = _stock;
        }
    }
}
