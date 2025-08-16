namespace Tic_Tac_Toe
{
    partial class Form1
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
        private void InitializeComponent()
        {
            lblTitle = new Label();
            label1 = new Label();
            lblTurn = new Label();
            lblWinner = new Label();
            label2 = new Label();
            btnRestartGame = new Button();
            button1 = new Button();
            button5 = new Button();
            button9 = new Button();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Impact", 40F);
            lblTitle.ForeColor = SystemColors.ButtonFace;
            lblTitle.Location = new Point(323, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(422, 66);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Tic-Tac-Toe Game";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Impact", 25F);
            label1.ForeColor = SystemColors.ActiveCaption;
            label1.Location = new Point(85, 138);
            label1.Name = "label1";
            label1.Size = new Size(82, 42);
            label1.TabIndex = 1;
            label1.Text = "Turn";
            // 
            // lblTurn
            // 
            lblTurn.AutoSize = true;
            lblTurn.BackColor = Color.Black;
            lblTurn.Font = new Font("Impact", 20F);
            lblTurn.ForeColor = SystemColors.Control;
            lblTurn.Location = new Point(67, 180);
            lblTurn.Name = "lblTurn";
            lblTurn.Size = new Size(101, 34);
            lblTurn.TabIndex = 2;
            lblTurn.Text = "Player 1";
            lblTurn.Click += lblTurn_Click;
            // 
            // lblWinner
            // 
            lblWinner.AutoSize = true;
            lblWinner.BackColor = Color.Black;
            lblWinner.Font = new Font("Impact", 20F);
            lblWinner.ForeColor = SystemColors.Control;
            lblWinner.Location = new Point(56, 289);
            lblWinner.Name = "lblWinner";
            lblWinner.Size = new Size(144, 34);
            lblWinner.TabIndex = 4;
            lblWinner.Text = "In Progress";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Impact", 25F);
            label2.ForeColor = SystemColors.ActiveCaption;
            label2.Location = new Point(67, 247);
            label2.Name = "label2";
            label2.Size = new Size(119, 42);
            label2.TabIndex = 3;
            label2.Text = "Winner";
            label2.Click += label2_Click;
            // 
            // btnRestartGame
            // 
            btnRestartGame.BackColor = Color.Black;
            btnRestartGame.Font = new Font("Impact", 16F);
            btnRestartGame.ForeColor = SystemColors.Control;
            btnRestartGame.Location = new Point(44, 421);
            btnRestartGame.Name = "btnRestartGame";
            btnRestartGame.Size = new Size(180, 38);
            btnRestartGame.TabIndex = 5;
            btnRestartGame.Text = "Restart Game";
            btnRestartGame.UseVisualStyleBackColor = false;
            btnRestartGame.Click += btnRestartGame_Click;
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Image = Properties.Resources.question_mark_96;
            button1.Location = new Point(341, 131);
            button1.Name = "button1";
            button1.Size = new Size(77, 83);
            button1.TabIndex = 6;
            button1.Tag = "?";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button_Click;
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Image = Properties.Resources.question_mark_96;
            button5.Location = new Point(449, 247);
            button5.Name = "button5";
            button5.Size = new Size(77, 83);
            button5.TabIndex = 7;
            button5.Tag = "?";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button_Click;
            // 
            // button9
            // 
            button9.Cursor = Cursors.Hand;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Image = Properties.Resources.question_mark_96;
            button9.Location = new Point(569, 366);
            button9.Name = "button9";
            button9.Size = new Size(77, 83);
            button9.TabIndex = 8;
            button9.Tag = "?";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button_Click;
            // 
            // button8
            // 
            button8.Cursor = Cursors.Hand;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Image = Properties.Resources.question_mark_96;
            button8.Location = new Point(449, 366);
            button8.Name = "button8";
            button8.Size = new Size(77, 83);
            button8.TabIndex = 9;
            button8.Tag = "?";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button_Click;
            // 
            // button7
            // 
            button7.Cursor = Cursors.Hand;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Image = Properties.Resources.question_mark_96;
            button7.Location = new Point(341, 366);
            button7.Name = "button7";
            button7.Size = new Size(77, 83);
            button7.TabIndex = 10;
            button7.Tag = "?";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button_Click;
            // 
            // button6
            // 
            button6.Cursor = Cursors.Hand;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Image = Properties.Resources.question_mark_96;
            button6.Location = new Point(569, 247);
            button6.Name = "button6";
            button6.Size = new Size(77, 83);
            button6.TabIndex = 11;
            button6.Tag = "?";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button_Click;
            // 
            // button4
            // 
            button4.Cursor = Cursors.Hand;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Image = Properties.Resources.question_mark_96;
            button4.Location = new Point(341, 247);
            button4.Name = "button4";
            button4.Size = new Size(77, 83);
            button4.TabIndex = 12;
            button4.Tag = "?";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button_Click;
            // 
            // button3
            // 
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Image = Properties.Resources.question_mark_96;
            button3.Location = new Point(569, 131);
            button3.Name = "button3";
            button3.Size = new Size(77, 83);
            button3.TabIndex = 13;
            button3.Tag = "?";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button_Click;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Image = Properties.Resources.question_mark_96;
            button2.Location = new Point(449, 131);
            button2.Name = "button2";
            button2.Size = new Size(77, 83);
            button2.TabIndex = 14;
            button2.Tag = "?";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(984, 573);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button5);
            Controls.Add(button1);
            Controls.Add(btnRestartGame);
            Controls.Add(lblWinner);
            Controls.Add(label2);
            Controls.Add(lblTurn);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            Click += button_Click;
            Paint += Form1_Paint;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label lblTurn;
        private Label lblWinner;
        private Label label2;
        private Button btnRestartGame;
        private Button button1;
        private Button button5;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button4;
        private Button button3;
        private Button button2;
    }
}
