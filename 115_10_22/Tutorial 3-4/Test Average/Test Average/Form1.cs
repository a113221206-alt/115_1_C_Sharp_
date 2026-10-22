using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_Average
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單上的所有控制項。
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 按下「計算平均分數」按鈕時執行計算功能。
            double test1, test2, test3, average; // 宣告變數以儲存三次測驗的分數和平均分數。

            try
            {
                test1 = double.Parse(test1TextBox.Text); // 取得第一個測驗分數。
                test2 = double.Parse(test2TextBox.Text); // 取得第二個測驗分數。
                test3 = double.Parse(test3TextBox.Text); // 取得第三個測驗分數。

                average = (test1 + test2 + test3) / 3; // 計算平均分數。

                averageLabel.Text = average.ToString("F1"); // 將平均分數顯示在標籤上，格式化為小數點後一位。

            }
            catch (Exception ex)
            {
                // 輸入內容不是有效數字時，顯示錯誤提示。
                MessageBox.Show(ex.Message);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // 清除三次測驗的輸入內容與平均分數結果。
            test1TextBox.Text = "";
            test2TextBox.Text = "";
            test3TextBox.Text = "";
            averageLabel.Text = "";
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

        private void averageLabel_Click(object sender, EventArgs e)
        {
            // 當使用者按下平均分數顯示區域時執行的事件。
        }
    }
}
