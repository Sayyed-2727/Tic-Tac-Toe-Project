using Tic_Tac_Toe.Properties;

namespace Tic_Tac_Toe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.FromArgb(255, 255, 255, 255);
            Pen WhitePen = new Pen(White);
            WhitePen.Width = 2;

            // Board dimensions
            int boardSize = 300; // Total size of the square board
            int lineThickness = 2;

            // Calculate center position
            int startX = (this.ClientSize.Width - boardSize) / 2;
            int startY = (this.ClientSize.Height - boardSize) / 2;

            // Calculate cell size (3x3 grid)
            int cellSize = boardSize / 3;

            // Draw vertical lines
            e.Graphics.DrawLine(WhitePen,
                startX + cellSize, startY,
                startX + cellSize, startY + boardSize);

            e.Graphics.DrawLine(WhitePen,
                startX + 2 * cellSize, startY,
                startX + 2 * cellSize, startY + boardSize);

            // Draw horizontal lines
            e.Graphics.DrawLine(WhitePen,
                startX, startY + cellSize,
                startX + boardSize, startY + cellSize);

            e.Graphics.DrawLine(WhitePen,
                startX, startY + 2 * cellSize,
                startX + boardSize, startY + 2 * cellSize);
        }

        stGameStatus GameStatus;

        // Change the accessibility of enWinner and enPlayer to public
        public enum enWinner { Player1 = 1, Player2 = 2, Draw = 3, GameInProgress }

        public enum enPlayer { Player1 = 1, Player2 = 2 }


        public struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }

        public enPlayer playerTurn = enPlayer.Player1;


        void EndGame()
        {
            lblTurn.Text = "Game Over";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Player 1 Wins!";
                    break;
                case enWinner.Player2:
                    lblWinner.Text = "Player 2 Wins!";
                    break;
                default:
                    lblWinner.Text = "It's a Draw!";
                    break;
            }
            MessageBox.Show(lblWinner.Text, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.DarkOliveGreen;
                btn2.BackColor = Color.DarkOliveGreen;
                btn3.BackColor = Color.DarkOliveGreen;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }
            GameStatus.GameOver = false;
            return false;

        }
        public void CheckWinner()
        {
            // Check rows
            // Check row1
            if (CheckValues(button1, button2, button3))
                return;

            // check row2
            if (CheckValues(button4, button5, button6))
                return;

            // check row3
            if (CheckValues(button7, button8, button9))
                return;

            // Check cols
            // check col1
            if (CheckValues(button1, button4, button7))
                return;

            // check col2
            if (CheckValues(button2, button5, button8))
                return;

            // check col3
            if (CheckValues(button3, button6, button9))
                return;

            // Check diagonal
            // check diagonal 1
            if (CheckValues(button1, button5, button9))
                return;

            // check diagonal 2
            if (CheckValues(button3, button5, button7))
                return;
        }
        private void ChangeImage(Button btn)
        {
            // Change the image of the Button to a new image
            if (btn.Tag.ToString() == "?")
            {
                switch (playerTurn)
                {
                    case enPlayer.Player1:
                        btn.Image = Resources.X;
                        playerTurn = enPlayer.Player2;
                        lblTurn.Text = "Player 2";
                        GameStatus.PlayCount++;
                        btn.Tag = "X";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        btn.Image = Resources.O;
                        playerTurn = enPlayer.Player1;
                        lblTurn.Text = "Player 1";
                        GameStatus.PlayCount++;
                        btn.Tag = "Y";
                        CheckWinner();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Wrong Move", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        // This method is called when any button is clicked instead of individual button click events
        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button1);
        //}
        private void ResetButton(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }
        private void RestartGame()
        {
            ResetButton(button1);
            ResetButton(button5);
            ResetButton(button9);
            ResetButton(button8);
            ResetButton(button7);
            ResetButton(button6);
            ResetButton(button4);
            ResetButton(button3);
            ResetButton(button2);

            playerTurn = enPlayer.Player1;
            lblTurn.Text = "Player 1";
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            lblWinner.Text = "In Progress";
        }

        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        //private void button9_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button9);
        //}

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button3);
        //}

        //private void button4_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button4);
        //}

        //private void button5_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button5);
        //}

        //private void button6_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button6);
        //}

        //private void button7_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button7);
        //}

        //private void button8_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button8);
        //}

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    ChangeImage(button2);
        //}

        private void lblTurn_Click(object sender, EventArgs e)
        {

        }
    }
}
