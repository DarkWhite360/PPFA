
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmMenu : MaterialForm
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public FrmMenu(IServiceScopeFactory scopeFactory)
        {
            InitializeComponent();

            _scopeFactory = scopeFactory;

            btnPessoa.Click += (s, e) => AbrirFormulario<FrmPessoa>();
            btnPessoaLista.Click += (s, e) => AbrirFormulario<FrmPessoaLista>();

            btnConta.Click += (s, e) => AbrirFormulario<FrmConta>();
            btnContaLista.Click += (s, e) => AbrirFormulario<FrmContaLista>();

            btnFormaPagamento.Click += (s, e) => AbrirFormulario<FrmFormaPagamento>();
            btnFormaPagamentoLista.Click += (s, e) => AbrirFormulario<FrmFormaPagamentoLista>();

            btnMovimentacao.Click += (s, e) => AbrirFormulario<FrmMovimentacao>();
            btnMovimentacaoLista.Click += (s, e) => AbrirFormulario<FrmMovimentacaoLista>();
        }

        private void AbrirFormulario<T>() where T : Form
        {
            using var scope = _scopeFactory.CreateScope();

            using var formulario =
                scope.ServiceProvider.GetRequiredService<T>();

            formulario.ShowDialog(this);
        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}