using Senac.ADS.PPFA.FinAntonio.WinForms.DTOs;
using Senac.ADS.PPFA.FinAntonio.WinForms.Services;
using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Linq;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmPessoa : MaterialForm
    {
        private readonly IPessoaRepository _pessoaRepository;

        private readonly IbgeService _ibgeService;
        private Pessoa? _pessoaAtual;

        private bool _carregandoUfs = false;

        private readonly IServiceScopeFactory _scopeFactory;

        public FrmPessoa(IPessoaRepository pessoaRepository, IbgeService ibgeService, IServiceScopeFactory scopeFactory)
        {
            InitializeComponent();

            _pessoaRepository = pessoaRepository;
            _ibgeService = ibgeService;
            _scopeFactory = scopeFactory;

            txtCodigo.ReadOnly = true;

            Load += FrmPessoa_Load;
        }

        private async void FrmPessoa_Load(object? sender, EventArgs e)
        {
            await CarregarUfsAsync();
            PrepararNovoCadastro();
        }

        private void PrepararNovoCadastro()
        {
            _pessoaAtual = null;

            txtCodigo.Clear();
            txtNome.Clear();
            txtCpf.Clear();
            txtRg.Clear();
            txtDataNascimento.Clear();
            txtCep.Clear();
            txtEndereco.Clear();
            txtNumero.Clear();
            txtComplemento.Clear();

            cboCidade.SelectedIndex = -1;
            cboUf.SelectedIndex = -1;
        }

        private void CarregarDados()
        {
            if (_pessoaAtual == null)
                return;

            txtCodigo.Text = _pessoaAtual.Codigo.ToString();
            txtNome.Text = _pessoaAtual.Nome;
            txtCpf.Text = _pessoaAtual.Cpf;
            txtRg.Text = _pessoaAtual.Rg;
            txtDataNascimento.Text = _pessoaAtual.DataNascimento.ToString("dd/MM/yyyy");
            txtCep.Text = _pessoaAtual.Cep;
            txtEndereco.Text = _pessoaAtual.EnderecoRua;
            txtNumero.Text = _pessoaAtual.EnderecoNumero?.ToString();
            txtComplemento.Text = _pessoaAtual.EnderecoComplemento;

            cboCidade.Text = _pessoaAtual.Cidade;
            cboUf.Text = _pessoaAtual.Uf;
        }

        private async Task CarregarUfsAsync()
        {
            try
            {
                _carregandoUfs = true;

                var estados = await _ibgeService.ListarEstadosAsync();

                cboUf.DisplayMember = "Sigla";
                cboUf.ValueMember = "Id";
                cboUf.DataSource = estados;

                cboUf.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar os estados: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _carregandoUfs = false;
            }
        }

        private async void cboUf_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_carregandoUfs)
                return;

            if (cboUf.SelectedValue is not int idEstado)
                return;

            await CarregarCidadesAsync(idEstado);
        }

        private async Task CarregarCidadesAsync(int idEstado)
        {
            try
            {
                cboCidade.DataSource = null;

                var municipios =
                    await _ibgeService.ListarMunicipiosAsync(idEstado);

                cboCidade.DisplayMember = "Nome";
                cboCidade.ValueMember = "Id";
                cboCidade.DataSource = municipios;

                cboCidade.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar os municípios: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task SalvarPessoaAsync()
        {
            if (_pessoaAtual == null)
            {
                _pessoaAtual = new Pessoa();
            }

            string cpf = new string(txtCpf.Text.Where(char.IsDigit).ToArray());
            string rg = new string(txtRg.Text.Where(char.IsDigit).ToArray());
            string cep = new string(txtCep.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                cpf.Length != 11 ||
                !DateOnly.TryParseExact(
                    txtDataNascimento.Text,
                    "dd/MM/yyyy",
                    out DateOnly dataNascimento) ||
                cep.Length != 8 ||
                string.IsNullOrWhiteSpace(txtEndereco.Text) ||
                cboCidade.SelectedIndex == -1 ||
                cboUf.SelectedIndex == -1)
            {
                MessageBox.Show("Verifique os campos obrigatórios.");
                return;
            }

            Pessoa? pessoaExistente =
                await _pessoaRepository.BuscarPorCpfAsync(cpf);

            if (pessoaExistente != null &&
                pessoaExistente.Codigo != _pessoaAtual.Codigo)
            {
                MessageBox.Show("Este CPF já está cadastrado.");
                return;
            }

            _pessoaAtual.Nome = txtNome.Text.Trim();
            _pessoaAtual.Cpf = cpf;
            _pessoaAtual.Rg = string.IsNullOrWhiteSpace(rg) ? null : rg;
            _pessoaAtual.DataNascimento = dataNascimento;
            _pessoaAtual.Cep = cep;
            _pessoaAtual.EnderecoRua = txtEndereco.Text.Trim();
            _pessoaAtual.EnderecoNumero =
                int.TryParse(txtNumero.Text, out int numero) ? numero : null;
            _pessoaAtual.EnderecoComplemento =
                string.IsNullOrWhiteSpace(txtComplemento.Text)
                    ? null
                    : txtComplemento.Text.Trim();
            _pessoaAtual.Cidade = cboCidade.Text;
            _pessoaAtual.Uf = cboUf.Text;

            if (_pessoaAtual.Codigo == 0)
            {
                _pessoaAtual.Ativo = true;

                await _pessoaRepository.AdicionarAsync(_pessoaAtual);
            }
            else
            {
                await _pessoaRepository.AtualizarAsync(_pessoaAtual);
            }

            CarregarDados();

            MessageBox.Show("Pessoa salva com sucesso!");
        }

        private async Task InativarPessoaAsync()
        {
            try
            {
                if (_pessoaAtual == null || _pessoaAtual.Codigo == 0)
                {
                    MessageBox.Show("Nenhuma pessoa selecionada para inativação.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    $"Deseja realmente inativar {_pessoaAtual.Nome}?",
                    "Confirmar inativação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta != DialogResult.Yes)
                    return;

                await _pessoaRepository.InativarAsync(_pessoaAtual.Codigo);

                _pessoaAtual.Ativo = false;

                MessageBox.Show(
                    "Pessoa inativada com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                PrepararNovoCadastro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao inativar pessoa: {ex.Message}",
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
            await SalvarPessoaAsync();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            using var scope = _scopeFactory.CreateScope();

            var frmLista = scope.ServiceProvider
                .GetRequiredService<FrmPessoaLista>();

            frmLista.ShowDialog(this);
        }
        private async void btnInativar_Click(object sender, EventArgs e)
        {
            await InativarPessoaAsync();
        }

    }
}

