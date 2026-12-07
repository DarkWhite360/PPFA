using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmMovimentacaoLista : MaterialForm
    {
        private readonly IMovimentacaoRepository _movimentacaoRepository;

        private readonly IServiceScopeFactory _scopeFactory;

        private List<Movimentacao> _movimentacoes = new();

        public FrmMovimentacaoLista(IMovimentacaoRepository movimentacaoRepository, IServiceScopeFactory scopeFactory)
        {
            InitializeComponent();

            _movimentacaoRepository = movimentacaoRepository;

            dtgMovimentacaoLista.AllowUserToAddRows = false;

            Load += FrmMovimentacaoLista_Load;
            _scopeFactory = scopeFactory;
        }

        private async void FrmMovimentacaoLista_Load(object? sender, EventArgs e)
        {
            await CarregarMovimentacoesAsync();
        }

        private async Task CarregarMovimentacoesAsync()
        {
            try
            {
                _movimentacoes = await _movimentacaoRepository.ListarTodasAsync();

                ExibirMovimentacoes(_movimentacoes);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar movimentações:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string ObterStatus(Movimentacao movimentacao)
        {
            decimal totalPago = movimentacao.Pagamentos.Sum(p => p.ValorPago);

            if (totalPago == 0)
                return "Pendente";

            if (totalPago < movimentacao.ValorTotal)
                return "Parcialmente paga";

            if (totalPago == movimentacao.ValorTotal)
                return "Quitada";

            return "Valor excedente";
        }

        private void ExibirMovimentacoes(IEnumerable<Movimentacao> movimentacoes)
        {
            dtgMovimentacaoLista.Rows.Clear();

            foreach (var movimentacao in movimentacoes)
            {
                int linha = dtgMovimentacaoLista.Rows.Add();

                dtgMovimentacaoLista.Rows[linha].Cells["colCodigo"].Value =
                    movimentacao.Codigo;

                dtgMovimentacaoLista.Rows[linha].Cells["colCodigoPessoa"].Value =
                    movimentacao.CodigoPessoa;

                dtgMovimentacaoLista.Rows[linha].Cells["colPessoa"].Value =
                    movimentacao.Pessoa.Nome;

                dtgMovimentacaoLista.Rows[linha].Cells["colDataMovimentacao"].Value =
                    movimentacao.DataMovimentacao.ToString("dd/MM/yyyy");

                dtgMovimentacaoLista.Rows[linha].Cells["colDataVencimento"].Value =
                    movimentacao.DataVencimento.ToString("dd/MM/yyyy");

                dtgMovimentacaoLista.Rows[linha].Cells["colValor"].Value =
                    movimentacao.ValorTotal.ToString("C2");

                dtgMovimentacaoLista.Rows[linha].Cells["colStatus"].Value =
                    ObterStatus(movimentacao);
            }
        }

        private bool TentarObterDataFiltro(
            string texto,
            out DateOnly data)
        {
            data = default;

            string numeros = new string(
                texto.Where(char.IsDigit).ToArray()
            );

            // Campo vazio: não aplicar filtro
            if (numeros.Length == 0)
                return false;

            // Data incompleta ou inválida
            if (numeros.Length != 8)
                throw new FormatException("Informe a data completa no formato dd/MM/yyyy.");

            return DateOnly.TryParseExact(
                $"{numeros.Substring(0, 2)}/{numeros.Substring(2, 2)}/{numeros.Substring(4, 4)}",
                "dd/MM/yyyy",
                out data
            );
        }

        private void btnFiltrar_Click(object? sender, EventArgs e)
        {
            IEnumerable<Movimentacao> resultado = _movimentacoes;

            MessageBox.Show(
                $"Código: [{txtCodigo.Text}]\n" +
                $"Código Pessoa: [{txtCodigoPessoa.Text}]\n" +
                $"Nome: [{txtNome.Text}]\n" +
                $"Data Movimentação: [{txtDataMovimentacao.Text}]\n" +
                $"Data Vencimento: [{txtDataVencimento.Text}]\n" +
                $"Status: [{cboStatus.SelectedItem}]"
            );

            // Filtro por código da movimentação
            if (!string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                if (int.TryParse(txtCodigo.Text, out int codigo))
                {
                    if (codigo > 0)
                    {
                        resultado = resultado.Where(m => m.Codigo == codigo);
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Informe um código válido.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            // Filtro por pessoa
            if (!string.IsNullOrWhiteSpace(txtCodigoPessoa.Text))
            {
                if (int.TryParse(txtCodigoPessoa.Text, out int codigoPessoa))
                {
                    if (codigoPessoa > 0)
                    {
                        resultado = resultado.Where(m => m.CodigoPessoa == codigoPessoa);
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Selecione uma pessoa válida.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            // Filtro por nome
            if (!string.IsNullOrWhiteSpace(txtNome.Text))
            {
                resultado = resultado.Where(m =>
                    m.Pessoa.Nome.Contains(
                        txtNome.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    ));
            }

            // Filtro por data da movimentação
            try
            {
                if (TentarObterDataFiltro(txtDataMovimentacao.Text, out DateOnly dataMovimentacao))
                {
                    resultado = resultado.Where(m =>
                        m.DataMovimentacao == dataMovimentacao);
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Filtro por data de vencimento
            try
            {
                if (TentarObterDataFiltro(txtDataVencimento.Text, out DateOnly dataVencimento))
                {
                    resultado = resultado.Where(m =>
                        m.DataVencimento == dataVencimento);
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Filtro por status
            if (cboStatus.SelectedItem != null)
            {
                string statusSelecionado = cboStatus.SelectedItem.ToString()!;

                resultado = resultado.Where(m =>
                    ObterStatus(m) == statusSelecionado);
            }

            var listaFiltrada = resultado.ToList();

            MessageBox.Show(
                $"Registros encontrados: {listaFiltrada.Count}\n" +
                $"Registros carregados: {_movimentacoes.Count}"
            );

            ExibirMovimentacoes(listaFiltrada);
        }

        private void btnOpcoes_Click(object? sender, EventArgs e)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                using var frmPessoaLista =
                    scope.ServiceProvider.GetRequiredService<FrmPessoaLista>();

                frmPessoaLista.ModoSelecao = true;

                if (frmPessoaLista.ShowDialog() == DialogResult.OK)
                {
                    Pessoa? pessoa = frmPessoaLista.PessoaSelecionada;

                    if (pessoa != null)
                    {
                        txtCodigoPessoa.Text = pessoa.Codigo.ToString();
                        txtNome.Text = pessoa.Nome;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao selecionar pessoa:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLimpar_Click(object? sender, EventArgs e)
        {
            txtCodigo.Text = "0";
            txtCodigoPessoa.Text = "0";

            txtNome.Clear();

            txtDataMovimentacao.Text = string.Empty;
            txtDataVencimento.Text = string.Empty;

            cboStatus.SelectedIndex = -1;

            ExibirMovimentacoes(_movimentacoes);
        }
    }
}