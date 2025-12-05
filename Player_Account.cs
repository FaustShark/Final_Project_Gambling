using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project_Gambling
{
    public class Player_Account : Account
    {
        public string AccountType = "Player";

        public Player_Account(string user, string pw) : base (user, pw)
        {
            Balance = 0;
        }

        public double TotalWinnings()
        {
            return TotalEarned - TotalPaid;
        }
    }
}
