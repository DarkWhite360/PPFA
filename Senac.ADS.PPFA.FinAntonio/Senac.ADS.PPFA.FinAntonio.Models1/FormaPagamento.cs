
namespace Senac.ADS.PPFA.FinAntonio.Models
{
    public class FormaPagamento
    {
        public int Codigo { get; set; }

        public string Descricao { get; set; } = string.Empty;

        public bool BaixaSaldoConta { get; set; } = false;

        public bool Ativo { get; set; } = true;
    }
}
