using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;
using Senac.ADS.PPFA.FinAntonio.WinForms;
using System.Globalization;
using System.Linq;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmConta : MaterialForm
    {
        private readonly IContaRepository _contaRepository;
        private readonly IPessoaRepository _pessoaRepository;

        private readonly IServiceScopeFactory _scopeFactory;
        private Conta? _contaAtual;
        public FrmConta(IContaRepository contaRepository, IPessoaRepository pessoaRepository, IServiceScopeFactory scopeFactory)
        {
            InitializeComponent();

            _contaRepository = contaRepository;
            _pessoaRepository = pessoaRepository;
            _scopeFactory = scopeFactory;

            Load += FrmConta_Load;
            btnNovo.Click += btnNovo_Click;
            btnInativar.Click += btnInativar_Click;
        }

        private async void FrmConta_Load(object sender, EventArgs e)
        {
            await CarregarDadosIniciaisAsync();
        }


        private async Task CarregarDadosIniciaisAsync()
        {
            try
            {
                await CarregarPessoasAsync();

                CarregarInstituicoes();

                PrepararNovoCadastro();

                cboPessoa.SelectedIndex = -1;
                cboInstituicao.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar os dados iniciais: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task CarregarPessoasAsync()
        {
            List<Pessoa> pessoas = await _pessoaRepository.ListarAtivasAsync();

            cboPessoa.DataSource = pessoas;
            cboPessoa.DisplayMember = "Nome";
            cboPessoa.ValueMember = "Codigo";
        }


        private void CarregarInstituicoes()
        {
            cboInstituicao.Items.Clear();

            cboInstituicao.Items.AddRange(new object[]
            {
                "Banco do Brasil",
                "Bradesco",
                "Caixa Econômica Federal",
                "Itaú Unibanco",
                "Santander",
                "Nubank",
                "Inter",
                "C6 Bank",
                "Sicredi",
                "Sicoob",
                "Outros"
            });
        }

        private void PrepararNovoCadastro()
        {
            _contaAtual = null;

            txtCodigo.Clear();
            txtDescricao.Clear();

            txtAgencia.Clear();
            txtConta.Clear();
            txtDigito.Clear();

            txtSaldoInicial.Clear();
            txtGerente.Clear();

            cboPessoa.SelectedIndex = -1;
            cboInstituicao.SelectedIndex = -1;

            txtDescricao.Focus();
        }

        private async Task SalvarContaAsync()
        {

            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show(
                    "Informe a descrição da conta.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDescricao.Focus();
                return;
            }

            if (cboPessoa.SelectedValue is not int codigoPessoa)
            {
                MessageBox.Show(
                    "Selecione o titular da conta.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cboPessoa.Focus();
                return;
            }


            string agencia = new string(
                txtAgencia.Text.Where(char.IsDigit).ToArray());

            if (agencia.Length != 5)
            {
                MessageBox.Show(
                    "Informe uma agência válida.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAgencia.Focus();
                return;
            }

            string numeroConta = new string(
                txtConta.Text.Where(char.IsDigit).ToArray());

            if (numeroConta.Length != 7)
            {
                MessageBox.Show(
                    "Informe um número de conta válido.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConta.Focus();
                return;
            }

            string digito = new string(
                txtDigito.Text.Where(char.IsDigit).ToArray());

            if (digito.Length != 1)
            {
                MessageBox.Show(
                    "Informe o dígito verificador da conta.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDigito.Focus();
                return;
            }

            if (cboInstituicao.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Selecione a instituição financeira.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cboInstituicao.Focus();
                return;
            }

            if (!decimal.TryParse(
                txtSaldoInicial.Text,
                NumberStyles.Number,
                CultureInfo.GetCultureInfo("pt-BR"),
                out decimal saldoInicial))
            {
                MessageBox.Show(
                    "Informe um saldo inicial válido.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSaldoInicial.Focus();
                return;
            }

            try
            {
                Conta conta = _contaAtual ?? new Conta();

                conta.CodigoPessoa = codigoPessoa;
                conta.Descricao = txtDescricao.Text.Trim();
                conta.Agencia = agencia;
                conta.ContaNumero = numeroConta;
                conta.DigitoVerificador = digito;
                conta.InstituicaoFinanceira = cboInstituicao.SelectedItem!.ToString()!;
                conta.SaldoInicial = saldoInicial;

                conta.GerenteConta = string.IsNullOrWhiteSpace(txtGerente.Text)
                    ? null
                    : txtGerente.Text.Trim();

                if (_contaAtual == null)
                {
                    conta.Ativo = true;

                    await _contaRepository.AdicionarAsync(conta);

                    _contaAtual = conta;

                    txtCodigo.Text = conta.Codigo.ToString();

                    MessageBox.Show(
                        "Conta cadastrada com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    await _contaRepository.AtualizarAsync(conta);

                    MessageBox.Show(
                        "Conta atualizada com sucesso!",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao salvar a conta: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task InativarContaAsync()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                !int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show(
                    "Nenhuma conta foi selecionada para inativação.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Tem certeza de que deseja inativar esta conta?",
                "Confirmar inativação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                await _contaRepository.InativarAsync(codigo);

                MessageBox.Show(
                    "Conta inativada com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PrepararNovoCadastro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao inativar a conta: {ex.Message}",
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
            await SalvarContaAsync();
        }

        private async void btnInativar_Click(object sender, EventArgs e)
        {
            await InativarContaAsync();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            using var scope = _scopeFactory.CreateScope();

            var frmLista = scope.ServiceProvider
                .GetRequiredService<FrmContaLista>();

            frmLista.ShowDialog(this);
        }
    }
}
