using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FraseAleatoria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {

            string url = "https://estevaorada.com/aulas/api/frases/";


            // Limitar a utilização do webclient dentro do escopo:
            using (WebClient navegador = new WebClient())
            {
                string conteudo = navegador.DownloadString(url);
                // Converter para UTF-8 (corrigir a acentuação)
                conteudo = Encoding.UTF8.GetString(Encoding.Default.GetBytes(conteudo));
                // Instanciar um obj do tipo Endereco
                GerarFrase gerarFrase = new GerarFrase();
                gerarFrase = JsonConvert.DeserializeObject<GerarFrase>(conteudo);

                if (!string.IsNullOrEmpty(gerarFrase.Frase))
                {
                    lblFrase.Text = gerarFrase.Frase;  // Atualiza o label com a frase recebida
                }
                else
                {
                    lblFrase.Text = "Nenhuma frase encontrada.";
                }
            }
        }
    }
}
