using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project_Gambling
{
    public class Slot_Machine
    {
        public int Num_Reels = 3;
        public List<Reel> Payline;

        public Slot_Machine(int nr)
        {
            Num_Reels = nr;
            Payline = [new Reel(), new Reel(), new Reel()];
        }

        public double Spin(double bet)
        {
            for (int i = 0; i < Num_Reels; i++)
            {
               Payline[i].ReelItem = Payline[i].RollReel();
            }
            return GetScore(bet, Payline);
        }

        public double GetScore(double bet, List<Reel> payline)
        {
           return _calculateScore(bet, payline);
        }

        private double _calculateScore(double bet, List<Reel> payline)
        {
           if (Payline[0].ReelItem.item == Payline[1].ReelItem.item && Payline[1].ReelItem.item == Payline[2].ReelItem.item)
            {
              switch (Payline[0].ReelItem.item)
               {
                  case "cherry":
                      return bet * 10;
                  case "bell":
                      return bet * 10;
                  case "bar":         
                      return bet * 20;
                  case "seven":
                      return bet * 30;
                  case "lemon":
                      return bet * 40;
                  case "grapes":
                      return bet * 60;
                  case "orange":
                      return bet * 100;
               }
            }
            else
            {
                if ((Payline[0].ReelItem.item == Payline[1].ReelItem.item && Payline[0].ReelItem.item == "cherry") || (Payline[1].ReelItem.item == Payline[2].ReelItem.item && Payline[1].ReelItem.item == "cherry") || (Payline[0].ReelItem.item == Payline[2].ReelItem.item && Payline[0].ReelItem.item == "cherry"))
                    return bet * 5;
                else if (Payline[0].ReelItem.item == "cherry" || Payline[1].ReelItem.item == "cherry" || Payline[2].ReelItem.item == "cherry")
                    return bet * 2;
            }
            return 0;
        }

    }
}
