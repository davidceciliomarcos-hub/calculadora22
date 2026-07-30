using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int Num1 = int.Parse(Num1.Text);
            int Num2 = int.Parse(Num2.Text);
            int Resta = Num1 - Num2;
            MessageBox.Show("El resultado de la resta es" resta);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnSuma_Click(object sender, EventArgs e)
        {
            int Num1 = int.Parse(Num1.Text);
            int Num2 = int.Parse(Num1.Text);
            int suma = Num1 + Num2;
            MessageBox.Show("El resultado de la suma es" + suma);
        }

        private void BtnDiv_Click(object sender, EventArgs e, TextBox num1)
        {
            BtnDiv_Click(sender, e, Num1);
        }

        private void BtnDiv_Click(object sender, EventArgs e, float num1)
        {
            float Num1 = float.Parse(num1.Text);
            float num2 = float.Parse(Num2.Text);

            if (Num1 > 0) ;
            float division = Num1 / num2;
            MessageBox.Show("El resuktado es"  division);
           }
        }
    }
}
