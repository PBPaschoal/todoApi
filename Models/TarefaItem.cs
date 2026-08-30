namespace TodoApi.Models
{
    public class TarefaItem
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public bool Concluida { get; set; } = false;

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}