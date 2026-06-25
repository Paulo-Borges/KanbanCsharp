namespace KanbanCsharp.Models
{
    public class AtividadeModel
    {
        public int Id { get; set; }
        public int Matricula { get; set; }
        public string titulo { get; set; }
        public  string Descricao { get; set; }
        public DateTime? DataCriacao { get; set; } = DateTime.Now;
    }
}
