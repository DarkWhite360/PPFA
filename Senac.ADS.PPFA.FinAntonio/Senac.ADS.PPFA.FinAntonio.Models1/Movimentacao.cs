
namespace Senac.ADS.PPFA.FinAntonio.Models
{
    public class Movimentacao
    {
        public int Codigo { get; set; }

        public int CodigoPessoa { get; set; }
        public Pessoa Pessoa { get; set; } = null!;

        public string Descricao { get; set; } = string.Empty;
        public DateOnly DataMovimentacao { get; set; }
        public DateOnly DataVencimento { get; set; }
        public decimal ValorTotal { get; set; }

        public ICollection<PagamentoMovimentacao> Pagamentos { get; set; }
            = new List<PagamentoMovimentacao>();
    }
}
