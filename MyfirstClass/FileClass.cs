using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyfirstClass
{
    internal class FileClass
    {

        string name;
        int age;

        public string Name { get; set; }

        public int Age { get; set; }

        public FileClass(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }


    }
}
