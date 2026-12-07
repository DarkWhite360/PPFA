using Microsoft.Extensions.DependencyInjection;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.DependencyInjection;
using Senac.ADS.PPFA.FinAntonio.WinForms.Services;

namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            // Registra os serviços da camada Infrastructure
            services.AddInfrastructure();

            // Registra o formulário
            services.AddTransient<FrmPessoa>();
            services.AddTransient<FrmPessoaLista>();
            services.AddTransient<FrmConta>();
            services.AddTransient<FrmContaLista>();
            services.AddTransient<FrmFormaPagamento>();
            services.AddTransient<FrmFormaPagamentoLista>();
            services.AddTransient<FrmMovimentacao>();
            services.AddTransient<FrmMovimentacaoLista>();
            services.AddTransient<FrmMenu>();

            services.AddTransient<IbgeService>();

            using var serviceProvider = services.BuildServiceProvider();

            // Cria um escopo para os serviços do formulário
            using var scope = serviceProvider.CreateScope();

            // Resolve o formulário e suas dependências automaticamente
            var form = scope.ServiceProvider.GetRequiredService<FrmMenu>();

            Application.Run(form);
        }
    }
}