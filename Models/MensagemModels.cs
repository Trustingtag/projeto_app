namespace projeto_app.Models
{
    public class MensagemModels
    {
        public int ID { get; set; }
        public string Texto { get; set; } = string.Empty;
        public int ComputadorID { get; set; }
    }
}