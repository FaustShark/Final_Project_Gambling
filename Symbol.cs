using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project_Gambling
{
    public class Symbol
    {
        public List<string> items_list = ["cherry", "bell", "bar", "seven", "lemon", "grapes", "orange"];
        public string item;
        private Random _random_index = new Random();

        public Symbol() { 
            item = items_list[_random_index.Next(0, 7)];
        }
    }
}
