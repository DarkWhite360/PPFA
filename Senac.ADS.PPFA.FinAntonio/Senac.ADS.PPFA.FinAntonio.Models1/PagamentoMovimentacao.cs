
namespace Senac.ADS.PPFA.FinAntonio.Models
{
    public class PagamentoMovimentacao
    {
        public int Codigo { get; set; }

        public int CodigoMovimentacao { get; set; }
        public Movimentacao Movimentacao { get; set; } = null!;

        public int CodigoConta { get; set; }
        public Conta Conta { get; set; } = null!;

        public int CodigoFormaPagamento { get; set; }
        public FormaPagamento FormaPagamento { get; set; } = null!;

        public DateOnly DataPagamento { get; set; }
        public decimal ValorPago { get; set; }
    }
}
