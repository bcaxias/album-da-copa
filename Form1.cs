using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Album_da_Copa
{
    public partial class Form1 : Form
    {

       

        public Form1()
        {
            InitializeComponent();


            menuStrip1.BackColor = Color.FromArgb(20, 20, 20);
            menuStrip1.ForeColor = Color.White;

            panel1.BackColor = Color.FromArgb(20, 20, 20);
           
        }
        


        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void cadastroDoisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cadastro frm = new Cadastro();
            frm.ShowDialog();
        }

        private void listaDeFigurinhasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Lista_de_Figurinhas frm = new Lista_de_Figurinhas();
            frm.ShowDialog();
        }

        
    }
}
