using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace suivitvaccin
{
    public class BaseDeDonnees
    {
        private string connectionString = "Server=localhost;Database=db_vaccin;Uid=root;Pwd=;";

        // Sauvegardes (INSERT)
        public void SauvegarderMaman(Maman m)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO mamans (id, nom, email) VALUES (@id, @nom, @email)";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", m.Id.ToString());
                cmd.Parameters.AddWithValue("@nom", m.Nom);
                cmd.Parameters.AddWithValue("@email", m.Email);
                cmd.ExecuteNonQuery();
            }
        }

        public void SauvegarderEnfant(Enfant e)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO enfants (id, maman_id, nom, date_naissance) VALUES (@id, @mid, @nom, @date)";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", e.Id.ToString());
                cmd.Parameters.AddWithValue("@mid", e.MamanId.ToString());
                cmd.Parameters.AddWithValue("@nom", e.Nom);
                cmd.Parameters.AddWithValue("@date", e.DateNaissance);
                cmd.ExecuteNonQuery();
            }
        }

        public void SauvegarderSuivi(SuiviVaccin s)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO suivis (enfant_id, nom_vaccin, date_prevue) VALUES (@eid, @nom, @date)";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@eid", s.EnfantId.ToString());
                cmd.Parameters.AddWithValue("@nom", s.NomVaccin);
                cmd.Parameters.AddWithValue("@date", s.DatePrevue);
                cmd.ExecuteNonQuery();
            }
        }

        // Lectures (SELECT) - CORRECTION TYPE DE RETOUR
        public List<SuiviVaccin> ChargerSuivisAnotifier()
        {
            var liste = new List<SuiviVaccin>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT id, enfant_id, nom_vaccin, date_prevue FROM suivis WHERE rappel_envoye = 0";
                var cmd = new MySqlCommand(sql, conn);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        liste.Add(new SuiviVaccin
                        {
                            IdSql = rdr.GetInt32(0),
                            EnfantId = Guid.Parse(rdr.GetString(1)),
                            NomVaccin = rdr.GetString(2),
                            DatePrevue = rdr.GetDateTime(3)
                        });
                    }
                }
            }
            return liste;
        }

        public List<VaccinReference> ChargerVaccinsReference()
        {
            var liste = new List<VaccinReference>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT nom, mois_apres_naissance FROM vaccins_reference", conn);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        liste.Add(new VaccinReference
                        {
                            Nom = rdr.GetString(0),
                            MoisApresNaissance = rdr.GetInt32(1)
                        });
                    }
                }
            }
            return liste;
        }

        public List<Maman> ChargerMamans()
        {
            var liste = new List<Maman>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT id, nom, email FROM mamans", conn);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        liste.Add(new Maman
                        {
                            Id = Guid.Parse(rdr.GetString(0)),
                            Nom = rdr.GetString(1),
                            Email = rdr.GetString(2)
                        });
                    }
                }
            }
            return liste;
        }

        public Maman TrouverMamanParEnfant(Guid enfantId)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT m.nom, m.email FROM mamans m JOIN enfants e ON m.id = e.maman_id WHERE e.id = @eid";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@eid", enfantId.ToString());
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read()) return new Maman { Nom = rdr.GetString(0), Email = rdr.GetString(1) };
                }
            }
            return null;
        }

        public string TrouverNomEnfant(Guid enfantId)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT nom FROM enfants WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", enfantId.ToString());
                return cmd.ExecuteScalar()?.ToString();
            }
        }

        public void AfficherToutLeSuivi()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT e.nom, s.nom_vaccin, s.date_prevue, s.rappel_envoye FROM suivis s JOIN enfants e ON s.enfant_id = e.id";
                var cmd = new MySqlCommand(sql, conn);
                using (var rdr = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n--- CALENDRIER GLOBAL ---");
                    while (rdr.Read())
                    {
                        string statut = rdr.GetInt32(3) == 1 ? "[Notifié]" : "[En attente]";
                        Console.WriteLine($"{rdr.GetString(0)} | {rdr.GetString(1)} | {rdr.GetDateTime(2):dd/MM/yyyy} | {statut}");
                    }
                }
            }
        }
        public void MarquerRappelEnvoye(int idSql)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("UPDATE suivis SET rappel_envoye = 1 WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", idSql);
                cmd.ExecuteNonQuery();
            }
        }
    }
}