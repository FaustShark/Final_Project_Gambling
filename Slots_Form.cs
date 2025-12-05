using System.Reflection.Metadata.Ecma335;

namespace Final_Project_Gambling
{
    public partial class Main_Form : Form
    {
        Slot_Machine s = new Slot_Machine(3);
        Player_Account pa = new Player_Account("bobby", "Password1!");
        // how to link the form with things?
        public Main_Form()
        {
            InitializeComponent();
        }

        private void Bet_Button_Click(object sender, EventArgs e)
        {
            BetWarning_Label.Text = " ";
            if (BetAmount_TextBox.Text.Any())
            {
                double bet_amount = Convert.ToDouble(BetAmount_TextBox.Text);
                if (CheckBet(bet_amount))
                {
                    MakeBet(bet_amount);
                    BetAmount_TextBox.Clear();
                }
                else
                {
                    BetWarning_Label.Text = "ERROR: Invalid amount.";
                }
            }
            else
            {
                BetWarning_Label.Text = "ERROR: Enter valid amount.";
            }
            

        }

        private void MakeBet(double bet_amount)
        { // make sure bet box has something in it
            double result = 0;
            pa.Payin(bet_amount);
            result = s.Spin(bet_amount);
            if (result > 0)
                pa.Payout(result);
            AmountWonMoney_Label.Text = result.ToString();
            ChangeImages(s.Payline);
            if (AccountMoney_Label.Text.Any())
                AccountMoney_Label.Text = pa.Balance.ToString();
        }

        private bool CheckBet(double bet_amount)
        {
            if (bet_amount > 0 && bet_amount <= pa.Balance)
                return true;
            return false;
        }

        private void ChangeImages(List<Reel> label)
        {
            FirstSlot.Image = Image.FromFile($"../../../Resources/{label[0].ReelItem.item}_slot.png");
            MiddleSlot.Image = Image.FromFile($"../../../Resources/{label[1].ReelItem.item}_slot.png");
            LastSlot.Image = Image.FromFile($"../../../Resources/{label[2].ReelItem.item}_slot.png");
        }

        private void CheckAccount_Button_Click(object sender, EventArgs e)
        {
            if (AccountMoney_Label.Text.Any())
            {
                AccountMoney_Label.Text = "";
            } else
            {
                AccountMoney_Label.Text = pa.Balance.ToString();
            }      
        }

        private void AddMoney_Button_Click(object sender, EventArgs e)
        {
            pa.Payout(int.Parse(AddMoney_TextBox.Text));
            AddMoney_TextBox.Clear();
        }
    }
}
