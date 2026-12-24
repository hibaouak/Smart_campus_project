using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SmartCampus.Data;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    public static class MatiereService
    {
        // LISTER LES MATIERES
        public static List<Matiere> Lister()
        {
            List<Matiere> matieres = new List<Matiere>();

            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"SELECT Id, Nom, Professeur, Coefficient
                            FROM Matieres
                            WHERE UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                matieres.Add(new Matiere
                {
                    Id = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Professeur = reader.GetString(2),
                    Coefficient = reader.GetInt32(3)
                });
            }

            return matieres;
        }

        // AJOUTER UNE MATIERE
        public static int Ajouter(Matiere matiere)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"INSERT INTO Matieres
                            (UtilisateurId, Nom, Professeur, Coefficient)
                            OUTPUT INSERTED.Id
                            VALUES
                            (@UtilisateurId, @Nom, @Professeur, @Coefficient)";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, matiere);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // MODIFIER UNE MATIERE
        public static bool Modifier(Matiere matiere)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"UPDATE Matieres
                            SET Nom = @Nom,
                                Professeur = @Professeur,
                                Coefficient = @Coefficient
                            WHERE Id = @Id
                            AND UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, matiere);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = matiere.Id;

            return cmd.ExecuteNonQuery() == 1;
        }

        // SUPPRIMER UNE MATIERE
        public static bool Supprimer(int id)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"DELETE FROM Matieres
                            WHERE Id = @Id
                            AND UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = id;

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            return cmd.ExecuteNonQuery() == 1;
        }

        // PARAMETRES COMMUNS
        private static void AjouterParametres(
            SqlCommand cmd, Matiere matiere)
        {
            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            cmd.Parameters.Add("@Nom", SqlDbType.NVarChar, 150)
                .Value = matiere.Nom;

            cmd.Parameters.Add("@Professeur", SqlDbType.NVarChar, 100)
                .Value = matiere.Professeur;

            cmd.Parameters.Add("@Coefficient", SqlDbType.Int)
                .Value = matiere.Coefficient;
        }
    }
}