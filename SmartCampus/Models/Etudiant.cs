using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SmartCampus.Models
{
    public class Etudiant
    {
        public string NomComplet { get; set; } = "";

        public string Email { get; set; } = "";

        public string Filiere { get; set; } = "";

        public string Niveau { get; set; } = "";

        public string NumeroEtudiant { get; set; } = "";

        public string Telephone { get; set; } = "";

        // Champs encore vides, dans l'ordre du formulaire

        [JsonIgnore]
        public List<string> ChampsManquants
        {
            get
            {
                var manquants = new List<string>();

                if (string.IsNullOrWhiteSpace(NomComplet))
                    manquants.Add("nom complet");

                if (string.IsNullOrWhiteSpace(Email))
                    manquants.Add("adresse e-mail");

                if (string.IsNullOrWhiteSpace(Filiere))
                    manquants.Add("filière");

                if (string.IsNullOrWhiteSpace(Niveau))
                    manquants.Add("niveau");

                if (string.IsNullOrWhiteSpace(NumeroEtudiant))
                    manquants.Add("numéro étudiant");

                if (string.IsNullOrWhiteSpace(Telephone))
                    manquants.Add("téléphone");

                return manquants;
            }
        }

        // Pourcentage du profil rempli (6 champs)

        [JsonIgnore]
        public int TauxCompletion =>
            (6 - ChampsManquants.Count) * 100 / 6;
    }
}
