using System;
using System.IO;
using System.Text.Json;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    // Garde le profil dans un fichier local, pour le retrouver
    // après une déconnexion ou un redémarrage.
    // A remplacer par SQL Server quand la base sera prête.

    public class ProfilService
    {
        private readonly string chemin;

        public ProfilService()
            : this(Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SmartCampus",
                "profil.json"))
        {
        }

        public ProfilService(string chemin)
        {
            this.chemin = chemin;
        }

        // CHARGER : PROFIL VIDE SI LE FICHIER EST ABSENT OU ILLISIBLE

        public Etudiant Charger()
        {
            try
            {
                if (!File.Exists(chemin))
                    return new Etudiant();

                Etudiant? lu = JsonSerializer.Deserialize<Etudiant>(
                    File.ReadAllText(chemin));

                return new Etudiant
                {
                    NomComplet = lu?.NomComplet ?? "",

                    Email = lu?.Email ?? "",

                    Filiere = lu?.Filiere ?? "",

                    Niveau = lu?.Niveau ?? "",

                    NumeroEtudiant = lu?.NumeroEtudiant ?? "",

                    Telephone = lu?.Telephone ?? ""
                };
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is JsonException)
            {
                return new Etudiant();
            }
        }

        // ENREGISTRER : FAUX SI LE FICHIER N'A PAS PU ETRE ECRIT

        public bool Enregistrer(Etudiant etudiant)
        {
            try
            {
                string? dossier = Path.GetDirectoryName(chemin);

                if (!string.IsNullOrEmpty(dossier))
                    Directory.CreateDirectory(dossier);

                File.WriteAllText(
                    chemin, JsonSerializer.Serialize(etudiant));

                return true;
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
