namespace Projeto_Agenda.Formularios
{
    partial class formConsPessoas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataSet_Agenda = new Projeto_Agenda.Dados.DataSet_Agenda();
            this.consultar = new System.Windows.Forms.Label();
            this.buscar = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.cmbColuna = new System.Windows.Forms.ComboBox();
            this.cmbBuscar = new System.Windows.Forms.ComboBox();
            this.pessoaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pessoaTableAdapter = new Projeto_Agenda.Dados.DataSet_AgendaTableAdapters.PessoaTableAdapter();
            this.db_250652DataSet = new Projeto_Agenda.db_250652DataSet();
            this.pessoa_MBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pessoa_MTableAdapter = new Projeto_Agenda.db_250652DataSetTableAdapters.Pessoa_MTableAdapter();
            this.tableAdapterManager = new Projeto_Agenda.db_250652DataSetTableAdapters.TableAdapterManager();
            this.pessoa_MDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pessoaMBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Agenda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.db_250652DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoa_MBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoa_MDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaMBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataSet_Agenda
            // 
            this.dataSet_Agenda.DataSetName = "DataSet_Agenda";
            this.dataSet_Agenda.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // consultar
            // 
            this.consultar.AutoSize = true;
            this.consultar.Location = new System.Drawing.Point(118, 74);
            this.consultar.Name = "consultar";
            this.consultar.Size = new System.Drawing.Size(74, 20);
            this.consultar.TabIndex = 1;
            this.consultar.Text = "consultar";
            this.consultar.Click += new System.EventHandler(this.label1_Click);
            // 
            // buscar
            // 
            this.buscar.AutoSize = true;
            this.buscar.Location = new System.Drawing.Point(427, 74);
            this.buscar.Name = "buscar";
            this.buscar.Size = new System.Drawing.Size(57, 20);
            this.buscar.TabIndex = 2;
            this.buscar.Text = "buscar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(746, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "label3";
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(750, 124);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(164, 26);
            this.txtValor.TabIndex = 6;
            this.txtValor.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(991, 118);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(128, 34);
            this.btnFiltrar.TabIndex = 7;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // cmbColuna
            // 
            this.cmbColuna.DataSource = this.pessoa_MBindingSource;
            this.cmbColuna.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColuna.FormattingEnabled = true;
            this.cmbColuna.Location = new System.Drawing.Point(112, 126);
            this.cmbColuna.Name = "cmbColuna";
            this.cmbColuna.Size = new System.Drawing.Size(164, 28);
            this.cmbColuna.TabIndex = 8;
            // 
            // cmbBuscar
            // 
            this.cmbBuscar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBuscar.FormattingEnabled = true;
            this.cmbBuscar.Items.AddRange(new object[] {
            "Todos",
            "Igual",
            "Que começa com",
            "Que termina com",
            "Que contém",
            "Que esteja entre"});
            this.cmbBuscar.Location = new System.Drawing.Point(431, 126);
            this.cmbBuscar.Name = "cmbBuscar";
            this.cmbBuscar.Size = new System.Drawing.Size(164, 28);
            this.cmbBuscar.TabIndex = 9;
            // 
            // pessoaBindingSource
            // 
            this.pessoaBindingSource.DataMember = "Pessoa";
            this.pessoaBindingSource.DataSource = this.dataSet_Agenda;
            // 
            // pessoaTableAdapter
            // 
            this.pessoaTableAdapter.ClearBeforeFill = true;
            // 
            // db_250652DataSet
            // 
            this.db_250652DataSet.DataSetName = "db_250652DataSet";
            this.db_250652DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pessoa_MBindingSource
            // 
            this.pessoa_MBindingSource.DataMember = "Pessoa_M";
            this.pessoa_MBindingSource.DataSource = this.db_250652DataSet;
            // 
            // pessoa_MTableAdapter
            // 
            this.pessoa_MTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Pessoa_MTableAdapter = this.pessoa_MTableAdapter;
            this.tableAdapterManager.UpdateOrder = Projeto_Agenda.db_250652DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // pessoa_MDataGridView
            // 
            this.pessoa_MDataGridView.AutoGenerateColumns = false;
            this.pessoa_MDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.pessoa_MDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.pessoa_MDataGridView.DataSource = this.pessoaMBindingSource;
            this.pessoa_MDataGridView.Location = new System.Drawing.Point(98, 205);
            this.pessoa_MDataGridView.Name = "pessoa_MDataGridView";
            this.pessoa_MDataGridView.RowHeadersWidth = 62;
            this.pessoa_MDataGridView.RowTemplate.Height = 28;
            this.pessoa_MDataGridView.Size = new System.Drawing.Size(966, 303);
            this.pessoa_MDataGridView.TabIndex = 9;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 150;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Nome";
            this.dataGridViewTextBoxColumn2.HeaderText = "Nome";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 150;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Cidade";
            this.dataGridViewTextBoxColumn4.HeaderText = "Cidade";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 150;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Email";
            this.dataGridViewTextBoxColumn5.HeaderText = "Email";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 150;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Data_Nascimento";
            this.dataGridViewTextBoxColumn6.HeaderText = "Data_Nascimento";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 150;
            // 
            // pessoaMBindingSource
            // 
            this.pessoaMBindingSource.DataMember = "Pessoa_M";
            this.pessoaMBindingSource.DataSource = this.db_250652DataSet;
            // 
            // formConsPessoas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1197, 714);
            this.Controls.Add(this.pessoa_MDataGridView);
            this.Controls.Add(this.cmbBuscar);
            this.Controls.Add(this.cmbColuna);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buscar);
            this.Controls.Add(this.consultar);
            this.Name = "formConsPessoas";
            this.Text = "formConsPessoas";
            this.Load += new System.EventHandler(this.formConsPessoas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Agenda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.db_250652DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoa_MBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoa_MDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pessoaMBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Dados.DataSet_Agenda dataSet_Agenda;
        private System.Windows.Forms.Label consultar;
        private System.Windows.Forms.Label buscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.ComboBox cmbColuna;
        private System.Windows.Forms.ComboBox cmbBuscar;
        private System.Windows.Forms.BindingSource pessoaBindingSource;
        private Dados.DataSet_AgendaTableAdapters.PessoaTableAdapter pessoaTableAdapter;
        private db_250652DataSet db_250652DataSet;
        private System.Windows.Forms.BindingSource pessoa_MBindingSource;
        private db_250652DataSetTableAdapters.Pessoa_MTableAdapter pessoa_MTableAdapter;
        private db_250652DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView pessoa_MDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.BindingSource pessoaMBindingSource;
    }
}