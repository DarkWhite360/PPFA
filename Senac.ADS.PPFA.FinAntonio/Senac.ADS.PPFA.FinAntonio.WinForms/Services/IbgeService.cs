using System.Net.Http.Json;
using Senac.ADS.PPFA.FinAntonio.WinForms.DTOs;

namespace Senac.ADS.PPFA.FinAntonio.WinForms.Services
{
    public class IbgeService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        private const string UrlBase =
            "https://servicodados.ibge.gov.br/api/v1/localidades/";

        public async Task<List<IbgeEstado>> ListarEstadosAsync()
        {
            string url = $"{UrlBase}estados";

            var estados =
                await _httpClient.GetFromJsonAsync<List<IbgeEstado>>(url);

            return estados ?? new List<IbgeEstado>();
        }

        public async Task<List<IbgeMunicipio>> ListarMunicipiosAsync(int idEstado)
        {
            string url = $"{UrlBase}estados/{idEstado}/municipios";

            var municipios =
                await _httpClient.GetFromJsonAsync<List<IbgeMunicipio>>(url);

            return municipios ?? new List<IbgeMunicipio>();
        }
    }
}
