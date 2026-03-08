using System;
using System.Windows.Forms;
using calculation;

namespace lab1
{
    public partial class Form1 : Form
    {
        calculate cal = new calculate();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox3.Text);
                int wynik = cal.dod(a, b);
                textBox2.Text = wynik.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("nah");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox3.Text);
                int wynik = cal.sub(a, b);
                textBox2.Text = wynik.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("nah");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox3.Text);
                int wynik = cal.mul(a, b);
                textBox2.Text = wynik.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("nah");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox3.Text);
                int wynik = cal.dzi(a, b);
                textBox2.Text = wynik.ToString();
            }
            catch (DivideByZeroException ex)
            {
     
                MessageBox.Show(ex.Message, "error");
                textBox2.Text = "error";
            }
            catch (FormatException)
            {
                MessageBox.Show("nah");
            }
        }
        private void Form1_Load(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}
