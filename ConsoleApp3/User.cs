using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class User
    {
        public string Name { get; set; }
        
            public string Email
            {
                get;
                set
                {
                    if (value == "")
                    {   
                        Console.WriteLine("Email cannot be empty");
                    }
                    else
                        field = value;
                }
            }
    }
}

