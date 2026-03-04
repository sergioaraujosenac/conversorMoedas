using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace conversormoeda
{
    public partial class Form1 : Form
    {
        float valorReal;
        double resultado;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            valorReal = float.Parse(txtResultado.Text);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            valorReal = float.Parse(textBox1.Text);

            resultado = valorReal / 6.00;

            txtResultado.Text = resultado.ToString("F2");   


        }
    }
}
