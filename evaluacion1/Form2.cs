using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace evaluacion1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int nota1 = int.Parse(textnota1.Text);
            int nota2 = int.Parse(textnota2.Text);
            int nota3 = int.Parse(textnota3.Text);
            int nota4 = int.Parse(textnota4.Text);
            int promedio = ((nota1 + nota2 + nota3 + nota4) / 4);
            MessageBox.Show("el R// es" + promedio);
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
