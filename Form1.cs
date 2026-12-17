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

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int price = int.Parse(textBox1.Text); // 商品金額
            int qty = int.Parse(textBox2.Text);   // 商品數量
            int paid = int.Parse(textBox3.Text);  // 客人付款
            int[] money ={ 1000, 500, 100, 50, 10, 5, 1 };
            string[] m = new string[] { "一千元鈔票", "五百元鈔票", "一百元鈔票", "五十元銅板", "十元銅板", "五元銅板", "一元銅板" };
            
            int sum;
            int total = price * qty;              // 算出總金額
            label6.Text= total.ToString();
            int change = paid - total;            // 算出找零金
            string msg = $"總金額:{total}元\n找零金額:{change}元\n";

            for (int i = 0; i < money.Length; i++)
            {
                sum = change / money[i];          // 算張數或枚數
                change = change % money[i];       // 算剩下的錢

                if (sum > 0)
                {
                    msg += $"{m[i]} : {sum} 張/枚\n";
                }
            }
            label4.Text = msg;
        }
    }
    }

