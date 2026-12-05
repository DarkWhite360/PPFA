
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.DependencyInjection;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            services.AddInfrastructure();

            using var serviceProvider = services.BuildServiceProvider();

            try
            {
                var factory = serviceProvider
                    .GetRequiredService<IDbContextFactory<FinAntonioDbContext>>();

                using var context = factory.CreateDbContext();

                bool conectado = context.Database.CanConnect();

                if (conectado)
                {
                    MessageBox.Show(
                        "Conexão com o banco FinAntonio estabelecida com sucesso!",
                        "Conexão",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Não foi possível conectar ao banco FinAntonio.",
                        "Falha na conexão",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao conectar ao banco de dados:\n\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            Application.Run(new FrmPessoaLista());
        }
    }
}
