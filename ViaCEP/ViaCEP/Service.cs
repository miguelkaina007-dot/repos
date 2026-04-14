using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static ViaCEP.DTO;

namespace ViaCEP
{
    public class Service
    {
        private readonly HttpClient requisicao;
        public Service(HttpClient httpClient)
        {
            requisicao = httpClient;

        }
        public async Task<CepResponse> BuscarCepAsync(string cep)
        {
            try
            { 

           string url = $"https://viacep.com.br/ws/{cep}/json/";

            HttpResponseMessage responde = await requisicao.GetAsync(url);
            if (!responde.IsSuccessStatusCode)
                return null;
            string json = await responde.Content.ReadAsStringAsync();
            var dados = JsonSerializer.Deserialize<CepResponse>(json);

            if (dados.erro == "true")
                return null;

            return dados;
            }
            catch
            {
                return null;


            }
        }
    }
}

