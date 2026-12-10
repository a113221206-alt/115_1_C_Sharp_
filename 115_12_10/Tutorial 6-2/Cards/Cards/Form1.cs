using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
            if (cardListBox.SelectedIndex != -1)
            {
                ShowCard(cardListBox.SelectedItem.ToString());
            }
            else
            {
                MessageBox.Show("請先選擇一張牌。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }   

        }

        private void ShowCard(string cardName)
        {
            // Hide all picture boxes first
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
            // Show the selected card's picture box
            switch (cardName)
            {
                case "黑桃 A":
                    aceSpadesPictureBox.Visible = true;
                    break;
                case "紅心 10":
                    tenHeartsPictureBox.Visible = true;
                    break;
                case "梅花 K":
                    kingClubsPictureBox.Visible = true;
                    break;
                default:
                    MessageBox.Show("未知的牌。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void aceSpadesPictureBox_Click(object sender, EventArgs e)
        {

        }
    }
}
