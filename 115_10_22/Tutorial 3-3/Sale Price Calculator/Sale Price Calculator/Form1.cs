using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sale_Price_Calculator
{
    public partial class Form1 : Form
    {
        // 建立表單並初始化所有視覺元件。
        public Form1()
        {
            InitializeComponent();
        }

        // 處理「計算售價」按鈕的 Click 事件。
        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal originalPrice; //原價
            decimal discountPercentage; //折扣百分比
            decimal salePrice; //售價

            originalPrice =decimal.Parse(originalPriceTextBox.Text); //讀取原價
            discountPercentage = decimal.Parse(discountPercentageTextBox.Text); //讀取折扣百分比
            salePrice = originalPrice * (1 - discountPercentage / 100); //計算售價

            salePriceLabel.Text = salePrice.ToString("C"); //顯示售價
        }

        // 處理「離開」按鈕的 Click 事件。
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
