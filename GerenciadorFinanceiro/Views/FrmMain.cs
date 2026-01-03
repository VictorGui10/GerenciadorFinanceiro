using System;
using System.Drawing;
using System.Windows.Forms;

namespace GerenciadorFinanceiro.Forms
{
    public partial class FrmMain : Form
    {
        private Guna.UI2.WinForms.Guna2Panel painelCentral;

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            CriarSidebar();
            CriarPainelCentral();
            AbrirDashboard(); // Dashboard aparece automaticamente
        }

        // ===================== Painel central =====================
        private void CriarPainelCentral()
        {
            painelCentral = new Guna.UI2.WinForms.Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White
            };
            this.Controls.Add(painelCentral);
            this.Controls.SetChildIndex(painelCentral, 0); // atrás do sidebar
        }

        private void AbrirFormNoPainel(Form form)
        {
            painelCentral.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            painelCentral.Controls.Add(form);
            painelCentral.Tag = form;
            form.Show();
        }

        private void AbrirDashboard()
        {
            var dashboard = new Dashboard();
            AbrirFormNoPainel(dashboard);
        }

        // ===================== Sidebar =====================
        private void CriarSidebar()
        {
            var sidebar = new Guna.UI2.WinForms.Guna2Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                FillColor = Color.FromArgb(45, 45, 60)
            };
            this.Controls.Add(sidebar);

            CriarBotaoSidebar(sidebar, "📊 Dashboard", null, Dashboard_Click);
            CriarBotaoSidebar(sidebar, "💰 Receita/Despesa", null, ReceitaDespesa_Click);
            CriarBotaoSidebar(sidebar, "🗂 Categorias", null, Categorias_Click);
            CriarBotaoSidebar(sidebar, "📈 Relatórios", null, Relatorios_Click);
            CriarBotaoSidebar(sidebar, "⚙️ Configurações", null, Config_Click);
        }

        private void CriarBotaoSidebar(Control parent, string texto, Image icone, EventHandler evento)
        {
            var botao = new Guna.UI2.WinForms.Guna2Button
            {
                Text = texto,
                Image = icone,
                ImageAlign = HorizontalAlignment.Left,
                TextAlign = HorizontalAlignment.Left,
                Dock = DockStyle.Top,
                Height = 50,
                FillColor = Color.FromArgb(45, 45, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 5
            };

            botao.HoverState.FillColor = Color.FromArgb(70, 70, 100);
            botao.Click += evento;

            parent.Controls.Add(botao);
            parent.Controls.SetChildIndex(botao, 0); // mantém ordem
        }

        // ===================== Eventos dos botões =====================
        private void Dashboard_Click(object sender, EventArgs e)
        {
            AbrirDashboard(); // Dashboard no painel
        }

        private void ReceitaDespesa_Click(object sender, EventArgs e)
        {
            var cadastro = new CadastroReceitaDespesa();
            cadastro.ShowDialog(); // abre modal normal
        }

        private void Categorias_Click(object sender, EventArgs e)
        {
            var categoria = new CadastrarCategoria();
            categoria.ShowDialog(); // abre modal normal
        }

        private void Relatorios_Click(object sender, EventArgs e)
        {
            var relatorios = new RelatoriosForm();
            relatorios.ShowDialog(); // abre modal normal
        }

        private void Config_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Abrir Configurações");
        }
    }
}
