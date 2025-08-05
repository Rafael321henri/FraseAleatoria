using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraseAleatoria
{
    internal class GerarFrase
    {
        [JsonProperty("frase")]
        public string Frase { get; set; }
    }
}
