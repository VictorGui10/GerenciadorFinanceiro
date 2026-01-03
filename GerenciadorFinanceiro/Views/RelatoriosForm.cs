using Google.Protobuf.WellKnownTypes;
using Guna.UI2.WinForms.Suite;
using Guna.UI2.WinForms;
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

namespace GerenciadorFinanceiro
{
    public partial class RelatoriosForm : Form
    {
        private Guna2BorderlessForm borderlessForm;
        private Guna2ShadowForm shadowForm;
        private Guna2AnimateWindow animateWindow;
        public RelatoriosForm()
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void RelatoriosForm_Load(object sender, EventArgs e)
        {
            var gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
            var listadeperiodos = gerenciador.ObterPeriodo();
            cb_mes.Items.AddRange(listadeperiodos.ToArray());
            ConfigurarGrid();
        }

        private void btn_procurar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(cb_mes.Text))
            {
                MessageBox.Show("Impossível continuar, selecione um mês", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string meseescolhido = cb_mes.SelectedItem.ToString();
            GerenciadorFinanceiro.DTOS.Gerenciador gerenciador = new GerenciadorFinanceiro.DTOS.Gerenciador();
            var relatorio = gerenciador.Relatorio(meseescolhido);
            dt_grid2.DataSource = relatorio;
        }

        private void ConfigurarGrid()
        {
            // Seleção múltipla
            dt_grid2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dt_grid2.MultiSelect = true;

            // Estilo
            dt_grid2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dt_grid2.RowTemplate.Height = 35;

            // Cabeçalho
            dt_grid2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(100, 88, 255);
            dt_grid2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dt_grid2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dt_grid2.EnableHeadersVisualStyles = false;

            //🔹 Aumentar altura do cabeçalho
            dt_grid2.ColumnHeadersHeight = 45;
            dt_grid2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

            // Linhas alternadas
            dt_grid2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 255);

            // Linhas normais
            dt_grid2.DefaultCellStyle.BackColor = Color.White;
            dt_grid2.DefaultCellStyle.ForeColor = Color.Black;
            dt_grid2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dt_grid2.DefaultCellStyle.SelectionForeColor = Color.Black;
            dt_grid2.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Bordas
            dt_grid2.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dt_grid2.GridColor = Color.FromArgb(231, 229, 255);
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            dt_grid2.DataSource = null;
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_exportar_Click(object sender, EventArgs e)
        {
            // Supondo que você tenha um DataGridView chamado dgv
            if (dt_grid2.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados para exportar.");
                return;
            }

            var sb = new StringBuilder();

            // Cabeçalho
            var headers = dt_grid2.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
            sb.AppendLine(string.Join(";", headers));

            // Linhas
            foreach (DataGridViewRow row in dt_grid2.Rows)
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
    }
    
}
