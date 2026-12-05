using System.Collections.Generic;

namespace Senac.ADS.PPFA.FinAntonio.Models
{
    public class Pessoa
    {

        public int Codigo { get; set; }


        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string? Rg { get; set; }
        public DateOnly DataNascimento { get; set; }

        public string Uf { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string EnderecoRua { get; set; } = string.Empty;
        public int? EnderecoNumero { get; set; }
        public string? EnderecoComplemento { get; set; }
        public string Cep { get; set; } = string.Empty;


        public bool Ativo { get; set; } = true;

        public ICollection<Conta> Contas { get; set; } = new List<Conta>();
        public ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
    }
}
