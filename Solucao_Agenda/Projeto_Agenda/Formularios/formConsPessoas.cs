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
    public partial class formConsPessoas : Form
    {
        public formConsPessoas()
        {
            InitializeComponent();
        }

        private void formConsPessoas_Load(object sender, EventArgs e)
        {
            // TODO: esta linha de código carrega dados na tabela 'db_250652DataSet.Pessoa_M'. Você pode movê-la ou removê-la conforme necessário.
            this.pessoa_MTableAdapter.Fill(this.db_250652DataSet.Pessoa_M);
            // TODO: esta linha de código carrega dados na tabela 'dataSet_Agenda.Pessoa'. Você pode movê-la ou removê-la conforme necessário.
            this.pessoaTableAdapter.Fill(this.dataSet_Agenda.Pessoa);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvPessoas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string filtro;
                if(cmbColuna.SelectedIndex == -1)
                {
                MessageBox.Show("Escolha a coluna par a pesquisa");
                return;
                }
            filtro = cmbColuna.Text;

            string busca = cmbBuscar.Text;

            if(busca=="Igual")
            {
                filtro += " = '" + txtValor.Text + "";
            }
            else if(busca=="Que começa com")
            {
                filtro += " like '" + txtValor.Text + "%";
            }

            //pessoaMBindingSource.Filter = filtro;
        }
    }
}
