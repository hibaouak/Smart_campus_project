using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SmartCampus.Data;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    public static class ExamenService
    {
        // LISTER
        public static List<Examen> Lister()
        {
            List<Examen> examens = new List<Examen>();

            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"SELECT e.Id, e.MatiereId, m.Nom,
                            e.[Type], e.DateExamen,
                            e.Salle, e.Note
                            FROM Examens e
                            JOIN Matieres m
                            ON e.MatiereId = m.Id
                            WHERE m.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                examens.Add(new Examen
                {
                    Id = reader.GetInt32(0),
                    MatiereId = reader.GetInt32(1),
                    Matiere = reader.GetString(2),
                    Type = reader.GetString(3),
                    DateExamen = reader.GetDateTime(4),
                    Salle = reader.GetString(5),
                    Note = reader.IsDBNull(6)
                        ? null
                        : reader.GetDecimal(6)
                });
            }

            return examens;
        }

        // AJOUTER
        public static int? Ajouter(Examen examen)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"INSERT INTO Examens
                            (MatiereId, [Type], DateExamen,
                             Salle, Note)
                            OUTPUT INSERTED.Id
                            SELECT Id, @Type, @DateExamen,
                                   @Salle, @Note
                            FROM Matieres
                            WHERE Id = @MatiereId
                            AND UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, examen);

            object? resultat = cmd.ExecuteScalar();

            return resultat is int id ? id : null;
        }

        // MODIFIER
        public static bool Modifier(Examen examen)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"UPDATE e
                            SET MatiereId = @MatiereId,
                                [Type] = @Type,
                                DateExamen = @DateExamen,
                                Salle = @Salle,
                                Note = @Note
                            FROM Examens e
                            JOIN Matieres m
                            ON e.MatiereId = m.Id
                            JOIN Matieres nouvelle
                            ON nouvelle.Id = @MatiereId
                            WHERE e.Id = @Id
                            AND m.UtilisateurId = @UtilisateurId
                            AND nouvelle.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, examen);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = examen.Id;

            return cmd.ExecuteNonQuery() == 1;
        }

        // SUPPRIMER
        public static bool Supprimer(int id)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"DELETE e
                            FROM Examens e
                            JOIN Matieres m
                            ON e.MatiereId = m.Id
                            WHERE e.Id = @Id
                            AND m.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            return cmd.ExecuteNonQuery() == 1;
        }

        // PARAMETRES SQL
        private static void AjouterParametres(
            SqlCommand cmd, Examen examen)
        {
            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            cmd.Parameters.Add("@MatiereId", SqlDbType.Int)
                .Value = examen.MatiereId;

            cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 30)
                .Value = examen.Type;

            cmd.Parameters.Add("@DateExamen", SqlDbType.Date)
                .Value = examen.DateExamen.Date;

            cmd.Parameters.Add("@Salle", SqlDbType.NVarChar, 50)
                .Value = examen.Salle;

            SqlParameter note =
                cmd.Parameters.Add("@Note", SqlDbType.Decimal);

            note.Precision = 5;
            note.Scale = 2;

            note.Value = examen.Note.HasValue
                ? (object)examen.Note.Value
                : DBNull.Value;
        }
    }
}