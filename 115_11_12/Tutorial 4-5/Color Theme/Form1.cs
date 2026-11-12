using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Color_Theme
{
    public partial class Form1 : Form
    {
        const int YELLOW = 1;
        const int RED = 2;
        const int WHITE = 3;
        const int NORMAL = 4;

        private int colorChoice = NORMAL;
        public Form1()
        {
            InitializeComponent();
        }

        private void yellowRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // 選取黃色時，將表單背景設為黃色。
            colorChoice = YELLOW;

        }

        private void redRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // 選取紅色時，將表單背景設為紅色。
            colorChoice = RED;
        }

        private void whiteRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // 選取白色時，將表單背景設為白色。
            colorChoice = WHITE;
        }

        private void normalRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // 選取正常模式時，還原表單的預設背景色。
            colorChoice = NORMAL;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (colorChoice)
            {
                case YELLOW:
                    this.BackColor = Color.Yellow;
                    break;
                case RED:
                    this.BackColor = Color.Red;
                    break;
                case WHITE:
                    this.BackColor = Color.White;
                    break;
                case NORMAL:
                    this.BackColor = SystemColors.Control;
                    break;
            }
        }
    }
}
