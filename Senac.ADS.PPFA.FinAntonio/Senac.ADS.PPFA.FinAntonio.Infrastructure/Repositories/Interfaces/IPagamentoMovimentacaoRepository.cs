
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces
{
    public interface IPagamentoMovimentacaoRepository
    {
        Task<PagamentoMovimentacao?> BuscarPorCodigoAsync(int codigo);

        Task<List<PagamentoMovimentacao>> ListarTodosAsync();

        Task<List<PagamentoMovimentacao>> ListarPorMovimentacaoAsync(
            int codigoMovimentacao);

        Task<List<PagamentoMovimentacao>> ListarPorContaAsync(
            int codigoConta);

        Task AdicionarAsync(PagamentoMovimentacao pagamento);

        Task AtualizarAsync(PagamentoMovimentacao pagamento);

        Task ExcluirAsync(int codigo);
    }
}
