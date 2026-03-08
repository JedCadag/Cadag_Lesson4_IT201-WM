using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadag_Lesson3_IT201_WM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
            button6.Click += Button6_Click;
            button7.Click += Button7_Click;
            button5.Click += Button5_Click;
            button4.Click += Button4_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label10_Click(object sender, EventArgs e)
        {
        }

        private decimal ParseDecimal(TextBox tb)
        {
            decimal v;
            return tb != null && decimal.TryParse(tb.Text, out v) ? v : 0m;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            var basicPay = ParseDecimal(textBox13) * ParseDecimal(textBox12);
            textBox10.Text = basicPay.ToString("0.00");

            var honorPay = ParseDecimal(textBox16) * ParseDecimal(textBox15);
            textBox14.Text = honorPay.ToString("0.00");

            var otherPay = ParseDecimal(textBox19) * ParseDecimal(textBox18);
            textBox17.Text = otherPay.ToString("0.00");

            var gross = basicPay + honorPay + otherPay;
            textBox32.Text = gross.ToString("0.00");

            decimal totalDeductions = 0m;
            var deductionBoxes = new TextBox[] {
                textBox22, textBox21, textBox20, textBox23, textBox26, textBox25, textBox24, textBox27, textBox29, textBox30, textBox34
            };
            foreach (var tb in deductionBoxes)
                totalDeductions += ParseDecimal(tb);

            textBox34.Text = totalDeductions.ToString("0.00");
            textBox31.Text = (gross - totalDeductions).ToString("0.00");
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All files|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBox1.Image = Image.FromFile(dlg.FileName);
                    }
                    catch
                    {
                        MessageBox.Show("Unable to load image.");
                    }
                }
            }
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Employee: {textBox2.Text} {textBox1.Text}");
            sb.AppendLine($"Gross Income: {textBox32.Text}");
            sb.AppendLine($"Total Deductions: {textBox34.Text}");
            sb.AppendLine($"Net Income: {textBox31.Text}");
            MessageBox.Show(sb.ToString(), "Payslip Preview");
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print functionality is not implemented in this demo.", "Print");
        }

        private void ClearAll()
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox tb) tb.Text = string.Empty;
                if (c is ComboBox cb) cb.SelectedIndex = -1;
            }
            pictureBox1.Image = null;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
