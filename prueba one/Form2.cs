using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prueba_one
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte Nota1 = Byte.Parse(textnota1.Text);
            byte Nota2 = Byte.Parse(textnota2.Text);
            float suma = Nota1 + Nota2;
                MessageBox.Show("la suma es" + suma);

        }
    
    }
}
