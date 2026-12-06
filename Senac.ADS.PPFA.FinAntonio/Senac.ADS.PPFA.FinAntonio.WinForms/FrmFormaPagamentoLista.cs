using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmFormaPagamentoLista : MaterialForm
    {
        private readonly IFormaPagamentoRepository _formaPagamentoRepository;

        private List<FormaPagamento> _formasPagamento = new();

        public FrmFormaPagamentoLista(
            IFormaPagamentoRepository formaPagamentoRepository)
        {
            InitializeComponent();

            _formaPagamentoRepository = formaPagamentoRepository;

            Load += FrmFormaPagamentoLista_Load;
        }

        private async void FrmFormaPagamentoLista_Load(object sender, EventArgs e)
        {
            await CarregarFormasPagamentoAsync();
        }

        private async Task CarregarFormasPagamentoAsync()
        {
            try
            {
                _formasPagamento =
                    await _formaPagamentoRepository.ListarTodasAsync();

                txtCodigo.Clear();
                txtDescricao.Clear();
                ckbBaixaSaldoConta.Checked = false;

                ExibirFormasPagamento(_formasPagamento);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar formas de pagamento: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExibirFormasPagamento(
            IEnumerable<FormaPagamento> formasPagamento)
        {
            poisonDataGridView1.Rows.Clear();

            poisonDataGridView1.AllowUserToAddRows = false;
            poisonDataGridView1.AutoGenerateColumns = false;

            foreach (FormaPagamento forma in formasPagamento)
            {
                poisonDataGridView1.Rows.Add(
                    forma.Codigo,
                    forma.Descricao,
                    forma.BaixaSaldoConta ? "Sim" : "Não",
                    forma.Ativo ? "Ativa" : "Inativa"
                );
            }
        }

        private void FiltrarFormasPagamento()
        {
            IEnumerable<FormaPagamento> formasFiltradas = _formasPagamento;

            if (int.TryParse(txtCodigo.Text.Trim(), out int codigo))
            {
                formasFiltradas = formasFiltradas
                    .Where(f => f.Codigo == codigo);
            }

            string descricao = txtDescricao.Text.Trim();

            if (!string.IsNullOrWhiteSpace(descricao))
            {
                formasFiltradas = formasFiltradas
                    .Where(f => f.Descricao.Contains(
                        descricao,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (ckbBaixaSaldoConta.Checked)
            {
                formasFiltradas = formasFiltradas
                    .Where(f => f.BaixaSaldoConta);
            }

            ExibirFormasPagamento(formasFiltradas);
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarFormasPagamento();
        }
    }
}