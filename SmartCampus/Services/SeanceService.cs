using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SmartCampus.Data;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    public static class SeanceService
    {
        // LISTER LES SEANCES

        public static List<Seance> Lister()
        {
            List<Seance> seances = new List<Seance>();

            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"SELECT s.Id, s.MatiereId, m.Nom,
                            s.Jour, s.HeureDebut,
                            s.HeureFin, s.Salle
                            FROM Seances s
                            INNER JOIN Matieres m
                            ON s.MatiereId = m.Id
                            WHERE m.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                seances.Add(new Seance
                {
                    Id = reader.GetInt32(0),
                    MatiereId = reader.GetInt32(1),
                    Matiere = reader.GetString(2),
                    Jour = reader.GetString(3),
                    HeureDebut = reader.GetTimeSpan(4),
                    HeureFin = reader.GetTimeSpan(5),
                    Salle = reader.GetString(6)
                });
            }

            return seances;
        }

        // AJOUTER UNE SEANCE

        public static int? Ajouter(Seance seance)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"INSERT INTO Seances
                            (MatiereId, Jour, HeureDebut,
                             HeureFin, Salle)
                            OUTPUT INSERTED.Id
                            SELECT Id, @Jour, @HeureDebut,
                                   @HeureFin, @Salle
                            FROM Matieres
                            WHERE Id = @MatiereId
                            AND UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, seance);

            object? resultat = cmd.ExecuteScalar();

            return resultat is int id ? id : null;
        }

        // MODIFIER UNE SEANCE

        public static bool Modifier(Seance seance)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"UPDATE s
                            SET s.MatiereId = @MatiereId,
                                s.Jour = @Jour,
                                s.HeureDebut = @HeureDebut,
                                s.HeureFin = @HeureFin,
                                s.Salle = @Salle
                            FROM Seances s
                            JOIN Matieres m
                            ON s.MatiereId = m.Id
                            JOIN Matieres nouvelle
                            ON nouvelle.Id = @MatiereId
                            WHERE s.Id = @Id
                            AND m.UtilisateurId = @UtilisateurId
                            AND nouvelle.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, seance);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = seance.Id;

            return cmd.ExecuteNonQuery() == 1;
        }

        // SUPPRIMER UNE SEANCE

        public static bool Supprimer(int id)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"DELETE s
                            FROM Seances s
                            INNER JOIN Matieres m
                            ON s.MatiereId = m.Id
                            WHERE s.Id = @Id
                            AND m.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = id;

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            return cmd.ExecuteNonQuery() == 1;
        }

        // PARAMETRES SQL

        private static void AjouterParametres(
            SqlCommand cmd, Seance seance)
        {
            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            cmd.Parameters.Add("@MatiereId", SqlDbType.Int)
                .Value = seance.MatiereId;

            cmd.Parameters.Add("@Jour", SqlDbType.NVarChar, 10)
                .Value = seance.Jour;

            cmd.Parameters.Add("@HeureDebut", SqlDbType.Time)
                .Value = seance.HeureDebut;

            cmd.Parameters.Add("@HeureFin", SqlDbType.Time)
                .Value = seance.HeureFin;

            cmd.Parameters.Add("@Salle", SqlDbType.NVarChar, 50)
                .Value = seance.Salle;
        }
    }
}