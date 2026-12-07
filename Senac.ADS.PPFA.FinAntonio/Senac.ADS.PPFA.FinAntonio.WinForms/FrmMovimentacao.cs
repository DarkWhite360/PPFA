using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmMovimentacao : MaterialForm
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IContaRepository _contaRepository;
        private readonly IFormaPagamentoRepository _formaPagamentoRepository;

        private readonly IMovimentacaoRepository _movimentacaoRepository;
        private readonly List<PagamentoMovimentacao> _pagamentos = new();
        public FrmMovimentacao(IServiceScopeFactory scopeFactory, IContaRepository contaRepository, IFormaPagamentoRepository formaPagamentoRepository, IMovimentacaoRepository movimentacaoRepository)
        {
            InitializeComponent();

            _scopeFactory = scopeFactory;
            _contaRepository = contaRepository;
            _formaPagamentoRepository = formaPagamentoRepository;
            _movimentacaoRepository = movimentacaoRepository;

            txtValor.TextChanged += (s, e) => AtualizarStatusPagamento();
            Load += FrmMovimentacao_Load;

            cboConta.Enabled = false;

        }

        private async void FrmMovimentacao_Load(object? sender, EventArgs e)
        {
            await CarregarFormasPagamentoAsync();
        }

        //Buscar a pessoa no FrmPessoaLista
        private async void btnOpcoes_Click(object? sender, EventArgs e)
        {
            using var scope = _scopeFactory.CreateScope();

            var frmPessoaLista = scope.ServiceProvider
                .GetRequiredService<FrmPessoaLista>();

            frmPessoaLista.ModoSelecao = true;

            if (frmPessoaLista.ShowDialog(this) == DialogResult.OK)
            {
                Pessoa? pessoa = frmPessoaLista.PessoaSelecionada;

                if (pessoa == null)
                    return;

                txtCodigoPessoa.Text = pessoa.Codigo.ToString();
                txtNome.Text = pessoa.Nome;

                await CarregarContasAsync(pessoa.Codigo);
            }
        }
        //---------------------------------------------------------------------
        private async Task CarregarFormasPagamentoAsync()
        {
            try
            {
                var formasPagamento = await _formaPagamentoRepository.ListarAtivasAsync();

                cboFormaPagamento.DataSource = formasPagamento;
                cboFormaPagamento.DisplayMember = nameof(FormaPagamento.Descricao);
                cboFormaPagamento.ValueMember = nameof(FormaPagamento.Codigo);
                cboFormaPagamento.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar formas de pagamento:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool TentarObterValor(string texto, out decimal valor)
        {
            return decimal.TryParse(
                texto,
                NumberStyles.Currency,
                CultureInfo.GetCultureInfo("pt-BR"),
                out valor
            );
        }

        private async Task CarregarContasAsync(int codigoPessoa)
        {
            try
            {
                var contas = await _contaRepository.ListarPorPessoaAsync(codigoPessoa);

                contas = contas.Where(c => c.Ativo).ToList();

                cboConta.DataSource = contas;
                cboConta.DisplayMember = nameof(Conta.Descricao);
                cboConta.ValueMember = nameof(Conta.Codigo);
                cboConta.SelectedIndex = -1;

                cboConta.Enabled = contas.Count > 0;

                if (contas.Count == 0)
                {
                    MessageBox.Show(
                        "A pessoa selecionada não possui contas ativas cadastradas.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar contas:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AtualizarStatusPagamento()
        {
            if (!TentarObterValor(txtValor.Text, out decimal valorTotal) ||
                valorTotal <= 0)
            {
                ckbQuitado.Checked = false;
                ckbQuitado.Enabled = false;
                return;
            }

            decimal totalPago = _pagamentos.Sum(p => p.ValorPago);

            ckbQuitado.Checked = totalPago >= valorTotal;

            ckbQuitado.Enabled = false;
        }

        private void ExibirPagamentos()
        {
            dtgMovimentacao.Rows.Clear();

            foreach (var pagamento in _pagamentos)
            {
                int linha = dtgMovimentacao.Rows.Add();

                dtgMovimentacao.Rows[linha].Cells["colCodigo"].Value =
                    pagamento.Codigo;

                dtgMovimentacao.Rows[linha].Cells["colConta"].Value =
                    pagamento.Conta.Descricao;

                dtgMovimentacao.Rows[linha].Cells["colFormaPagamento"].Value =
                    pagamento.FormaPagamento.Descricao;

                dtgMovimentacao.Rows[linha].Cells["colDataPagemento"].Value =
                    pagamento.DataPagamento.ToString("dd/MM/yyyy");

                dtgMovimentacao.Rows[linha].Cells["colValor"].Value =
                    pagamento.ValorPago.ToString("C2");
            }

            AtualizarStatusPagamento();
        }

        private void PrepararNovoCadastro()
        {
            txtCodigo.Clear();
            txtCodigoPessoa.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            txtDataMovimentacao.Clear();
            txtDataVencimento.Clear();
            txtValor.Clear();

            txtValorPagamento.Clear();
            txtDataPagamento.Clear();

            cboConta.DataSource = null;
            cboConta.Enabled = false;

            cboFormaPagamento.SelectedIndex = -1;

            _pagamentos.Clear();

            ExibirPagamentos();

            ckbQuitado.Checked = false;
            ckbQuitado.Enabled = false;

            txtDescricao.Focus();
        }

        private void btnMais_Click(object? sender, EventArgs e)
        {
            // Verificar se existe uma pessoa selecionada
            if (!int.TryParse(txtCodigoPessoa.Text, out int codigoPessoa))
            {
                MessageBox.Show(
                    "Selecione uma pessoa antes de adicionar pagamentos.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Verificar se existe uma conta selecionada
            if (cboConta.SelectedItem is not Conta conta)
            {
                MessageBox.Show(
                    "Selecione uma conta para o pagamento.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Verificar se existe uma forma de pagamento selecionada
            if (cboFormaPagamento.SelectedItem is not FormaPagamento formaPagamento)
            {
                MessageBox.Show(
                    "Selecione uma forma de pagamento.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Validar a data do pagamento
            if (!DateOnly.TryParseExact(
                txtDataPagamento.Text,
                "dd/MM/yyyy",
                CultureInfo.GetCultureInfo("pt-BR"),
                DateTimeStyles.None,
                out DateOnly dataPagamento))
            {
                MessageBox.Show(
                    "Informe uma data de pagamento válida.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDataPagamento.Focus();
                return;
            }

            // Validar o valor total da movimentação
            if (!TentarObterValor(txtValor.Text, out decimal valorTotal) ||
                valorTotal <= 0)
            {
                MessageBox.Show(
                    "Informe um valor total válido para a movimentação.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValor.Focus();
                return;
            }

            // Validar o valor do pagamento
            if (!TentarObterValor(txtValorPagamento.Text, out decimal valorPago) ||
                valorPago <= 0)
            {
                MessageBox.Show(
                    "Informe um valor de pagamento válido e maior que zero.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValorPagamento.Focus();
                return;
            }

            // Impedir valores com mais de duas casas decimais
            if (valorPago != decimal.Round(valorPago, 2))
            {
                MessageBox.Show(
                    "O valor do pagamento deve possuir no máximo duas casas decimais.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValorPagamento.Focus();
                return;
            }

            // Calcular o valor que já foi adicionado
            decimal totalPago = _pagamentos.Sum(p => p.ValorPago);

            decimal saldoPendente = valorTotal - totalPago;

            // Impedir pagamento superior ao saldo pendente
            if (valorPago > saldoPendente)
            {
                MessageBox.Show(
                    $"O pagamento ultrapassa o saldo pendente.\n\n" +
                    $"Valor da movimentação: {valorTotal:C2}\n" +
                    $"Total já pago: {totalPago:C2}\n" +
                    $"Saldo pendente: {saldoPendente:C2}",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValorPagamento.Focus();
                return;
            }

            // Criar o pagamento temporário
            var pagamento = new PagamentoMovimentacao
            {
                CodigoConta = conta.Codigo,
                Conta = conta,

                CodigoFormaPagamento = formaPagamento.Codigo,
                FormaPagamento = formaPagamento,

                DataPagamento = dataPagamento,
                ValorPago = valorPago
            };

            // Adicionar à lista temporária
            _pagamentos.Add(pagamento);

            // Atualizar a grade
            ExibirPagamentos();

            // Limpar os campos de pagamento
            txtValorPagamento.Clear();
            txtDataPagamento.Clear();

            txtValorPagamento.Focus();
        }

        private void btnMenos_Click(object? sender, EventArgs e)
        {
            if (dtgMovimentacao.CurrentRow == null)
            {
                MessageBox.Show(
                    "Selecione um pagamento para remover.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int indice = dtgMovimentacao.CurrentRow.Index;

            if (indice < 0 || indice >= _pagamentos.Count)
                return;

            DialogResult resultado = MessageBox.Show(
                "Deseja realmente remover o pagamento selecionado?",
                "Confirmar remoção",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado != DialogResult.Yes)
                return;

            _pagamentos.RemoveAt(indice);

            ExibirPagamentos();
        }

        private async void btnSalvar_Click(object? sender, EventArgs e)
        {
            // Validar pessoa
            if (!int.TryParse(txtCodigoPessoa.Text, out int codigoPessoa))
            {
                MessageBox.Show(
                    "Selecione uma pessoa para a movimentação.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Validar descrição
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show(
                    "Informe a descrição da movimentação.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDescricao.Focus();
                return;
            }

            // Validar data da movimentação
            if (!DateOnly.TryParseExact(
                txtDataMovimentacao.Text,
                "dd/MM/yyyy",
                CultureInfo.GetCultureInfo("pt-BR"),
                DateTimeStyles.None,
                out DateOnly dataMovimentacao))
            {
                MessageBox.Show(
                    "Informe uma data de movimentação válida.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDataMovimentacao.Focus();
                return;
            }

            // Validar vencimento
            if (!DateOnly.TryParseExact(
                txtDataVencimento.Text,
                "dd/MM/yyyy",
                CultureInfo.GetCultureInfo("pt-BR"),
                DateTimeStyles.None,
                out DateOnly dataVencimento))
            {
                MessageBox.Show(
                    "Informe uma data de vencimento válida.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDataVencimento.Focus();
                return;
            }

            // Validar valor total
            if (!TentarObterValor(txtValor.Text, out decimal valorTotal) ||
                valorTotal <= 0)
            {
                MessageBox.Show(
                    "Informe um valor total válido e maior que zero.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValor.Focus();
                return;
            }

            if (valorTotal != decimal.Round(valorTotal, 2))
            {
                MessageBox.Show(
                    "O valor total deve possuir no máximo duas casas decimais.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValor.Focus();
                return;
            }

            // Verificar se os pagamentos não ultrapassam o valor total
            decimal totalPago = _pagamentos.Sum(p => p.ValorPago);

            if (totalPago > valorTotal)
            {
                MessageBox.Show(
                    "A soma dos pagamentos não pode ultrapassar o valor total da movimentação.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                // Criar a movimentação
                var movimentacao = new Movimentacao
                {
                    CodigoPessoa = codigoPessoa,
                    Descricao = txtDescricao.Text.Trim(),
                    DataMovimentacao = dataMovimentacao,
                    DataVencimento = dataVencimento,
                    ValorTotal = valorTotal
                };

                // Preparar os pagamentos para persistência
                foreach (var pagamento in _pagamentos)
                {
                    movimentacao.Pagamentos.Add(new PagamentoMovimentacao
                    {
                        CodigoConta = pagamento.CodigoConta,
                        CodigoFormaPagamento = pagamento.CodigoFormaPagamento,
                        DataPagamento = pagamento.DataPagamento,
                        ValorPago = pagamento.ValorPago
                    });
                }

                // Salvar movimentação e pagamentos
                await _movimentacaoRepository.AdicionarAsync(movimentacao);

                MessageBox.Show(
                    "Movimentação cadastrada com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                PrepararNovoCadastro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao salvar movimentação:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnNovo_Click(object? sender, EventArgs e)
        {
            if (_pagamentos.Count > 0 ||
                !string.IsNullOrWhiteSpace(txtDescricao.Text) ||
                !string.IsNullOrWhiteSpace(txtCodigoPessoa.Text))
            {
                DialogResult resultado = MessageBox.Show(
                    "Deseja limpar os dados preenchidos e iniciar uma nova movimentação?",
                    "Nova movimentação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado != DialogResult.Yes)
                    return;
            }

            PrepararNovoCadastro();
        }
    }
}
