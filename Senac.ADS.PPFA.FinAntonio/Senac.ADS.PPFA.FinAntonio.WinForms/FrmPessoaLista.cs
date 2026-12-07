using Senac.ADS.PPFA.FinAntonio.Models;
using ReaLTaiizor.Forms;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Equin.ApplicationFramework;
using System.ComponentModel;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    public partial class FrmPessoaLista : MaterialForm
    {
        private readonly IPessoaRepository _pessoaRepository;

        private List<Pessoa> _pessoas = new();

        private BindingListView<Pessoa>? datasource;

        // utilizado para a seleção de pessoas no FrmMovimentacao//
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ModoSelecao { get; set; } = false;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Pessoa? PessoaSelecionada { get; private set; }

        //------------------------------------------------------//
        public FrmPessoaLista(IPessoaRepository pessoaRepository)
        {
            InitializeComponent();

            dtgListaPessoas.CellDoubleClick += dtgListaPessoas_CellDoubleClick;

            _pessoaRepository = pessoaRepository;

            txtCodigo.Text = string.Empty;

            dtgListaPessoas.AllowUserToAddRows = false;

            cboStatus.Items.Clear();

            cboStatus.Items.Add("Todos");
            cboStatus.Items.Add("Ativos");
            cboStatus.Items.Add("Inativos");

            cboStatus.SelectedIndex = 0;

            Load += FrmPessoaLista_Load;
        }

        private async void FrmPessoaLista_Load(object? sender, EventArgs e)
        {
            await CarregarPessoasAsync();
        }

        private async Task CarregarPessoasAsync()
        {
            try
            {
                _pessoas = (await _pessoaRepository.ListarTodasAsync()).ToList();

                ExibirPessoas(_pessoas);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar pessoas:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ExibirPessoas(IEnumerable<Pessoa> pessoas)
        {
            var lista = pessoas.ToList();


            datasource = new BindingListView<Pessoa>(lista);

            dtgListaPessoas.AutoGenerateColumns = false;

            colCodigo.DataPropertyName = nameof(Pessoa.Codigo);
            colNome.DataPropertyName = nameof(Pessoa.Nome);
            colCpf.DataPropertyName = nameof(Pessoa.Cpf);
            colRg.DataPropertyName = nameof(Pessoa.Rg);
            colCidade.DataPropertyName = nameof(Pessoa.Cidade);
            colUF.DataPropertyName = nameof(Pessoa.Uf);

            dtgListaPessoas.DataSource = datasource;

        }

        private void AplicarFiltros()
        {
            string nome = txtNome.Text.Trim();

            string codigoTexto = txtCodigo.Text.Trim();

            string cpf = new string(
                txtCpf.Text.Where(char.IsDigit).ToArray()
            );

            string rg = new string(
                txtRg.Text.Where(char.IsDigit).ToArray()
            );

            int statusSelecionado = cboStatus.SelectedIndex;

            int? codigo = null;

            if (!string.IsNullOrWhiteSpace(codigoTexto))
            {
                if (!int.TryParse(codigoTexto, out int codigoConvertido))
                {
                    MessageBox.Show(
                        "Informe um código válido.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                codigo = codigoConvertido;
            }

            IEnumerable<Pessoa> pessoasFiltradas = _pessoas;


            if (!string.IsNullOrWhiteSpace(nome))
            {
                pessoasFiltradas = pessoasFiltradas.Where(p =>
                    p.Nome.Contains(
                        nome,
                        StringComparison.OrdinalIgnoreCase
                    ));
            }

            if (codigo.HasValue)
            {
                pessoasFiltradas = pessoasFiltradas.Where(p =>
                    p.Codigo == codigo.Value);
            }

            if (!string.IsNullOrWhiteSpace(cpf))
            {
                pessoasFiltradas = pessoasFiltradas.Where(p =>
                    p.Cpf.StartsWith(cpf));
            }

            if (!string.IsNullOrWhiteSpace(rg))
            {
                pessoasFiltradas = pessoasFiltradas.Where(p =>
                    p.Rg != null && p.Rg.StartsWith(rg));
            }

            if (statusSelecionado == 1)
            {
                pessoasFiltradas = pessoasFiltradas.Where(p => p.Ativo);
            }
            else if (statusSelecionado == 2)
            {
                pessoasFiltradas = pessoasFiltradas.Where(p => !p.Ativo);
            }

            ExibirPessoas(pessoasFiltradas);
        }

        // Selecioanr a pessoa para trazer as informações em FrmMovimentacao 

        private void dtgListaPessoas_CellDoubleClick( object? sender, DataGridViewCellEventArgs e)
        {
            if (!ModoSelecao)
                return;

            if (e.RowIndex < 0)
                return;

            if (!int.TryParse(
                dtgListaPessoas.Rows[e.RowIndex].Cells["colCodigo"].Value?.ToString(),
                out int codigo))
                return;

            Pessoa? pessoa = _pessoas.FirstOrDefault(p => p.Codigo == codigo);

            if (pessoa == null)
                return;

            if (!pessoa.Ativo)
            {
                MessageBox.Show(
                    "Não é possível selecionar uma pessoa inativa.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            PessoaSelecionada = pessoa;

            DialogResult = DialogResult.OK;

            Close();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }
    }
}
