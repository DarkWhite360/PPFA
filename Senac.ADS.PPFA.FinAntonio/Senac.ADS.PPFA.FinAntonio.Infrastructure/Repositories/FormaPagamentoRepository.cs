
using Microsoft.EntityFrameworkCore;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories
{
    public class FormaPagamentoRepository : IFormaPagamentoRepository
    {
        private readonly IDbContextFactory<FinAntonioDbContext> _contextFactory;

        public FormaPagamentoRepository(
            IDbContextFactory<FinAntonioDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<FormaPagamento?> BuscarPorCodigoAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormasPagamento
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Codigo == codigo);
        }

        public async Task<List<FormaPagamento>> ListarTodasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormasPagamento
                .AsNoTracking()
                .OrderBy(f => f.Descricao)
                .ToListAsync();
        }

        public async Task<List<FormaPagamento>> ListarAtivasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormasPagamento
                .AsNoTracking()
                .Where(f => f.Ativo)
                .OrderBy(f => f.Descricao)
                .ToListAsync();
        }

        public async Task AdicionarAsync(FormaPagamento formaPagamento)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            await context.FormasPagamento.AddAsync(formaPagamento);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(FormaPagamento formaPagamento)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.FormasPagamento.Update(formaPagamento);

            await context.SaveChangesAsync();
        }

        public async Task InativarAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var formaPagamento = await context.FormasPagamento
                .FirstOrDefaultAsync(f => f.Codigo == codigo);

            if (formaPagamento == null)
                return;

            formaPagamento.Ativo = false;

            await context.SaveChangesAsync();
        }
    }
}
