using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace Pokemon
{
    public partial class Form1 : Form
    {
        private readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

    
        private void Form1_Load(object sender, EventArgs e)
        {

        }

      
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Digite o nome do Pokémon!");
                return;
            }

            try
            {
                string url = $"https://pokeapi.co/api/v2/pokemon/{nome}";
                var response = await httpClient.GetStringAsync(url);

                var dados = JsonSerializer.Deserialize<Pokemon>(response);

                txtAltura.Text = dados.height.ToString();
                txtPeso.Text = dados.weight.ToString();

                txtHabilidade.Text = string.Join(", ",
                    dados.abilities.Select(a => a.ability.name));
            }
            catch
            {
                MessageBox.Show("Pokémon não encontrado!");
            }
        }
    }
}

