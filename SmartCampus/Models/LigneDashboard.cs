namespace SmartCampus.Models
{
    // Une ligne affichée dans les listes du tableau de bord

    public class LigneDashboard
    {
        public string Titre { get; set; } = "";

        public string Detail { get; set; } = "";

        public string Echeance { get; set; } = "";

        public bool EstUrgent { get; set; }
    }
}
