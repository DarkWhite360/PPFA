
using Microsoft.EntityFrameworkCore;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly IDbContextFactory<FinAntonioDbContext> _contextFactory;

        public ContaRepository(
            IDbContextFactory<FinAntonioDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Conta?> BuscarPorCodigoAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Contas
                .AsNoTracking()
                .Include(c => c.Pessoa)
                .FirstOrDefaultAsync(c => c.Codigo == codigo);
        }

        public async Task<List<Conta>> ListarTodasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Contas
                .AsNoTracking()
                .Include(c => c.Pessoa)
                .OrderBy(c => c.Descricao)
                .ToListAsync();
        }

        public async Task<List<Conta>> ListarAtivasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Contas
                .AsNoTracking()
                .Include(c => c.Pessoa)
                .Where(c => c.Ativo)
                .OrderBy(c => c.Descricao)
                .ToListAsync();
        }

        public async Task<List<Conta>> ListarPorPessoaAsync(int codigoPessoa)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Contas
                .AsNoTracking()
                .Include(c => c.Pessoa)
                .Where(c => c.CodigoPessoa == codigoPessoa)
                .OrderBy(c => c.Descricao)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Conta conta)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            await context.Contas.AddAsync(conta);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Conta conta)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Contas.Update(conta);

            await context.SaveChangesAsync();
        }

        public async Task InativarAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var conta = await context.Contas
                .FirstOrDefaultAsync(c => c.Codigo == codigo);

            if (conta == null)
                return;

            conta.Ativo = false;

            await context.SaveChangesAsync();
        }
    }
}
