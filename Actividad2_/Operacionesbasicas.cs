using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Actividad2_
{
    public partial class Operacionesbasicas : Form
    {
        public Operacionesbasicas()
        {
            InitializeComponent();
        }

        private void Operacionesbasicas_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textBox1.Text);
            double n2 = Convert.ToDouble(textBox2.Text);
            double n3 = Convert.ToDouble(textBox3.Text);
            double n4 = Convert.ToDouble(textBox4.Text);
            double n5 = Convert.ToDouble(textBox5.Text);
            double n6 = Convert.ToDouble(textBox6.Text);

            double resultado = n1 + n2 + n3 + n4 + n5 + n6;

            textBox7.Text = resultado.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textBox1.Text);
            double n2 = Convert.ToDouble(textBox2.Text);
            double n3 = Convert.ToDouble(textBox3.Text);
            double n4 = Convert.ToDouble(textBox4.Text);
            double n5 = Convert.ToDouble(textBox5.Text);
            double n6 = Convert.ToDouble(textBox6.Text);

            double resultado = n1 - n2 - n3 - n4 - n5 - n6;

            textBox7.Text = resultado.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textBox1.Text);
            double n2 = Convert.ToDouble(textBox2.Text);
            double n3 = Convert.ToDouble(textBox3.Text);
            double n4 = Convert.ToDouble(textBox4.Text);
            double n5 = Convert.ToDouble(textBox5.Text);
            double n6 = Convert.ToDouble(textBox6.Text);

            double resultado = n1 * n2 * n3 * n4 * n5 * n6;

            textBox7.Text = resultado.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textBox1.Text);
            double n2 = Convert.ToDouble(textBox2.Text);
            double n3 = Convert.ToDouble(textBox3.Text);
            double n4 = Convert.ToDouble(textBox4.Text);
            double n5 = Convert.ToDouble(textBox5.Text);
            double n6 = Convert.ToDouble(textBox6.Text);

            double resultado = n1 / n2 / n3 / n4 / n5 / n6;

            textBox7.Text = resultado.ToString();
        }
    }
}
