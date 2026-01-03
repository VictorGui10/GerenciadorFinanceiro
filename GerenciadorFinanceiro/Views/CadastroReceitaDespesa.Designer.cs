namespace GerenciadorFinanceiro
{
    partial class CadastroReceitaDespesa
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cb_tipodesprec = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cb_categoriaescol = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txb_valor = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_salvar = new Guna.UI2.WinForms.Guna2Button();
            this.btn_excluir = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_editar = new Guna.UI2.WinForms.Guna2Button();
            this.cb_periodo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dt_data = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btn_voltar = new Guna.UI2.WinForms.Guna2Button();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtgrid1 = new Guna.UI2.WinForms.Guna2DataGridView();
            this.data = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idlancamentoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoriaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valoresCadastradosDTOBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.valoresCadastradosDTOBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgrid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.valoresCadastradosDTOBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.valoresCadastradosDTOBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // cb_tipodesprec
            // 
            this.cb_tipodesprec.BackColor = System.Drawing.Color.Transparent;
            this.cb_tipodesprec.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cb_tipodesprec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_tipodesprec.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_tipodesprec.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_tipodesprec.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_tipodesprec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cb_tipodesprec.ItemHeight = 30;
            this.cb_tipodesprec.Location = new System.Drawing.Point(188, 42);
            this.cb_tipodesprec.Name = "cb_tipodesprec";
            this.cb_tipodesprec.Size = new System.Drawing.Size(106, 36);
            this.cb_tipodesprec.TabIndex = 3;
            // 
            // cb_categoriaescol
            // 
            this.cb_categoriaescol.BackColor = System.Drawing.Color.Transparent;
            this.cb_categoriaescol.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cb_categoriaescol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_categoriaescol.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_categoriaescol.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_categoriaescol.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_categoriaescol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cb_categoriaescol.ItemHeight = 30;
            this.cb_categoriaescol.Location = new System.Drawing.Point(15, 42);
            this.cb_categoriaescol.Name = "cb_categoriaescol";
            this.cb_categoriaescol.Size = new System.Drawing.Size(167, 36);
            this.cb_categoriaescol.TabIndex = 4;
            this.cb_categoriaescol.SelectedIndexChanged += new System.EventHandler(this.cb_categoriaescol_SelectedIndexChanged);
            // 
            // txb_valor
            // 
            this.txb_valor.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_valor.DefaultText = "";
            this.txb_valor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_valor.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_valor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_valor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_valor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_valor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txb_valor.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_valor.Location = new System.Drawing.Point(724, 42);
            this.txb_valor.Name = "txb_valor";
            this.txb_valor.PlaceholderText = "";
            this.txb_valor.SelectedText = "";
            this.txb_valor.Size = new System.Drawing.Size(118, 36);
            this.txb_valor.TabIndex = 5;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(188, 21);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(31, 15);
            this.guna2HtmlLabel1.TabIndex = 6;
            this.guna2HtmlLabel1.Text = "TIPO:";
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(15, 21);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(68, 15);
            this.guna2HtmlLabel2.TabIndex = 7;
            this.guna2HtmlLabel2.Text = "CATEGORIA:";
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(724, 21);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(42, 15);
            this.guna2HtmlLabel3.TabIndex = 8;
            this.guna2HtmlLabel3.Text = "VALOR:";
            // 
            // btn_salvar
            // 
            this.btn_salvar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_salvar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_salvar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_salvar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_salvar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_salvar.ForeColor = System.Drawing.Color.White;
            this.btn_salvar.Location = new System.Drawing.Point(857, 42);
            this.btn_salvar.Name = "btn_salvar";
            this.btn_salvar.Size = new System.Drawing.Size(72, 36);
            this.btn_salvar.TabIndex = 9;
            this.btn_salvar.Text = "SALVAR";
            this.btn_salvar.Click += new System.EventHandler(this.btn_salvar_Click);
            // 
            // btn_excluir
            // 
            this.btn_excluir.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_excluir.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_excluir.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_excluir.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_excluir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_excluir.ForeColor = System.Drawing.Color.White;
            this.btn_excluir.Location = new System.Drawing.Point(935, 42);
            this.btn_excluir.Name = "btn_excluir";
            this.btn_excluir.Size = new System.Drawing.Size(73, 36);
            this.btn_excluir.TabIndex = 10;
            this.btn_excluir.Text = "EXCLUIR";
            this.btn_excluir.Click += new System.EventHandler(this.btn_excluir_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Panel1.Controls.Add(this.btn_editar);
            this.guna2Panel1.Controls.Add(this.cb_periodo);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel5);
            this.guna2Panel1.Controls.Add(this.dt_data);
            this.guna2Panel1.Controls.Add(this.btn_voltar);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel4);
            this.guna2Panel1.Controls.Add(this.btn_excluir);
            this.guna2Panel1.Controls.Add(this.cb_tipodesprec);
            this.guna2Panel1.Controls.Add(this.btn_salvar);
            this.guna2Panel1.Controls.Add(this.cb_categoriaescol);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel3);
            this.guna2Panel1.Controls.Add(this.txb_valor);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel2);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel1);
            this.guna2Panel1.Location = new System.Drawing.Point(12, 12);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1175, 120);
            this.guna2Panel1.TabIndex = 11;
            // 
            // btn_editar
            // 
            this.btn_editar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_editar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_editar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_editar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_editar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_editar.ForeColor = System.Drawing.Color.White;
            this.btn_editar.Location = new System.Drawing.Point(1014, 42);
            this.btn_editar.Name = "btn_editar";
            this.btn_editar.Size = new System.Drawing.Size(72, 36);
            this.btn_editar.TabIndex = 18;
            this.btn_editar.Text = "EDITAR";
            this.btn_editar.Click += new System.EventHandler(this.btn_editar_Click);
            // 
            // cb_periodo
            // 
            this.cb_periodo.BackColor = System.Drawing.Color.Transparent;
            this.cb_periodo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cb_periodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_periodo.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_periodo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cb_periodo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_periodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cb_periodo.ItemHeight = 30;
            this.cb_periodo.Location = new System.Drawing.Point(559, 42);
            this.cb_periodo.Name = "cb_periodo";
            this.cb_periodo.Size = new System.Drawing.Size(139, 36);
            this.cb_periodo.TabIndex = 17;
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(559, 21);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(52, 15);
            this.guna2HtmlLabel5.TabIndex = 16;
            this.guna2HtmlLabel5.Text = "PERIODO";
            // 
            // dt_data
            // 
            this.dt_data.Animated = true;
            this.dt_data.AutoRoundedCorners = true;
            this.dt_data.BackColor = System.Drawing.Color.Transparent;
            this.dt_data.Checked = true;
            this.dt_data.FillColor = System.Drawing.Color.Teal;
            this.dt_data.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dt_data.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dt_data.Location = new System.Drawing.Point(300, 42);
            this.dt_data.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dt_data.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dt_data.Name = "dt_data";
            this.dt_data.Size = new System.Drawing.Size(243, 36);
            this.dt_data.TabIndex = 12;
            this.dt_data.Value = new System.DateTime(2025, 8, 27, 21, 36, 33, 819);
            // 
            // btn_voltar
            // 
            this.btn_voltar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_voltar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_voltar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_voltar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_voltar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_voltar.ForeColor = System.Drawing.Color.White;
            this.btn_voltar.Location = new System.Drawing.Point(1092, 42);
            this.btn_voltar.Name = "btn_voltar";
            this.btn_voltar.Size = new System.Drawing.Size(72, 36);
            this.btn_voltar.TabIndex = 13;
            this.btn_voltar.Text = "VOLTAR";
            this.btn_voltar.Click += new System.EventHandler(this.btn_voltar_Click);
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(300, 21);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(35, 15);
            this.guna2HtmlLabel4.TabIndex = 12;
            this.guna2HtmlLabel4.Text = "DATA:";
            // 
            // dtgrid1
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(223)))), ((int)(((byte)(251)))));
            this.dtgrid1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgrid1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgrid1.AutoGenerateColumns = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgrid1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dtgrid1.ColumnHeadersHeight = 15;
            this.dtgrid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dtgrid1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idlancamentoDataGridViewTextBoxColumn,
            this.tipoDataGridViewTextBoxColumn,
            this.categoriaDataGridViewTextBoxColumn,
            this.valorDataGridViewTextBoxColumn,
            this.data});
            this.dtgrid1.DataSource = this.valoresCadastradosDTOBindingSource1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(185)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgrid1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgrid1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dtgrid1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.dtgrid1.Location = new System.Drawing.Point(12, 157);
            this.dtgrid1.Name = "dtgrid1";
            this.dtgrid1.ReadOnly = true;
            this.dtgrid1.RowHeadersVisible = false;
            this.dtgrid1.Size = new System.Drawing.Size(1175, 281);
            this.dtgrid1.TabIndex = 12;
            this.dtgrid1.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Blue;
            this.dtgrid1.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(223)))), ((int)(((byte)(251)))));
            this.dtgrid1.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dtgrid1.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dtgrid1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dtgrid1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dtgrid1.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dtgrid1.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.dtgrid1.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(242)))));
            this.dtgrid1.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dtgrid1.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtgrid1.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dtgrid1.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dtgrid1.ThemeStyle.HeaderStyle.Height = 15;
            this.dtgrid1.ThemeStyle.ReadOnly = true;
            this.dtgrid1.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.dtgrid1.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgrid1.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtgrid1.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dtgrid1.ThemeStyle.RowsStyle.Height = 22;
            this.dtgrid1.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(185)))), ((int)(((byte)(246)))));
            this.dtgrid1.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            // 
            // data
            // 
            this.data.DataPropertyName = "data";
            this.data.HeaderText = "DATA:";
            this.data.Name = "data";
            this.data.ReadOnly = true;
            // 
            // idlancamentoDataGridViewTextBoxColumn
            // 
            this.idlancamentoDataGridViewTextBoxColumn.DataPropertyName = "Idlancamento";
            this.idlancamentoDataGridViewTextBoxColumn.HeaderText = "Idlancamento";
            this.idlancamentoDataGridViewTextBoxColumn.Name = "idlancamentoDataGridViewTextBoxColumn";
            this.idlancamentoDataGridViewTextBoxColumn.ReadOnly = true;
            this.idlancamentoDataGridViewTextBoxColumn.Visible = false;
            // 
            // tipoDataGridViewTextBoxColumn
            // 
            this.tipoDataGridViewTextBoxColumn.DataPropertyName = "tipo";
            this.tipoDataGridViewTextBoxColumn.HeaderText = "TIPO:";
            this.tipoDataGridViewTextBoxColumn.Name = "tipoDataGridViewTextBoxColumn";
            this.tipoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // categoriaDataGridViewTextBoxColumn
            // 
            this.categoriaDataGridViewTextBoxColumn.DataPropertyName = "categoria";
            this.categoriaDataGridViewTextBoxColumn.HeaderText = "CATEGORIA:";
            this.categoriaDataGridViewTextBoxColumn.Name = "categoriaDataGridViewTextBoxColumn";
            this.categoriaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // valorDataGridViewTextBoxColumn
            // 
            this.valorDataGridViewTextBoxColumn.DataPropertyName = "valor";
            this.valorDataGridViewTextBoxColumn.HeaderText = "VALOR:";
            this.valorDataGridViewTextBoxColumn.Name = "valorDataGridViewTextBoxColumn";
            this.valorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // valoresCadastradosDTOBindingSource1
            // 
            this.valoresCadastradosDTOBindingSource1.DataSource = typeof(GerenciadorFinanceiro.DTOS.ValoresCadastradosDTO);
            // 
            // valoresCadastradosDTOBindingSource
            // 
            this.valoresCadastradosDTOBindingSource.DataSource = typeof(GerenciadorFinanceiro.DTOS.ValoresCadastradosDTO);
            // 
            // CadastroReceitaDespesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 450);
            this.Controls.Add(this.dtgrid1);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "CadastroReceitaDespesa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CadastroReceitaDespesa";
            this.Load += new System.EventHandler(this.CadastroReceitaDespesa_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgrid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.valoresCadastradosDTOBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.valoresCadastradosDTOBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2ComboBox cb_tipodesprec;
        private Guna.UI2.WinForms.Guna2ComboBox cb_categoriaescol;
        private Guna.UI2.WinForms.Guna2TextBox txb_valor;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2Button btn_salvar;
        private Guna.UI2.WinForms.Guna2Button btn_excluir;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2Button btn_voltar;
        private Guna.UI2.WinForms.Guna2DateTimePicker dt_data;
        private Guna.UI2.WinForms.Guna2DataGridView dtgrid1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource valoresCadastradosDTOBindingSource;
        private System.Windows.Forms.BindingSource valoresCadastradosDTOBindingSource1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2ComboBox cb_periodo;
        private Guna.UI2.WinForms.Guna2Button btn_editar;
        private System.Windows.Forms.DataGridViewTextBoxColumn idlancamentoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoriaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn data;
    }
}