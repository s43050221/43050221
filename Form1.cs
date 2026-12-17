namespace _43050221
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(button1, "確認無誤就按下去吧!!! OuO"); //移到按鈕上顯示東西
            toolTip2.SetToolTip(textBox1, "請輸入金額(不要負數喔!) OwO");
            toolTip3.SetToolTip(textBox2, "請輸入數量(不要負數喔!) OaO");
            toolTip4.SetToolTip(textBox3, "請輸入金額(不要負數喔!) :p");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int price) ||
            !int.TryParse(textBox2.Text, out int qty) ||
            !int.TryParse(textBox3.Text, out int paid))
            {
                label4.Text = "請輸入數字";
                return;
            }
            int total = price * qty;
            label6.Text = total.ToString();
            if (paid < total)
            {
                label4.Text = $"金額不足，應再付：{total - paid} 元";
                return;
            }
            if (paid == total)
            {
                label4.Text = "不用找零";
                return;
            }
            if (qty <= 0)
            {
                label4.Text = "商品數量必須大於 0（不可輸入負數）";
                return;
            }
            int[] money = { 1000, 500, 100, 50, 10, 5, 1 };
            string[] m = new string[] { "一千元鈔票", "五百元鈔票", "一百元鈔票", "五十元銅板", "十元銅板", "五元銅板", "一元銅板" };

            int sum;
            int change = paid - total;            // 算出找零
            string msg = $"總金額:{total}元\n找零金額:{change}元\n";

            for (int i = 0; i < money.Length; i++)
            {
                sum = change / money[i];          // 算需要的張數或枚數
                change = change % money[i];       // 算剩下的錢

                if (sum > 0)
                {
                    msg += $"{m[i]} : {sum} 張/枚\n";
                }
            }
            label4.Text = msg;
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}

