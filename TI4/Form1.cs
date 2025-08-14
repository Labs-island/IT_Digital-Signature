using System.Numerics;
using System.Text.RegularExpressions;

namespace TI4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public bool MillerRabinTest(BigInteger n, int k)
        {
            if ((n == 2) || (n == 3))
                return true;
            if ((n < 2) || (n % 2) == 0)
                return false;
            BigInteger t = n - 1;
            BigInteger s = 0;
            while ((t % 2) == 0)
            {
                t /= 2;
                s++;
            }
            for (int i = 0; i < k; i++)
            {
                Random rand = new Random();
                BigInteger a = rand.Next(2, (int)(n - 2));
                BigInteger x = FastExp(a, t, n);
                if ((x == 1) || (x == n - 1))
                    continue;
                for (BigInteger j = 1; j < s; j++)
                {
                    x = FastExp(x, 2, n);
                    if (x == 1)
                        return false;
                    if (x == n - 1)
                        break;
                }
                if (x != n - 1)
                    return false;
            }
            return true;
        }

        public BigInteger FastExp(BigInteger a, BigInteger z, BigInteger n)
        {
            BigInteger x = 1;
            while (!z.IsZero)
            {
                while (z % 2 == 0)
                {
                    z /= 2;
                    a = (a * a) % n;
                }
                z--;
                x = (x * a) % n;
            }
            return x;
        }

        public BigInteger Hashing(BigInteger h, BigInteger n, string[] src)
        {
            for (int i = 0; i < src.Length; i++)
                for (int j = 0; j < src[i].Length; j++)
                {
                    h = FastExp((h + (int)src[i][j]), 2, n);
                }
            return h;
        }

        private void button_Click(object sender, EventArgs e)
        {
            try
            {
                BigInteger p = BigInteger.Parse(Pbox.Text);
                if (!MillerRabinTest(p, (int)BigInteger.Log(p)))
                {
                    MessageBox.Show("Поля заполнены некорректно. р не является простым.");
                    return;
                }
                BigInteger q = BigInteger.Parse(Qbox.Text);
                if (!MillerRabinTest(q, (int)BigInteger.Log(q)))
                {
                    MessageBox.Show("Поля заполнены некорректно. q не является простым.");
                    return;
                }
                if (!((p - 1) % q == 0))
                {
                    MessageBox.Show("Поля заполнены некорректно. q не является делителем p - 1.");
                    return;
                }
                BigInteger h = BigInteger.Parse(Hbox.Text);
                BigInteger g;
                if ((h > 1) && (h < p - 1))
                {
                    g = FastExp(h, ((p - 1) / q), p);
                    if (g <= 1)
                    {
                        MessageBox.Show("Поля заполнены некорректно. g <= 1, введите другое значение h.");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Поля заполнены некорректно. h должно находиться в диапозоне (1, р - 1).");
                    return;
                }
                BigInteger x = BigInteger.Parse(Xbox.Text);
                if ((x <= 0) || (x >= q))
                {
                    MessageBox.Show("Поля заполнены некорректно. х должно находиться в диапозоне (1, р - 1).");
                    return;
                }
                BigInteger y = FastExp(g, x, p);
                BigInteger k = BigInteger.Parse(Kbox.Text);
                if ((k <= 0) || (k >= q))
                {
                    MessageBox.Show("Поля заполнены некорректно. k должно находиться в диапозоне (1, q).");
                    return;
                }
                string src = SourceBox.Text;
                if (!File.Exists(src))
                {
                    MessageBox.Show("Поля заполнены некорректно. Файл не найден.");
                    return;
                }
                string[] readText = File.ReadAllLines(src);
                BigInteger hash = Hashing(BigInteger.Parse(H0box.Text), q, readText);
                BigInteger r = FastExp(g, k, p) % q;
                BigInteger s = (FastExp(k, q - 2, q) * ((hash + x * r) % q)) % q;
                if ((r == 0) || (s == 0))
                {
                    MessageBox.Show("Поля заполнены некорректно. r или s = 0, введите другое значение k.");
                    return;
                }
                hashBox.Text = hash.ToString();
                Rbox.Text = r.ToString();
                Sbox.Text = s.ToString();
                string content = "\nr:" + r.ToString() + ", s:" + s.ToString();
                File.AppendAllText(src, content);
            }
            catch (Exception)
            {
                MessageBox.Show("Поля заполнены некорректно.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                BigInteger p = BigInteger.Parse(Pbox.Text);
                if (!MillerRabinTest(p, (int)BigInteger.Log(p)))
                {
                    MessageBox.Show("Поля заполнены некорректно. р не является простым.");
                    return;
                }
                BigInteger q = BigInteger.Parse(Qbox.Text);
                if (!MillerRabinTest(q, (int)BigInteger.Log(q)))
                {
                    MessageBox.Show("Поля заполнены некорректно. q не является простым.");
                    return;
                }
                if (!((p - 1) % q == 0))
                {
                    MessageBox.Show("Поля заполнены некорректно. q не является делителем p - 1.");
                    return;
                }
                BigInteger h = BigInteger.Parse(Hbox.Text);
                BigInteger g;
                if ((h > 1) && (h < p - 1))
                {
                    g = FastExp(h, ((p - 1) / q), p);
                    if (g <= 1)
                    {
                        MessageBox.Show("Поля заполнены некорректно. g <= 1, введите другое значение h.");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Поля заполнены некорректно. h должно находиться в диапозоне (1, р - 1).");
                    return;
                }
                BigInteger x = BigInteger.Parse(Xbox.Text);
                if ((x <= 0) || (x >= q))
                {
                    MessageBox.Show("Поля заполнены некорректно. х должно находиться в диапозоне (1, р - 1).");
                    return;
                }
                BigInteger y = FastExp(g, x, p);
                string src = SourceBox.Text;
                if (!File.Exists(src))
                {
                    MessageBox.Show("Поля заполнены некорректно. Файл не найден.");
                    return;
                }
                string[] readText = File.ReadAllLines(src);
                string[] writeText = new string[readText.Length - 1];
                Array.Copy(readText, 0, writeText, 0, readText.Length - 1);
                string str = readText[readText.Length - 1];
                if (!Regex.IsMatch(str, "r:\\d+,\\ss:\\d+"))
                {
                    MessageBox.Show("Подпись не найдена.");
                    return;
                }
                string num = str.Substring(2, str.IndexOf(',') - 2);
                BigInteger r = BigInteger.Parse(num);
                num = str.Substring(str.IndexOf("s") + 2);
                BigInteger s = BigInteger.Parse(num);
                BigInteger hash = Hashing(BigInteger.Parse(H0box.Text), q, writeText);
                BigInteger w = FastExp(s, q - 2, q);
                BigInteger u1 = (hash * w) % q;
                BigInteger u2 = (r * w) % q;
                BigInteger v = ((FastExp(g, u1, p) * FastExp(y, u2, p)) % p) % q;
                if (r == v) textBox1.Text = "Подпись верная" + Environment.NewLine + r.ToString() + " == " + v.ToString();
                else textBox1.Text = "Подпись не верна" + Environment.NewLine + r.ToString() + " != " + v.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Поля заполнены некорректно.");
            }
        }
    }
}