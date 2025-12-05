using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project_Gambling
{
    public class Reel
    {
        public Symbol ReelItem;
        public Reel()
        {
            ReelItem = RollReel();
        }

        public Symbol RollReel()
        {
            ReelItem = new Symbol();
            return ReelItem;
        }
    }
}
