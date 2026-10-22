using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Change_Counter
{
    public partial class Form1 : Form
    {
        // 五分硬幣的面額。
        const decimal FIVE_CENTS = 0.05m;
        const decimal TEN_CENTS = 0.10m;
        const decimal TWENTY_FIVE_CENTS = 0.25m;
        const decimal FIFTY_CENTS = 0.50m;
        private decimal total = 0.00m; // 儲存總金額的變數。

        // 初始化表單與其所有控制項。
        public Form1()
        {
            InitializeComponent();
        }

        // 處理使用者點選五分硬幣圖片的事件。
        private void fiveCentsPictureBox_Click(object sender, EventArgs e)
        {
            decimal total = 0.00m; // 初始化總金額為零。
            total = total + FIVE_CENTS; // 將五分硬幣的面額加到總金額。
            totalLabel.Text = total.ToString("C"); // 將總金額顯示在 totalLabel 上，格式為貨幣。
        }

        // 處理使用者點選十分硬幣圖片的事件。
        private void tenCentsPictureBox_Click(object sender, EventArgs e)
        {
           //decimal total = 0.00m; // 初始化總金額為零。
           total = total + TEN_CENTS; // 將十分硬幣的面額加到總金額。
           totalLabel.Text = total.ToString("C"); // 將總金額顯示在 totalLabel 上，格式為貨幣。
        }

        // 處理使用者點選二十五分硬幣圖片的事件。
        private void twentyFiveCentsPictureBox_Click(object sender, EventArgs e)
        {
           //decimal total = 0.00m; // 初始化總金額為零。
           total = total + TWENTY_FIVE_CENTS; // 將二十五分硬幣的面額加到總金額。
           totalLabel.Text = total.ToString("C"); // 將總金額顯示在 totalLabel 上，格式為貨幣。
        }

        // 處理使用者點選五十分硬幣圖片的事件。
        private void fiftyCentsPictureBox_Click(object sender, EventArgs e)
        {
            //decimal total = 0.00m; // 初始化總金額為零。
            total = total + FIFTY_CENTS; // 將五十分硬幣的面額加到總金額。
            totalLabel.Text = total.ToString("C"); // 將總金額顯示在 totalLabel 上，格式為貨幣。
        }

        // 關閉零錢計算器視窗。
        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
