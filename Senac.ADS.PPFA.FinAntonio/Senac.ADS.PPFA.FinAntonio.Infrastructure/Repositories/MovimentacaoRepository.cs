
using Microsoft.EntityFrameworkCore;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        private readonly IDbContextFactory<FinAntonioDbContext> _contextFactory;

        public MovimentacaoRepository(
            IDbContextFactory<FinAntonioDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Movimentacao?> BuscarPorCodigoAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Movimentacoes
                .AsNoTracking()
                .Include(m => m.Pessoa)
                .Include(m => m.Pagamentos)
                    .ThenInclude(p => p.Conta)
                .Include(m => m.Pagamentos)
                    .ThenInclude(p => p.FormaPagamento)
                .FirstOrDefaultAsync(m => m.Codigo == codigo);
        }

        public async Task<List<Movimentacao>> ListarTodasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Movimentacoes
                .AsNoTracking()
                .Include(m => m.Pessoa)
                .Include(m => m.Pagamentos)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToListAsync();
        }

        public async Task<List<Movimentacao>> ListarPorPessoaAsync(int codigoPessoa)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Movimentacoes
                .AsNoTracking()
                .Include(m => m.Pagamentos)
                .Where(m => m.CodigoPessoa == codigoPessoa)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToListAsync();
        }

        public async Task<List<Movimentacao>> ListarPendentesAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Movimentacoes
                .AsNoTracking()
                .Include(m => m.Pagamentos)
                .Where(m => !m.Pagamentos.Any() ||
                    m.Pagamentos.Sum(p => (decimal?)p.ValorPago) < m.ValorTotal)
                .OrderBy(m => m.DataVencimento)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Movimentacao movimentacao)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            await context.Movimentacoes.AddAsync(movimentacao);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Movimentacao movimentacao)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Movimentacoes.Update(movimentacao);

            await context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var movimentacao = await context.Movimentacoes
                .Include(m => m.Pagamentos)
                .FirstOrDefaultAsync(m => m.Codigo == codigo);

            if (movimentacao == null)
                return;

            if (movimentacao.Pagamentos.Any())
            {
                throw new InvalidOperationException(
                    "Não é possível excluir uma movimentação que possui pagamentos registrados.");
            }

            context.Movimentacoes.Remove(movimentacao);

            await context.SaveChangesAsync();
        }
    }
}
