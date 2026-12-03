
using System;
using System.Windows.Forms;

namespace List
{
    public partial class Form1 : Form
    {
        // 商品單價
        int[] price = { 120, 35, 30, 80, 50, 15 };

        // 總金額
        int total = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // 表單載入
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] list1 = new string[]
            {
                "沙拉油", "肥皂", "果汁",
                "酒精", "輕便雨衣", "茶葉蛋"
            };

            CboItem.Items.AddRange(list1);

            for (int i = 1; i <= 10; i++)
            {
                CboNum.Items.Add($"{i}");
            }

            CboNum.DropDownStyle = ComboBoxStyle.DropDownList;

            CboItem.SelectedIndex = 1;
            CboNum.SelectedIndex = 1;
        }

        // 選擇商品時自動顯示單價
        private void CboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CboItem.SelectedIndex;

            if (index >= 0)
            {
                label3.Text = "單價：" + price[index] + " 元";
            }
        }

        // 加入商品
        private void BtnOK_Click(object sender, EventArgs e)
        {
            int index = CboItem.SelectedIndex;
            int num = int.Parse(CboNum.Text);

            if (index < 0)
                return;

            LstList.Items.Add(
                $"{CboItem.Text}  數量 {num}  單價 {price[index]} 元"
            );

            total += price[index] * num;
        }

        // 計算總額
        private void BtnTotal_Click(object sender, EventArgs e)
        {
            label4.Text = "應付：" + total + " 元";
        }

        // 清除清單
        private void BtnCls_Click(object sender, EventArgs e)
        {
            LstList.Items.Clear();

            total = 0;

            label4.Text = "應付：0 元";
        }
    }
}
