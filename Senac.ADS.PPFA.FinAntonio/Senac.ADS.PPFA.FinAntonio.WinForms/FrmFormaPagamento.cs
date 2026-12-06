using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmFormaPagamento : MaterialForm
    {
        private readonly IFormaPagamentoRepository _formaPagamentoRepository;

        private FormaPagamento? _formaPagamentoAtual;

        private readonly IServiceScopeFactory _scopeFactory;
        public FrmFormaPagamento(IFormaPagamentoRepository formaPagamentoRepository, IServiceScopeFactory scopeFactory)
        {
            InitializeComponent();

            _formaPagamentoRepository = formaPagamentoRepository;
            _scopeFactory = scopeFactory;

            Load += FrmFormaPagamento_Load;

        }

        private void FrmFormaPagamento_Load(object sender, EventArgs e)
        {
            PrepararNovoCadastro();
        }

        private void PrepararNovoCadastro()
        {
            _formaPagamentoAtual = null;

            txtCodigo.Clear();
            txtDescricao.Clear();

            ckbBaixaSaldoConta.Checked = false;

            txtDescricao.Focus();
        }

        private async Task SalvarFormaPagamentoAsync()
        {
            try
            {
                string descricao = txtDescricao.Text.Trim();

                if (string.IsNullOrWhiteSpace(descricao))
                {
                    MessageBox.Show(
                        "Informe a descrição da forma de pagamento.",
                        "Validação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtDescricao.Focus();
                    return;
                }

                if (_formaPagamentoAtual == null)
                {
                    var formaPagamento = new FormaPagamento
                    {
                        Descricao = descricao,
                        BaixaSaldoConta = ckbBaixaSaldoConta.Checked,
                        Ativo = true
                    };

                    await _formaPagamentoRepository.AdicionarAsync(formaPagamento);

                    _formaPagamentoAtual = formaPagamento;

                    txtCodigo.Text = formaPagamento.Codigo.ToString();

                    MessageBox.Show(
                        "Forma de pagamento cadastrada com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _formaPagamentoAtual.Descricao = descricao;
                    _formaPagamentoAtual.BaixaSaldoConta = ckbBaixaSaldoConta.Checked;

                    await _formaPagamentoRepository.AtualizarAsync(_formaPagamentoAtual);

                    MessageBox.Show(
                        "Forma de pagamento atualizada com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao salvar forma de pagamento: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private async Task InativarFormaPagamentoAsync()
        {
            try
            {
                if (_formaPagamentoAtual == null)
                {
                    MessageBox.Show(
                        "Nenhuma forma de pagamento foi selecionada para inativação.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    $"Deseja realmente inativar a forma de pagamento '{_formaPagamentoAtual.Descricao}'?",
                    "Confirmar inativação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                await _formaPagamentoRepository.InativarAsync(
                    _formaPagamentoAtual.Codigo);

                MessageBox.Show(
                    "Forma de pagamento inativada com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PrepararNovoCadastro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao inativar forma de pagamento: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void btnNovo_Click(object sender, EventArgs e)
        {
            PrepararNovoCadastro();
        }

        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            await SalvarFormaPagamentoAsync();
        }

        private async void btnInativar_Click(object sender, EventArgs e)
        {
            await InativarFormaPagamentoAsync();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            using var scope = _scopeFactory.CreateScope();

            var frmLista = scope.ServiceProvider
                .GetRequiredService<FrmFormaPagamentoLista>();

            frmLista.ShowDialog(this);
        }
    }
}
