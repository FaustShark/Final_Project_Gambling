namespace Final_Project_Gambling
{
    partial class Main_Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        public void InitializeComponent()
        {
            Bet_Button = new Button();
            BetAmount_TextBox = new TextBox();
            Scoring_Key = new PictureBox();
            MiddleSlot = new PictureBox();
            FirstSlot = new PictureBox();
            LastSlot = new PictureBox();
            CheckAccount_Button = new Button();
            AmountWon_Label = new Label();
            AddMoney_TextBox = new TextBox();
            AddMoney_Button = new Button();
            AmountWonMoney_Label = new Label();
            AccountMoney_Label = new Label();
            BetWarning_Label = new Label();
            ((System.ComponentModel.ISupportInitialize)Scoring_Key).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MiddleSlot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FirstSlot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LastSlot).BeginInit();
            SuspendLayout();
            // 
            // Bet_Button
            // 
            Bet_Button.Font = new Font("Segoe UI", 9F);
            Bet_Button.Location = new Point(719, 212);
            Bet_Button.Name = "Bet_Button";
            Bet_Button.Size = new Size(135, 44);
            Bet_Button.TabIndex = 0;
            Bet_Button.Text = "Bet";
            Bet_Button.UseVisualStyleBackColor = true;
            Bet_Button.Click += Bet_Button_Click;
            // 
            // BetAmount_TextBox
            // 
            BetAmount_TextBox.Location = new Point(542, 219);
            BetAmount_TextBox.Name = "BetAmount_TextBox";
            BetAmount_TextBox.Size = new Size(150, 31);
            BetAmount_TextBox.TabIndex = 1;
            // 
            // Scoring_Key
            // 
            Scoring_Key.Image = Properties.Resources.payout_key;
            Scoring_Key.Location = new Point(12, 12);
            Scoring_Key.Name = "Scoring_Key";
            Scoring_Key.Size = new Size(319, 393);
            Scoring_Key.SizeMode = PictureBoxSizeMode.Zoom;
            Scoring_Key.TabIndex = 3;
            Scoring_Key.TabStop = false;
            // 
            // MiddleSlot
            // 
            MiddleSlot.Image = Properties.Resources.cherry_slot;
            MiddleSlot.Location = new Point(542, 38);
            MiddleSlot.Name = "MiddleSlot";
            MiddleSlot.Size = new Size(150, 153);
            MiddleSlot.SizeMode = PictureBoxSizeMode.Zoom;
            MiddleSlot.TabIndex = 4;
            MiddleSlot.TabStop = false;
            // 
            // FirstSlot
            // 
            FirstSlot.Image = Properties.Resources.cherry_slot;
            FirstSlot.Location = new Point(367, 38);
            FirstSlot.Name = "FirstSlot";
            FirstSlot.Size = new Size(150, 153);
            FirstSlot.SizeMode = PictureBoxSizeMode.Zoom;
            FirstSlot.TabIndex = 5;
            FirstSlot.TabStop = false;
            // 
            // LastSlot
            // 
            LastSlot.Image = Properties.Resources.cherry_slot;
            LastSlot.Location = new Point(719, 38);
            LastSlot.Name = "LastSlot";
            LastSlot.Size = new Size(150, 153);
            LastSlot.SizeMode = PictureBoxSizeMode.Zoom;
            LastSlot.TabIndex = 6;
            LastSlot.TabStop = false;
            // 
            // CheckAccount_Button
            // 
            CheckAccount_Button.Location = new Point(697, 374);
            CheckAccount_Button.Name = "CheckAccount_Button";
            CheckAccount_Button.Size = new Size(157, 34);
            CheckAccount_Button.TabIndex = 7;
            CheckAccount_Button.Text = "Check Account";
            CheckAccount_Button.UseVisualStyleBackColor = true;
            CheckAccount_Button.Click += CheckAccount_Button_Click;
            // 
            // AmountWon_Label
            // 
            AmountWon_Label.AutoSize = true;
            AmountWon_Label.Location = new Point(374, 219);
            AmountWon_Label.Name = "AmountWon_Label";
            AmountWon_Label.Size = new Size(123, 25);
            AmountWon_Label.TabIndex = 8;
            AmountWon_Label.Text = "Amount Won:";
            // 
            // AddMoney_TextBox
            // 
            AddMoney_TextBox.Location = new Point(367, 374);
            AddMoney_TextBox.Name = "AddMoney_TextBox";
            AddMoney_TextBox.Size = new Size(150, 31);
            AddMoney_TextBox.TabIndex = 9;
            // 
            // AddMoney_Button
            // 
            AddMoney_Button.Location = new Point(523, 374);
            AddMoney_Button.Name = "AddMoney_Button";
            AddMoney_Button.Size = new Size(149, 34);
            AddMoney_Button.TabIndex = 10;
            AddMoney_Button.Text = "Add Money";
            AddMoney_Button.UseVisualStyleBackColor = true;
            AddMoney_Button.Click += AddMoney_Button_Click;
            // 
            // AmountWonMoney_Label
            // 
            AmountWonMoney_Label.AutoSize = true;
            AmountWonMoney_Label.Location = new Point(424, 267);
            AmountWonMoney_Label.Name = "AmountWonMoney_Label";
            AmountWonMoney_Label.Size = new Size(22, 25);
            AmountWonMoney_Label.TabIndex = 11;
            AmountWonMoney_Label.Text = "0";
            // 
            // AccountMoney_Label
            // 
            AccountMoney_Label.AutoSize = true;
            AccountMoney_Label.Location = new Point(733, 333);
            AccountMoney_Label.Name = "AccountMoney_Label";
            AccountMoney_Label.Size = new Size(0, 25);
            AccountMoney_Label.TabIndex = 12;
            // 
            // BetWarning_Label
            // 
            BetWarning_Label.AutoSize = true;
            BetWarning_Label.Location = new Point(542, 267);
            BetWarning_Label.Name = "BetWarning_Label";
            BetWarning_Label.Size = new Size(0, 25);
            BetWarning_Label.TabIndex = 13;
            // 
            // Main_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 450);
            Controls.Add(BetWarning_Label);
            Controls.Add(AccountMoney_Label);
            Controls.Add(AmountWonMoney_Label);
            Controls.Add(AddMoney_Button);
            Controls.Add(AddMoney_TextBox);
            Controls.Add(AmountWon_Label);
            Controls.Add(CheckAccount_Button);
            Controls.Add(LastSlot);
            Controls.Add(FirstSlot);
            Controls.Add(MiddleSlot);
            Controls.Add(Scoring_Key);
            Controls.Add(BetAmount_TextBox);
            Controls.Add(Bet_Button);
            Name = "Main_Form";
            Text = "Slot Machine";
            ((System.ComponentModel.ISupportInitialize)Scoring_Key).EndInit();
            ((System.ComponentModel.ISupportInitialize)MiddleSlot).EndInit();
            ((System.ComponentModel.ISupportInitialize)FirstSlot).EndInit();
            ((System.ComponentModel.ISupportInitialize)LastSlot).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Bet_Button;
        private TextBox BetAmount_TextBox;
        private PictureBox Scoring_Key;
        private PictureBox MiddleSlot;
        private PictureBox FirstSlot;
        private PictureBox LastSlot;
        private Button CheckAccount_Button;
        private Label AmountWon_Label;
        private TextBox AddMoney_TextBox;
        private Button AddMoney_Button;
        private Label AmountWonMoney_Label;
        private Label AccountMoney_Label;
        private Label BetWarning_Label;
    }
}
