using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViaCEP
{
    public class DTO
    {
        public class CepResponse
        {
            public string cep { get; set; }
            public string logradouro { get; set; }
            public string bairro { get; set; }
            public string localidade { get; set; } 
            public string uf {  get; set; }
            public string erro { get; set; }    



        }
    }
}
