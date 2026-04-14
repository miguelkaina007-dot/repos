using System.Security.Policy;

namespace ViaCEP
{
    public partial class Form1 : Form
    {
        private readonly Service cepServico;
    
        public Form1()
        {
            InitializeComponent();

            var httpCleint = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(10)
            };
            cepServico = new Service(httpCleint);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string cep = txtCEP.Text.Replace("-", "").Trim();
            
            if (cep.Length != 8)
            {
                MessageBox.Show("CEP inválido");
                return;
            }
            btnBuscar.Enabled = false;
            var resultado = await cepServico.BuscarCepAsync(cep);

            btnBuscar.Enabled = true;

            if (resultado == null)
            {
                MessageBox.Show("CEP não encontrado ou erro na API");
                return;
            }
            txtLogradouro.Text = resultado.logradouro;
            txtBairro.Text = resultado.bairro;
            txtCidade.Text = resultado.localidade;
            txtUF.Text = resultado.uf;

        }
    }
}
