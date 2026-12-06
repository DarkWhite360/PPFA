using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;
using System.Linq;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmContaLista : MaterialForm
    {

        private readonly IContaRepository _contaRepository;

        private List<Conta> _contas = new List<Conta>();

        public FrmContaLista(IContaRepository contaRepository)
        {
            InitializeComponent();

            _contaRepository = contaRepository;

            Load += FrmContaLista_Load;
        }

        private async void FrmContaLista_Load(object sender, EventArgs e)
        {
            await CarregarContasAsync();
        }

        private async Task CarregarContasAsync()
        {
            try
            {
                _contas = await _contaRepository.ListarTodasAsync();

                txtCodigo.Clear();
                txtDescricao.Clear();
                txtAgencia.Clear();
                txtConta.Clear();
                txtDigito.Clear();

                ExibirContas(_contas);

                cboStatus.Items.Clear();

                cboStatus.Items.AddRange(new object[]
                {
                    "Todos",
                    "Ativas",
                    "Inativas"
                });

                cboStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar as contas: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExibirContas(IEnumerable<Conta> contas)
        {
            poisonDataGridView1.Rows.Clear();

            poisonDataGridView1.AllowUserToAddRows = false;
            poisonDataGridView1.AutoGenerateColumns = false;

            foreach (Conta conta in contas)
            {
                poisonDataGridView1.Rows.Add(
                    conta.Codigo,
                    conta.Pessoa?.Nome,
                    conta.Descricao,
                    conta.Agencia,
                    conta.ContaNumero,
                    conta.DigitoVerificador,
                    conta.InstituicaoFinanceira,
                    conta.Ativo ? "Ativa" : "Inativa"
                );
            }
        }

        private void FiltrarContas()
        {
            IEnumerable<Conta> contasFiltradas = _contas;

            if (int.TryParse(txtCodigo.Text.Trim(), out int codigo))
            {
                contasFiltradas = contasFiltradas
                    .Where(c => c.Codigo == codigo);
            }

            string descricao = txtDescricao.Text.Trim();

            if (!string.IsNullOrWhiteSpace(descricao))
            {
                contasFiltradas = contasFiltradas
                    .Where(c => c.Descricao.Contains(
                        descricao,
                        StringComparison.OrdinalIgnoreCase));
            }

            string agencia = new string(
                txtAgencia.Text.Where(char.IsDigit).ToArray());

            if (!string.IsNullOrWhiteSpace(agencia))
            {
                contasFiltradas = contasFiltradas
                    .Where(c => c.Agencia.StartsWith(agencia));
            }

            string numeroConta = new string(
                txtConta.Text.Where(char.IsDigit).ToArray());

            if (!string.IsNullOrWhiteSpace(numeroConta))
            {
                contasFiltradas = contasFiltradas
                    .Where(c => c.ContaNumero.StartsWith(numeroConta));
            }

            string digito = new string(
                txtDigito.Text.Where(char.IsDigit).ToArray());

            if (!string.IsNullOrWhiteSpace(digito))
            {
                contasFiltradas = contasFiltradas
                    .Where(c => c.DigitoVerificador.StartsWith(digito));
            }

            if (cboStatus.SelectedItem?.ToString() == "Ativas")
            {
                contasFiltradas = contasFiltradas
                    .Where(c => c.Ativo);
            }
            else if (cboStatus.SelectedItem?.ToString() == "Inativas")
            {
                contasFiltradas = contasFiltradas
                    .Where(c => !c.Ativo);
            }

            ExibirContas(contasFiltradas);
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarContas();
        }

    }
}
