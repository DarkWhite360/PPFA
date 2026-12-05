
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces
{
    public interface IContaRepository
    {
        Task<Conta?> BuscarPorCodigoAsync(int codigo);

        Task<List<Conta>> ListarTodasAsync();

        Task<List<Conta>> ListarAtivasAsync();

        Task<List<Conta>> ListarPorPessoaAsync(int codigoPessoa);

        Task AdicionarAsync(Conta conta);

        Task AtualizarAsync(Conta conta);

        Task InativarAsync(int codigo);
    }
}
