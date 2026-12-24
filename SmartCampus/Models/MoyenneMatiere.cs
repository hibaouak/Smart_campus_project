namespace SmartCampus.Models
{
    // Moyenne d'une matière, calculée à partir de ses notes

    public class MoyenneMatiere
    {
        public string Matiere { get; set; } = "";

        public int Coefficient { get; set; }

        public decimal Moyenne { get; set; }

        // Texte affiché, par exemple "12,50 / 20"

        public string Texte { get; set; } = "";

        public string TexteCoefficient => "Coef. " + Coefficient;

        public bool EstFaible => Moyenne < 10;
    }
}
