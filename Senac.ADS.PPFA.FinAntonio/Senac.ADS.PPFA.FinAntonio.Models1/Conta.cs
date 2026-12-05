
namespace Senac.ADS.PPFA.FinAntonio.Models
{
    public class Conta
    {

        public int Codigo { get; set; }

        public int CodigoPessoa { get; set; }
        public Pessoa Pessoa { get; set; } = null!;

        public string Descricao { get; set; } = string.Empty;
        public string Agencia { get; set; } = string.Empty;
        public string ContaNumero { get; set; } = string.Empty;
        public string DigitoVerificador { get; set; } = string.Empty;
        public string InstituicaoFinanceira { get; set; } = string.Empty;

        public decimal SaldoInicial { get; set; }

        public string? GerenteConta { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
