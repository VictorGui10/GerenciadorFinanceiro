namespace GerenciadorFinanceiro.Forms
{
    partial class CadastroCategoria
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txbtipo = new System.Windows.Forms.TextBox();
            this.btn_salvarcategoria = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txb_categoria = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(12, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(402, 199);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.txbtipo);
            this.panel2.Controls.Add(this.btn_salvarcategoria);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txb_categoria);
            this.panel2.Location = new System.Drawing.Point(32, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(327, 182);
            this.panel2.TabIndex = 5;
            // 
            // txbtipo
            // 
            this.txbtipo.Location = new System.Drawing.Point(109, 101);
            this.txbtipo.Name = "txbtipo";
            this.txbtipo.Size = new System.Drawing.Size(117, 20);
            this.txbtipo.TabIndex = 3;
            // 
            // btn_salvarcategoria
            // 
            this.btn_salvarcategoria.Location = new System.Drawing.Point(131, 146);
            this.btn_salvarcategoria.Name = "btn_salvarcategoria";
            this.btn_salvarcategoria.Size = new System.Drawing.Size(75, 23);
            this.btn_salvarcategoria.TabIndex = 4;
            this.btn_salvarcategoria.Text = "SALVAR";
            this.btn_salvarcategoria.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(134, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "CATEGORIA:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(148, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "TIPO:";
            // 
            // txb_categoria
            // 
            this.txb_categoria.Location = new System.Drawing.Point(109, 43);
            this.txb_categoria.Name = "txb_categoria";
            this.txb_categoria.Size = new System.Drawing.Size(117, 20);
            this.txb_categoria.TabIndex = 2;
        }
            // 
            // CadastroCategoria
            // 

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txbtipo;
        private System.Windows.Forms.TextBox txb_categoria;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_salvarcategoria;
        private System.Windows.Forms.Panel panel2;
    }
}