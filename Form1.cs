using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Main : Form
    {
        public Main()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during form initialization: " + ex.Message, "Error");
            }
        }

        private void LoadLevel1(object sender, EventArgs e)
        {
            try
            {
                Level1 lvl1 = new Level1();
                lvl1.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading Level 1: " + ex.Message, "Error");
            }
        }

        private void LoadLevel2(object sender, EventArgs e)
        {
            try
            {
                Level2 lvl2 = new Level2();
                lvl2.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading Level 2: " + ex.Message, "Error");
            }
        }
    }
}
