
using Microsoft.EntityFrameworkCore;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories
{
    public class PagamentoMovimentacaoRepository
        : IPagamentoMovimentacaoRepository
    {
        private readonly IDbContextFactory<FinAntonioDbContext> _contextFactory;

        public PagamentoMovimentacaoRepository(
            IDbContextFactory<FinAntonioDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<PagamentoMovimentacao?> BuscarPorCodigoAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.PagamentosMovimentacao
                .AsNoTracking()
                .Include(p => p.Movimentacao)
                .Include(p => p.Conta)
                .Include(p => p.FormaPagamento)
                .FirstOrDefaultAsync(p => p.Codigo == codigo);
        }

        public async Task<List<PagamentoMovimentacao>> ListarTodosAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.PagamentosMovimentacao
                .AsNoTracking()
                .Include(p => p.Movimentacao)
                .Include(p => p.Conta)
                .Include(p => p.FormaPagamento)
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();
        }

        public async Task<List<PagamentoMovimentacao>> ListarPorMovimentacaoAsync(
            int codigoMovimentacao)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.PagamentosMovimentacao
                .AsNoTracking()
                .Include(p => p.Conta)
                .Include(p => p.FormaPagamento)
                .Where(p => p.CodigoMovimentacao == codigoMovimentacao)
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();
        }

        public async Task<List<PagamentoMovimentacao>> ListarPorContaAsync(
            int codigoConta)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.PagamentosMovimentacao
                .AsNoTracking()
                .Include(p => p.Movimentacao)
                .Include(p => p.FormaPagamento)
                .Where(p => p.CodigoConta == codigoConta)
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();
        }

        public async Task AdicionarAsync(PagamentoMovimentacao pagamento)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            await context.PagamentosMovimentacao.AddAsync(pagamento);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(PagamentoMovimentacao pagamento)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.PagamentosMovimentacao.Update(pagamento);

            await context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var pagamento = await context.PagamentosMovimentacao
                .FirstOrDefaultAsync(p => p.Codigo == codigo);

            if (pagamento == null)
                return;

            context.PagamentosMovimentacao.Remove(pagamento);

            await context.SaveChangesAsync();
        }
    }
}
