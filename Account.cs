using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project_Gambling
{
    public abstract class Account
    {
        public string Username;
        public string Password { get { return _password; } set { _password = value; } }
        private string _password;
        public double Balance { get { return _balance; } set { _balance = value; } }
        private double _balance;
        public double TotalEarned { get { return _totalEarned; } set { _totalEarned = value; } }
        private double _totalEarned;
        public double TotalPaid { get { return _totalPaid; } set { _totalPaid = value; } }
        private double _totalPaid;

        public Account(string user, string pw)
        {
            _totalEarned = 0;
            _totalPaid = 0;
            Username = user;
            _password = pw;
        }

        public virtual bool Payout(double amount)
        {
            double b = Balance;
            changeBalance(amount);
            if (Balance == b + amount)
                return true;
            return false;
        }
        public virtual bool Payin(double amount)
        {
            double b = Balance;
            amount = amount * -1;
            changeBalance(amount);
            if (Balance == b + amount)
                return true;
            return false;
        }

        protected void changeBalance(double amount)
        {
            _balance += amount;
            _updateTotals(amount);
        }

        private void _updateTotals(double amount)
        {
            if (amount > 0)
                TotalEarned += amount;
            else if (amount < 0)
                TotalPaid -= amount; // - - --> add
        }
    }
}
