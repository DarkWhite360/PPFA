namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Data
{
    public static class DatabaseConfiguration
    {
        public static string GetConnectionString()
        {
            var servidor = "localhost";
            var porta = "3306";
            var bancoDados = "FinAntonio";
            var usuario = "root";
            var senha = "@AntonioWhite360";

            return $"Server={servidor};Port={porta};Database={bancoDados};User={usuario};Password={senha};";
        }
    }
}