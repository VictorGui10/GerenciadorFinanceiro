namespace GerenciadorFinanceiro
{
    partial class RelatoriosForm
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_mes = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btn_limpar = new Guna.UI2.WinForms.Guna2Button();
            this.btn_procurar = new Guna.UI2.WinForms.Guna2Button();
            this.dt_grid2 = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btn_exportar = new Guna.UI2.WinForms.Guna2Button();
            this.btn_voltar = new Guna.UI2.WinForms.Guna2Button();
            this.idlancamentoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoriaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.relatorioDTOBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.relatoriosFormBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dt_grid2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.relatorioDTOBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.relatoriosFormBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btn_voltar);
            this.panel1.Controls.Add(this.btn_exportar);
            this.panel1.Controls.Add(this.btn_procurar);
            this.panel1.Controls.Add(this.btn_limpar);
            this.panel1.Controls.Add(this.cb_mes);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(775, 91);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "PERIODO:";
            // 
            // cb_mes
            // 
            this.cb_mes.BackColor = System.Drawing.Color.Transparent;
            this.cb_mes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cb_mes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_mes.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_mes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_mes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_mes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cb_mes.ItemHeight = 30;
            this.cb_mes.Location = new System.Drawing.Point(16, 39);
            this.cb_mes.Name = "cb_mes";
            this.cb_mes.Size = new System.Drawing.Size(140, 36);
            this.cb_mes.TabIndex = 1;
            // 
            // btn_limpar
            // 
            this.btn_limpar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_limpar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_limpar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_limpar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_limpar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_limpar.ForeColor = System.Drawing.Color.White;
            this.btn_limpar.Location = new System.Drawing.Point(503, 39);
            this.btn_limpar.Name = "btn_limpar";
            this.btn_limpar.Size = new System.Drawing.Size(88, 34);
            this.btn_limpar.TabIndex = 2;
            this.btn_limpar.Text = "LIMPAR";
            this.btn_limpar.Click += new System.EventHandler(this.btn_limpar_Click);
            // 
            // btn_procurar
            // 
            this.btn_procurar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_procurar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_procurar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_procurar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_procurar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_procurar.ForeColor = System.Drawing.Color.White;
            this.btn_procurar.Location = new System.Drawing.Point(179, 39);
            this.btn_procurar.Name = "btn_procurar";
            this.btn_procurar.Size = new System.Drawing.Size(88, 34);
            this.btn_procurar.TabIndex = 3;
            this.btn_procurar.Text = "PROCURAR";
            this.btn_procurar.Click += new System.EventHandler(this.btn_procurar_Click);
            // 
            // dt_grid2
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dt_grid2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dt_grid2.AutoGenerateColumns = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dt_grid2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dt_grid2.ColumnHeadersHeight = 4;
            this.dt_grid2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dt_grid2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idlancamentoDataGridViewTextBoxColumn,
            this.tipoDataGridViewTextBoxColumn,
            this.categoriaDataGridViewTextBoxColumn,
            this.dataDataGridViewTextBoxColumn,
            this.valorDataGridViewTextBoxColumn});
            this.dt_grid2.DataSource = this.relatorioDTOBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dt_grid2.DefaultCellStyle = dataGridViewCellStyle3;
            this.dt_grid2.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dt_grid2.Location = new System.Drawing.Point(12, 137);
            this.dt_grid2.Name = "dt_grid2";
            this.dt_grid2.RowHeadersVisible = false;
            this.dt_grid2.Size = new System.Drawing.Size(776, 301);
            this.dt_grid2.TabIndex = 2;
            this.dt_grid2.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dt_grid2.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dt_grid2.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dt_grid2.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dt_grid2.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dt_grid2.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dt_grid2.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dt_grid2.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dt_grid2.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dt_grid2.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_grid2.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dt_grid2.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dt_grid2.ThemeStyle.HeaderStyle.Height = 4;
            this.dt_grid2.ThemeStyle.ReadOnly = false;
            this.dt_grid2.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dt_grid2.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dt_grid2.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_grid2.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dt_grid2.ThemeStyle.RowsStyle.Height = 22;
            this.dt_grid2.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dt_grid2.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // btn_exportar
            // 
            this.btn_exportar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_exportar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_exportar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_exportar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_exportar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_exportar.ForeColor = System.Drawing.Color.White;
            this.btn_exportar.Location = new System.Drawing.Point(597, 39);
            this.btn_exportar.Name = "btn_exportar";
            this.btn_exportar.Size = new System.Drawing.Size(88, 34);
            this.btn_exportar.TabIndex = 4;
            this.btn_exportar.Text = "EXPORTAR";
            this.btn_exportar.Click += new System.EventHandler(this.btn_exportar_Click);
            // 
            // btn_voltar
            // 
            this.btn_voltar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_voltar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_voltar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_voltar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_voltar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_voltar.ForeColor = System.Drawing.Color.White;
            this.btn_voltar.Location = new System.Drawing.Point(691, 39);
            this.btn_voltar.Name = "btn_voltar";
            this.btn_voltar.Size = new System.Drawing.Size(79, 34);
            this.btn_voltar.TabIndex = 5;
            this.btn_voltar.Text = "VOLTAR";
            this.btn_voltar.Click += new System.EventHandler(this.btn_voltar_Click);
            // 
            // idlancamentoDataGridViewTextBoxColumn
            // 
            this.idlancamentoDataGridViewTextBoxColumn.DataPropertyName = "Idlancamento";
            this.idlancamentoDataGridViewTextBoxColumn.HeaderText = "Idlancamento";
            this.idlancamentoDataGridViewTextBoxColumn.Name = "idlancamentoDataGridViewTextBoxColumn";
            // 
            // tipoDataGridViewTextBoxColumn
            // 
            this.tipoDataGridViewTextBoxColumn.DataPropertyName = "tipo";
            this.tipoDataGridViewTextBoxColumn.HeaderText = "tipo";
            this.tipoDataGridViewTextBoxColumn.Name = "tipoDataGridViewTextBoxColumn";
            // 
            // categoriaDataGridViewTextBoxColumn
            // 
            this.categoriaDataGridViewTextBoxColumn.DataPropertyName = "categoria";
            this.categoriaDataGridViewTextBoxColumn.HeaderText = "categoria";
            this.categoriaDataGridViewTextBoxColumn.Name = "categoriaDataGridViewTextBoxColumn";
            // 
            // dataDataGridViewTextBoxColumn
            // 
            this.dataDataGridViewTextBoxColumn.DataPropertyName = "data";
            this.dataDataGridViewTextBoxColumn.HeaderText = "data";
            this.dataDataGridViewTextBoxColumn.Name = "dataDataGridViewTextBoxColumn";
            // 
            // valorDataGridViewTextBoxColumn
            // 
            this.valorDataGridViewTextBoxColumn.DataPropertyName = "valor";
            this.valorDataGridViewTextBoxColumn.HeaderText = "valor";
            this.valorDataGridViewTextBoxColumn.Name = "valorDataGridViewTextBoxColumn";
            // 
            // relatorioDTOBindingSource
            // 
            this.relatorioDTOBindingSource.DataSource = typeof(GerenciadorFinanceiro.DTOS.RelatorioDTO);
            // 
            // relatoriosFormBindingSource
            // 
            this.relatoriosFormBindingSource.DataSource = typeof(GerenciadorFinanceiro.RelatoriosForm);
            // 
            // RelatoriosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dt_grid2);
            this.Controls.Add(this.panel1);
            this.Name = "RelatoriosForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.RelatoriosForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dt_grid2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.relatorioDTOBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.relatoriosFormBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button btn_procurar;
        private Guna.UI2.WinForms.Guna2Button btn_limpar;
        private Guna.UI2.WinForms.Guna2ComboBox cb_mes;
        private Guna.UI2.WinForms.Guna2DataGridView dt_grid2;
        private System.Windows.Forms.BindingSource relatoriosFormBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn idlancamentoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoriaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource relatorioDTOBindingSource;
        private Guna.UI2.WinForms.Guna2Button btn_voltar;
        private Guna.UI2.WinForms.Guna2Button btn_exportar;
    }
}

