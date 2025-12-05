using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project_Gambling
{
    public class House_Account : Account
    {
        public string AccountType = "House";

        public House_Account(string user, string pw) : base (user, pw)
        {
            Balance = int.MaxValue;
        }

        public double TotalCollected()
        {
            return TotalEarned - TotalPaid;
        }

        public override bool Payout(double amount)
        {
            double b = Balance;
            amount = amount * -1;
            changeBalance(amount);
            if (Balance == b + amount)
                return true;
            return false;
        }
        public override bool Payin(double amount)
        {
            double b = Balance;
            changeBalance(amount);
            if (Balance == b + amount)
                return true;
            return false;
        }
    }
}
