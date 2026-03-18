using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Order
    {
        public string Customer { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Product.Price * Quantity;

        public Order(string customer, Product product, int quantity)
        {
            if (product.Stock < quantity)
            {
                Console.WriteLine("Not enough stock");
                return;
            }
            if (quantity <= 0)
            {
                Console.WriteLine("Error: The amount must be greater than 0");
                return;
            }
            Customer = customer;
            Product = product;
            Quantity = quantity;
            Product.Stock -= quantity; 
        }
    }
}
