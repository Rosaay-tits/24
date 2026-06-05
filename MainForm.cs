using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab24_Variant1
{
    public class MainForm : Form
    {
        private TextBox inputBox, outputBox;

        public MainForm()
        {
            Text = "Лабораторна робота 24. Варіант 1";
            Width = 760;
            Height = 480;
            inputBox = new TextBox();
            inputBox.Text = "OOP Lab 24";
            inputBox.SetBounds(20, 20, 690, 24);
            Button button = new Button();
            button.Text = "Запустити асинхронно";
            button.SetBounds(20, 60, 190, 32);
            button.Click += Button_Click;
            outputBox = new TextBox();
            outputBox.Multiline = true;
            outputBox.ScrollBars = ScrollBars.Vertical;
            outputBox.ReadOnly = true;
            outputBox.SetBounds(20, 110, 690, 320);
            Controls.Add(inputBox);
            Controls.Add(button);
            Controls.Add(outputBox);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            outputBox.Clear();
            string text = inputBox.Text;
            Queue("DES", delegate { return DesEncrypt(text); });
            Queue("Snefru-like hash", delegate { return SnefruLikeHash(text); });
            Queue("Knapsack", delegate { return KnapsackEncrypt(text); });
        }

        private void Queue(string name, Func<string> work)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                string result = work();
                BeginInvoke(new MethodInvoker(delegate
                {
                    outputBox.AppendText(name + ": " + result + Environment.NewLine + Environment.NewLine);
                }));
            });
        }

        private string DesEncrypt(string text)
        {
            byte[] key = Encoding.ASCII.GetBytes("12345678");
            byte[] data = Encoding.UTF8.GetBytes(text);
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            using (ICryptoTransform enc = des.CreateEncryptor(key, key))
            {
                byte[] encrypted = enc.TransformFinalBlock(data, 0, data.Length);
                return Convert.ToBase64String(encrypted);
            }
        }

        private string SnefruLikeHash(string text)
        {
            unchecked
            {
                uint h1 = 0x9E3779B9;
                uint h2 = 0x85EBCA6B;
                byte[] bytes = Encoding.UTF8.GetBytes(text);
                foreach (byte b in bytes)
                {
                    h1 ^= b;
                    h1 = (h1 << 7) | (h1 >> 25);
                    h1 += h2;
                    h2 ^= h1 + 0xC2B2AE35;
                }
                return h1.ToString("X8") + h2.ToString("X8");
            }
        }

        private string KnapsackEncrypt(string text)
        {
            int[] publicKey = { 2, 3, 7, 14, 30, 57, 120, 251 };
            StringBuilder sb = new StringBuilder();
            foreach (byte b in Encoding.UTF8.GetBytes(text))
            {
                int sum = 0;
                for (int i = 0; i < 8; i++)
                    if (((b >> i) & 1) == 1) sum += publicKey[i];
                sb.Append(sum).Append(' ');
            }
            return sb.ToString();
        }
    }
}