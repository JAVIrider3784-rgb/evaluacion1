using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace evaluacion1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
         if (textusuario.Text == "bernal" && textcontra.Text == "1")
            {
                this.Hide();
            Form1 app = new Form1();
            app.Show();
            }
         else
            {
                MessageBox.Show("Datos incorectos");


            }

}
