using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GerenciadorFinanceiro.Forms
{
    public partial class Dashboard : Form
    {
        private Label lblSaldo;
        private Label lblReceitas;
        private Label lblDespesas;
        private Label lblDiferenca;
        private Chart chartCategorias;

        public Dashboard()
        {
            InitializeComponent();
            chartCategorias = new Chart();
            CriarLayout();
        }

        private void CriarLayout()
        {
            // ===== Fundo com gradiente =====
            this.Paint += (s, e) =>
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(this.ClientRectangle,
                    Color.White, Color.LightGray, 90F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            this.Dock = DockStyle.Fill;

            // ===== TableLayoutPanel principal =====
            var tabela = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1
            };
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));   // Saldo
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));  // Cards
            tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Gráfico
            this.Controls.Add(tabela);

            // ===== HEADER SALDO =====
            lblSaldo = new Label
            {
                Text = "Saldo Atual: R$ 0,00",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.Green,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            tabela.Controls.Add(lblSaldo, 0, 0);

            // ===== CARDS =====
            FlowLayoutPanel painelCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.LeftToRight
            };
            tabela.Controls.Add(painelCards, 0, 1);

            // Criando cards com ícones
            lblReceitas = CriarCardPremium("Receitas", Color.SeaGreen, "💰", painelCards);
            lblDespesas = CriarCardPremium("Despesas", Color.IndianRed, "🛒", painelCards);
            lblDiferenca = CriarCardPremium("Diferença", Color.DodgerBlue, "📊", painelCards);

            // ===== GRÁFICO =====
            chartCategorias.Dock = DockStyle.Fill;
            tabela.Controls.Add(chartCategorias, 0, 2);

            this.Load += Dashboard_Load;
        }

        private Label CriarCardPremium(string titulo, Color cor, string icone, FlowLayoutPanel container)
        {
            var painel = new Guna2Panel
            {
                Width = 220,
                Height = 140,
                BorderRadius = 20,
                FillColor = cor,
                Margin = new Padding(10),
                ShadowDecoration = { Enabled = true, BorderRadius = 20, Depth = 15 },
                Cursor = Cursors.Hand
            };

            // Hover efeito
            painel.MouseEnter += (s, e) =>
            {
                painel.FillColor = ControlPaint.Light(cor);
                painel.ShadowDecoration.Depth = 25;
            };
            painel.MouseLeave += (s, e) =>
            {
                painel.FillColor = cor;
                painel.ShadowDecoration.Depth = 15;
            };

            // Label de ícone
            var lblIcon = new Label
            {
                Text = icone,
                Font = new Font("Segoe UI", 20),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Label título
            var lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Label valor
            var lblValor = new Label
            {
                Text = "R$ 0,00",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            painel.Controls.Add(lblValor);
            painel.Controls.Add(lblTitulo);
            painel.Controls.Add(lblIcon);

            container.Controls.Add(painel);

            return lblValor;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            CarregarDashboard();
            EstilizarGraficoPremium();
        }

        private void CarregarDashboard()
        {
            GerenciadorFinanceiro.DTOS.Gerenciador ger = new GerenciadorFinanceiro.DTOS.Gerenciador();

            decimal totalReceitas = ger.ObterTotalReceitas();
            decimal totalDespesas = ger.ObterTotalDespesas();
            decimal diferenca = totalReceitas - totalDespesas;

            lblReceitas.Text = $"R$ {totalReceitas:N2}";
            lblDespesas.Text = $"R$ {totalDespesas:N2}";
            lblDiferenca.Text = $"R$ {diferenca:N2}";
            lblSaldo.Text = $"Saldo Atual: R$ {diferenca:N2}";
            lblSaldo.ForeColor = diferenca >= 0 ? Color.Green : Color.Red;

            // GRÁFICO
            chartCategorias.Series.Clear();
            chartCategorias.ChartAreas.Clear();
            ChartArea area = new ChartArea();
            chartCategorias.ChartAreas.Add(area);

            Series serie = new Series("Categorias")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                ToolTip = "#VALX: R$ #VALY"
            };

            var valoresCategorias = ger.ObterValoresPorCategoria();
            foreach (var cat in valoresCategorias)
            {
                serie.Points.AddXY(cat.Key, cat.Value);
            }

            chartCategorias.Series.Add(serie);
        }

        private void EstilizarGraficoPremium()
        {
            chartCategorias.Palette = ChartColorPalette.BrightPastel;
            chartCategorias.BackColor = Color.Transparent;
            chartCategorias.ChartAreas[0].BackColor = Color.Transparent;
            chartCategorias.Legends.Clear();

            Legend legenda = new Legend
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            chartCategorias.Legends.Add(legenda);

            chartCategorias.Series[0].Font = new Font("Segoe UI", 10, FontStyle.Bold);
            chartCategorias.Series[0].LabelBackColor = Color.Transparent;
        }
    }
}