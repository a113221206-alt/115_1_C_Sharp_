using System;
using System;
using System.Windows.Forms;

namespace StringCompare
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            string message = txtString1.Text == txtString2.Text
                ? "兩個字串相同。"
                : "兩個字串不同。";

            MessageBox.Show(message, "比較結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void compareButton_Click(object sender, EventArgs e)
        {
            string string1 = txtString1.Text;
            string string2 = txtString2.Text;
            if (string1 == string2)
            {
                MessageBox.Show("兩個字串相同。", "比較結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (String.Compare(string1,string2) <0) 
            {
                MessageBox.Show($"(string1) 小於 (string2)");
            }
            else
            {
                MessageBox.Show(string1+ "大於" +string2);
            }
        }

    }

}
