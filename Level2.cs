using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Level2 : Form
    {
        public enum Player
        {
            X, O
        }

        Player CurrentPlayer;
        Random random = new Random();
        int playerWinCount = 0;
        int CPUWinCount = 0;
        List<Button> buttons;

        public Level2()
        {
            try
            {
                InitializeComponent();
                RestartGame();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during initialization: " + ex.Message, "Error");
            }
        }

        private void CPUmove(object sender, EventArgs e)
        {
            try
            {
                if (buttons.Count > 0)
                {
                    int index = random.Next(buttons.Count);
                    buttons[index].Enabled = false;
                    CurrentPlayer = Player.O;
                    buttons[index].Text = CurrentPlayer.ToString();
                    buttons[index].BackColor = Color.DarkSalmon;
                    buttons.RemoveAt(index);
                    CheckGame();
                    CPUTimer.Stop();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in CPU move: " + ex.Message, "Error");
            }
        }

        private void PlayerClickButton(object sender, EventArgs e)
        {
            try
            {
                var button = (Button)sender;
                CurrentPlayer = Player.X;
                button.Text = CurrentPlayer.ToString();
                button.Enabled = false;
                button.BackColor = Color.Cyan;
                buttons.Remove(button);
                CheckGame();
                CPUTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in Player Click: " + ex.Message, "Error");
            }
        }

        private void RestartGame(object sender, EventArgs e)
        {
            try
            {
                RestartGame();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while restarting the game: " + ex.Message, "Error");
            }
        }

        private void CheckGame()
        {
            try
            {
                if (button1.Text == "X" && button2.Text == "X" && button3.Text == "X" && button4.Text == "X"
                  || button5.Text == "X" && button6.Text == "X" && button7.Text == "X" && button8.Text == "X"
                  || button9.Text == "X" && button10.Text == "X" && button11.Text == "X" && button12.Text == "X"
                  || button13.Text == "X" && button14.Text == "X" && button15.Text == "X" && button16.Text == "X"
                  || button1.Text == "X" && button5.Text == "X" && button9.Text == "X" && button13.Text == "X"
                  || button2.Text == "X" && button6.Text == "X" && button10.Text == "X" && button14.Text == "X"
                  || button3.Text == "X" && button7.Text == "X" && button11.Text == "X" && button15.Text == "X"
                  || button4.Text == "X" && button8.Text == "X" && button12.Text == "X" && button16.Text == "X"
                  || button1.Text == "X" && button6.Text == "X" && button11.Text == "X" && button16.Text == "X"
                  || button4.Text == "X" && button7.Text == "X" && button10.Text == "X" && button13.Text == "X"
                    )
                {
                    CPUTimer.Stop();
                    MessageBox.Show("Player Wins!");
                    playerWinCount++;
                    label1.Text = "Player Wins:" + playerWinCount;
                    RestartGame();
                }
                else if (button1.Text == "O" && button2.Text == "O" && button3.Text == "O" && button4.Text == "O"
                  || button5.Text == "O" && button6.Text == "O" && button7.Text == "O" && button8.Text == "O"
                  || button9.Text == "O" && button10.Text == "O" && button11.Text == "O" && button12.Text == "O"
                  || button13.Text == "O" && button14.Text == "O" && button15.Text == "O" && button16.Text == "O"
                  || button1.Text == "O" && button5.Text == "O" && button9.Text == "O" && button13.Text == "O"
                  || button2.Text == "O" && button6.Text == "O" && button10.Text == "O" && button14.Text == "O"
                  || button3.Text == "O" && button7.Text == "O" && button11.Text == "O" && button15.Text == "O"
                  || button4.Text == "O" && button8.Text == "O" && button12.Text == "O" && button16.Text == "O"
                  || button1.Text == "O" && button6.Text == "O" && button11.Text == "O" && button16.Text == "O"
                  || button4.Text == "O" && button7.Text == "O" && button10.Text == "O" && button13.Text == "O")
                {
                    CPUTimer.Stop();
                    MessageBox.Show("Computer Wins!");
                    CPUWinCount++;
                    label2.Text = "Computer Wins:" + CPUWinCount;
                    RestartGame();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in CheckGame: " + ex.Message, "Error");
            }
        }

        private void RestartGame()
        {
            try
            {
                buttons = new List<Button> { button1, button2, button3, button4, button5, button6, button7, button8, button9, button10, button11, button12, button13, button14, button15, button16 };
                foreach (Button X in buttons)
                {
                    X.Enabled = true;
                    X.Text = "?";
                    X.BackColor = DefaultBackColor;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in RestartGame: " + ex.Message, "Error");
            }
        }
    }
}
