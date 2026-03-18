using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Laptop : Product
    {
        public string RAM { get; set; }
        public string Processor { get; set; }

        public Laptop(string name, decimal _price, int _stock, string ram, string processor)
            : base(name, _price, _stock)
        {
            RAM = ram;
            Processor = processor;
        }
    }
}
