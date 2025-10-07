using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace semana9uwu
{

    private Estudiantes  = new Estudiantes();
    public partial class Form1 : Form
    {

        private 
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Equals(""))
            {
            label5.ForeColor = Color.Aquamarine;
            }
            else
            {
                label5.ForeColor = Color.Black;
            }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxImage_DoubleClick(object sender, EventArgs e)
        {
            
            Estudiantes.CargarImagen(pictureBoxImage);
        }
    }
}
