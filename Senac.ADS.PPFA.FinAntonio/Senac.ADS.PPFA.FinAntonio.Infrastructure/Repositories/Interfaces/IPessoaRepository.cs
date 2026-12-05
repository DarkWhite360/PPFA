
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces
{
    public interface IPessoaRepository
    {
        Task<Pessoa?> BuscarPorCodigoAsync(int codigo);

        Task<Pessoa?> BuscarPorCpfAsync(string cpf);

        Task<List<Pessoa>> ListarTodasAsync();

        Task<List<Pessoa>> ListarAtivasAsync();

        Task AdicionarAsync(Pessoa pessoa);

        Task AtualizarAsync(Pessoa pessoa);

        Task InativarAsync(int codigo);
    }
}