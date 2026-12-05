
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces
{
    public interface IMovimentacaoRepository
    {
        Task<Movimentacao?> BuscarPorCodigoAsync(int codigo);

        Task<List<Movimentacao>> ListarTodasAsync();

        Task<List<Movimentacao>> ListarPorPessoaAsync(int codigoPessoa);

        Task<List<Movimentacao>> ListarPendentesAsync();

        Task AdicionarAsync(Movimentacao movimentacao);

        Task AtualizarAsync(Movimentacao movimentacao);

        Task ExcluirAsync(int codigo);
    }
}
