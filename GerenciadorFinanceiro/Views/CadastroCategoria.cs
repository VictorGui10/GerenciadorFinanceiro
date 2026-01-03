using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using GerenciadorFinanceiro.DTOS;

namespace GerenciadorFinanceiro.Forms
{
    public class CadastrarCategoria : Form
    {
        private readonly GerenciadorFinanceiro.DTOS.Gerenciador gerenciador;

        public CadastrarCategoria()
        {
            gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Configurações do Form
            this.Text = "Cadastro de Categoria";
            this.BackColor = Color.FromArgb(40, 40, 55);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Width = 400;
            this.Height = 250;

            // Label Categoria
            var lblCategoria = new Label
            {
                Text = "Categoria",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };
            this.Controls.Add(lblCategoria);

            // TextBox Categoria
            var txb_categoria = new Guna2TextBox
            {
                Name = "txb_categoria",
                PlaceholderText = "Digite a categoria",
                Location = new Point(30, 55),
                Width = 320,
                BorderRadius = 8,
                FillColor = Color.FromArgb(50, 50, 70),
                ForeColor = Color.White,
                PlaceholderForeColor = Color.LightGray
            };
            this.Controls.Add(txb_categoria);

            // Label Tipo
            var lblTipo = new Label
            {
                Text = "Tipo",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 95),
                AutoSize = true
            };
            this.Controls.Add(lblTipo);

            // TextBox Tipo
            var txbtipo = new Guna2TextBox
            {
                Name = "txbtipo",
                PlaceholderText = "Digite o tipo (Ex: Receita / Despesa)",
                Location = new Point(30, 120),
                Width = 320,
                BorderRadius = 8,
                FillColor = Color.FromArgb(50, 50, 70),
                ForeColor = Color.White,
                PlaceholderForeColor = Color.LightGray
            };
            this.Controls.Add(txbtipo);

            // Botão Salvar
            var btn_salvar = new Guna2Button
            {
                Text = "Salvar Categoria",
                Location = new Point(30, 170),
                Width = 320,
                Height = 40,
                BorderRadius = 8,
                FillColor = Color.FromArgb(100, 100, 150),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
            };
            btn_salvar.HoverState.FillColor = Color.FromArgb(120, 120, 180);
            this.Controls.Add(btn_salvar);

            // Evento do botão
            btn_salvar.Click += (s, e) =>
            {
                string categoria = txb_categoria.Text.Trim();
                string tipo = txbtipo.Text.Trim();

                if (string.IsNullOrEmpty(categoria) || string.IsNullOrEmpty(tipo))
                {
                    MessageBox.Show(
                        "Impossível salvar vazio, insira alguma categoria!",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                try
                {
                    gerenciador.CadastroCategoria(categoria, tipo);
                    MessageBox.Show(
                        "Categoria salva com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Limpar campos
                    txb_categoria.Clear();
                    txbtipo.Clear();
                    txb_categoria.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Erro ao salvar categoria: {ex.Message}",
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            };
        }
    }
}