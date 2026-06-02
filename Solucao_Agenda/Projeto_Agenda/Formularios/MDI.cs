using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Agenda.Formularios
{
    public partial class MDI : Form
    {
        public MDI()
        {
            InitializeComponent();
        }

        private void MDI_Load(object sender, EventArgs e)
        {

        }

        private void cadastrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //em azul: objeto da classe
            formCadPessoas formCadPessoas = new formCadPessoas();
            formCadPessoas.MdiParent = this;    
            formCadPessoas.Show();
        }

        private void consultasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formConsPessoas formConsPessoas = new formConsPessoas();
            formConsPessoas.MdiParent = this;
            formConsPessoas.Show();
        }
    }
}
