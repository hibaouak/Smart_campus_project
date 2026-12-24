namespace SmartCampus.Models
{
    public class Matiere
    {
        public int Id { get; set; }

        public string Nom { get; set; } = "";

        public string Professeur { get; set; } = "";

        public int Coefficient { get; set; }
    }
}