using System.Collections.Generic;

namespace projeto_app.Models
{
    public class SalaModels
    {
        public int ID { get; set; }
        public string Sala_Num { get; set; } = string.Empty;
        public List<ComputadorModels> Computadores { get; set; } = new List<ComputadorModels>();
    }
}