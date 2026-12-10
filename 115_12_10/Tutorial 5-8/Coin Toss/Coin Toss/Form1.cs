using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        // 用來保存正面與反面的圖片
        private Image headsImg;
        private Image tailsImg;

        public Form1()
        {
            InitializeComponent();

            // 程式啟動時，直接從你設計畫面放好的 PictureBox 取得正面與反面圖片
            tailsImg = tailsPictureBox.Image;
            headsImg = headsPictureBox.Image;
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            // 建立 Random 亂數產生器
            Random rand = new Random();

            // 各自隨機產生 0 或 1（0 = 正面, 1 = 反面）
            int sideUp_1 = rand.Next(2);
            int sideUp_2 = rand.Next(2);

            // 確保兩個圖片框都有顯示出來
            tailsPictureBox.Visible = true;
            headsPictureBox.Visible = true;

            // 1. 判斷左邊硬幣（tailsPictureBox）顯示正面或反面
            if (sideUp_1 == 0)
            {
                tailsPictureBox.Image = headsImg; // 顯示正面
            }
            else
            {
                tailsPictureBox.Image = tailsImg; // 顯示反面
            }

            // 2. 判斷右邊硬幣（headsPictureBox）顯示正面或反面
            if (sideUp_2 == 0)
            {
                headsPictureBox.Image = headsImg; // 顯示正面
            }
            else
            {
                headsPictureBox.Image = tailsImg; // 顯示反面
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }

        private void tailsPictureBox_Click(object sender, EventArgs e)
        {
            // 保留此事件避免設計工具報錯，留空即可
        }
    }
}