
using Microsoft.EntityFrameworkCore;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories
{
    public class PessoaRepository : IPessoaRepository
    {
        private readonly IDbContextFactory<FinAntonioDbContext> _contextFactory;

        public PessoaRepository(
            IDbContextFactory<FinAntonioDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Pessoa?> BuscarPorCodigoAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Pessoas
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Codigo == codigo);
        }

        public async Task<Pessoa?> BuscarPorCpfAsync(string cpf)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Pessoas
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Cpf == cpf);
        }

        public async Task<List<Pessoa>> ListarTodasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Pessoas
                .AsNoTracking()
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task<List<Pessoa>> ListarAtivasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Pessoas
                .AsNoTracking()
                .Where(p => p.Ativo)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Pessoa pessoa)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            await context.Pessoas.AddAsync(pessoa);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Pessoa pessoa)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Pessoas.Update(pessoa);

            await context.SaveChangesAsync();
        }

        public async Task InativarAsync(int codigo)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var pessoa = await context.Pessoas
                .FirstOrDefaultAsync(p => p.Codigo == codigo);

            if (pessoa == null)
                return;

            pessoa.Ativo = false;

            await context.SaveChangesAsync();
        }
    }
}
