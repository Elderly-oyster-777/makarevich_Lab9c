using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClass
{
    public class Person2
    {
        string name;

        public Person2(string name)
        {
            this.name = name;
        }

        public void Print() => System.Console.WriteLine($"Имя: {name}");
    }
}
