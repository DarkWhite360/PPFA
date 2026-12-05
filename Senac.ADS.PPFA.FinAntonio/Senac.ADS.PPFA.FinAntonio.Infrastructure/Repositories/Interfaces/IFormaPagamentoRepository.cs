
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces
{
    public interface IFormaPagamentoRepository
    {
        Task<FormaPagamento?> BuscarPorCodigoAsync(int codigo);

        Task<List<FormaPagamento>> ListarTodasAsync();

        Task<List<FormaPagamento>> ListarAtivasAsync();

        Task AdicionarAsync(FormaPagamento formaPagamento);

        Task AtualizarAsync(FormaPagamento formaPagamento);

        Task InativarAsync(int codigo);
    }
}
