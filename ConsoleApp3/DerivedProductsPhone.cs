using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleApp3
{
    public class DerivedProductsPhone : Product
    {
        public string Brand { get; set; }
        public string Storage { get; set; }

        public DerivedProductsPhone(string brand, string storage,string name,decimal _price,int _stock) : base( name,_price, _stock)
        {
            Brand = brand;
            Storage = storage;
        }
    }
}
