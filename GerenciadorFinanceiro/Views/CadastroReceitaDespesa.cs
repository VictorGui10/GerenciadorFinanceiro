using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapper;
using GerenciadorFinanceiro.Forms;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Org.BouncyCastle.Bcpg.Sig;

namespace GerenciadorFinanceiro
{
    public partial class CadastroReceitaDespesa : Form
    {
        private Guna2BorderlessForm borderlessForm;
        private Guna2ShadowForm shadowForm;
        private Guna2AnimateWindow animateWindow;
        public CadastroReceitaDespesa()
        {
            InitializeComponent();
            borderlessForm = new Guna2BorderlessForm();
            borderlessForm.ContainerControl = this;
            borderlessForm.BorderRadius = 20;
            borderlessForm.TransparentWhileDrag = true;

            // Sombra
            shadowForm = new Guna2ShadowForm();
            shadowForm.SetShadowForm(this);

            // Animação na abertura
            animateWindow = new Guna2AnimateWindow();
            animateWindow.TargetForm = this;
            animateWindow.AnimationType = Guna2AnimateWindow.AnimateWindowType.AW_BLEND;
        }

        private void ConfigurarGrid()
        {
            // Seleção múltipla
            dtgrid1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgrid1.MultiSelect = true;

            // Estilo
            dtgrid1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgrid1.RowTemplate.Height = 35;

            // Cabeçalho
            dtgrid1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(100, 88, 255);
            dtgrid1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dtgrid1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgrid1.EnableHeadersVisualStyles = false;

            //🔹 Aumentar altura do cabeçalho
            dtgrid1.ColumnHeadersHeight = 45;
            dtgrid1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

            // Linhas alternadas
            dtgrid1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 255);

            // Linhas normais
            dtgrid1.DefaultCellStyle.BackColor = Color.White;
            dtgrid1.DefaultCellStyle.ForeColor = Color.Black;
            dtgrid1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dtgrid1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dtgrid1.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Bordas
            dtgrid1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dtgrid1.GridColor = Color.FromArgb(231, 229, 255);
        }


        private void btn_salvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cb_tipodesprec.Text) || string.IsNullOrWhiteSpace(cb_categoriaescol.Text) || string.IsNullOrWhiteSpace(txb_valor.Text))
            {
                MessageBox.Show("Impossível salvar vazio, insira valores!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipoEscolhido = cb_tipodesprec.SelectedItem.ToString();
            string categoriaescolhida = cb_categoriaescol.SelectedItem.ToString();
            DateTime dataescolhida = dt_data.Value;
            string periodoescolhido = cb_periodo.SelectedItem.ToString();
            if (!decimal.TryParse(txb_valor.Text, out decimal valor))
            {
                MessageBox.Show("Valor inválido! Insira um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            GerenciadorFinanceiro.DTOS.Gerenciador gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
            //Gerenciador gerenciador = new Gerenciador();
            gerenciador.SalvarReceitaDesp(tipoEscolhido, categoriaescolhida, dataescolhida, periodoescolhido, valor);

            MessageBox.Show("Categoria salva com sucesso!",
            "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AtualizarGrid();
        }

        private void CadastroReceitaDespesa_Load(object sender, EventArgs e)
        {
            cb_categoriaescol.Items.Clear();
            cb_periodo.Items.Clear();
            cb_tipodesprec.Items.Clear(); // Limpa itens existentes
            cb_tipodesprec.Items.Add("RECEITA");
            cb_tipodesprec.Items.Add("DESPESA");

            var gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
            var listaCategorias = gerenciador.ObterCategorias();
            var periodos = gerenciador.ObterPeriodo();
            cb_categoriaescol.Items.AddRange(listaCategorias.ToArray());
            cb_periodo.Items.AddRange(periodos.ToArray());

            dtgrid1.MultiSelect = true;
            dtgrid1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgrid1.ReadOnly = true;

            // carregar grid inicial
            ConfigurarGrid();
            AtualizarGrid();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AtualizarGrid()
        {
            var gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
            var buscarlista = gerenciador.ObterValores();
            var buscarperiodo = gerenciador.ObterPeriodo();

            dtgrid1.AutoGenerateColumns = true; // garante que vai preencher
            dtgrid1.DataSource = null;          // limpa antes (importante pra refresh)
            dtgrid1.DataSource = buscarlista;   // seta os novos dados
        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {

            if (dtgrid1.SelectedRows.Count > 0)
            {
                
                var confirmar = MessageBox.Show(
                    $"Deseja realmente excluir {dtgrid1.SelectedRows.Count} registro(s)?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmar == DialogResult.Yes)
                {
                    var gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();

                    foreach (DataGridViewRow row in dtgrid1.SelectedRows)
                    {
                        var item = row.DataBoundItem as GerenciadorFinanceiro.DTOS.ValoresCadastradosDTO;
                        if (item != null)
                        {
                            gerenciador.ExcluirReceitaDeps(item.Idlancamento);
                        }
                    }

                    MessageBox.Show("Registros excluídos com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Atualiza grid
                    AtualizarGrid();
                }
            }
        }

        private void btn_exportar_Click(object sender, EventArgs e)
        {
            // Supondo que você tenha um DataGridView chamado dgv
            if (dtgrid1.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados para exportar.");
                return;
            }

            var sb = new StringBuilder();

            // Cabeçalho
            var headers = dtgrid1.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
            sb.AppendLine(string.Join(";", headers));

            // Linhas
            foreach (DataGridViewRow row in dtgrid1.Rows)
            {
                if (row.IsNewRow) continue;

                var cells = row.Cells.Cast<DataGridViewCell>().Select(cell =>
                {
                    if (cell.Value == null) return "";

                    var value = cell.Value.ToString();

                    // Número decimal
                    if (decimal.TryParse(value, out decimal num))
                        return num.ToString("N2", CultureInfo.GetCultureInfo("pt-BR")); // 1056,05

                    // Data
                    if (DateTime.TryParse(value, out DateTime dt))
                        return dt.ToString("dd/MM/yyyy"); // só a data

                    // Texto: remove ; para não quebrar o CSV
                    return value.Replace(";", "");
                });

                sb.AppendLine(string.Join(";", cells));
            }

            // Salvar arquivo
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV|*.csv";
                sfd.FileName = "exportacao.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Exportação concluída!");
                }

            }
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (dtgrid1.SelectedRows.Count > 0)
            {
                var confirmar = MessageBox.Show(
                    $"Deseja realmente atualizar este registro?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmar == DialogResult.Yes)
                {
                    var gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();

                    foreach (DataGridViewRow row in dtgrid1.SelectedRows)
                    {
                        var item = row.DataBoundItem as GerenciadorFinanceiro.DTOS.ValoresCadastradosDTO;
                        if (item != null)
                        {
                            gerenciador.AtualizandoRegistro(item);
                        }
                    }

                    MessageBox.Show("Registros atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    AtualizarGrid();
                }
            }
        }

        private void cb_categoriaescol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_categoriaescol.SelectedItem != null)
            {
                string categoriaSelecionada = cb_categoriaescol.SelectedItem.ToString();

                var gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
                string tipo = gerenciador.BuscarTipoPorCategoria(categoriaSelecionada);

                if (!string.IsNullOrEmpty(tipo))
                {
                    // Se o ComboBox já tiver "RECEITA" e "DESPESA" como opções
                    if (cb_tipodesprec.Items.Contains(tipo))
                    {
                        cb_tipodesprec.SelectedItem = tipo;
                    }
                    else
                    {
                        // fallback: apenas mostra o texto
                        cb_tipodesprec.Text = tipo;
                    }
                }
            }
        }
    }
}
