using System.Collections.Generic;

namespace projeto_app.Models
{
    public class ComputadorModels
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int SalaModelsID { get; set; }
        public System.DateTime DataPostagem { get; set; }
        public List<MensagemModels> Mensagens { get; set; } = new List<MensagemModels>();
    }
}