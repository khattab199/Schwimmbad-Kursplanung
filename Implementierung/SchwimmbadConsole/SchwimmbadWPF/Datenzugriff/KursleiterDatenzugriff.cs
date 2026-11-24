
using SchwimmbadWPF.Daten;
using SchwimmbadWPF.Modelle;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SchwimmbadWPF.Datenzugriff
{
    public class KursleiterDatenzugriff
    {
        private readonly DatenbankVerbindung datenbank =
            new DatenbankVerbindung();

        public List<Kursleiter> AlleKursleiterLaden()
        {
            List<Kursleiter> kursleiterListe =
                new List<Kursleiter>();

            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                string abfrage = @"
                    SELECT KursleiterID, Vorname, Nachname,
                           Telefon, Email
                    FROM Kursleiter
                    ORDER BY KursleiterID";

                using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    using (SqlDataReader reader =
                           befehl.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Kursleiter kursleiter = new Kursleiter();

                            kursleiter.KursleiterID =
                                (int)reader["KursleiterID"];

                            kursleiter.Vorname =
                                reader["Vorname"].ToString();

                            kursleiter.Nachname =
                                reader["Nachname"].ToString();

                            kursleiter.Telefon =
                                reader["Telefon"].ToString();

                            kursleiter.Email =
                                reader["Email"].ToString();

                            kursleiterListe.Add(kursleiter);
                        }
                    }
                }
            }

            return kursleiterListe;
        }



        public int AnzahlKursleiterLaden()
        {
            int anzahl = 0;

            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                string abfrage = "SELECT COUNT(*) FROM Kursleiter";

                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    anzahl = (int)befehl.ExecuteScalar();
                }
            }

            return anzahl;
        }




        /// <summary>
        /// Speichert einen neuen Kursleiter in der Datenbank.
        /// </summary>
        /// <param name="kursleiter">Die Daten des neuen Kursleiters.</param>
        public void KursleiterSpeichern(Kursleiter kursleiter)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                // SQL-Befehl zum Einfügen eines neuen Kursleiters
                string abfrage = @"
            INSERT INTO Kursleiter
            (Vorname, Nachname, Telefon, Email)
            VALUES
            (@Vorname, @Nachname, @Telefon, @Email)";

                using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    // Werte des Kursleiters an den SQL-Befehl übergeben
                    befehl.Parameters.AddWithValue(
                        "@Vorname", kursleiter.Vorname);

                    befehl.Parameters.AddWithValue(
                        "@Nachname", kursleiter.Nachname);

                    befehl.Parameters.AddWithValue(
                        "@Telefon", kursleiter.Telefon);

                    befehl.Parameters.AddWithValue(
                        "@Email", kursleiter.Email);

                    // Kursleiter in der Datenbank speichern
                    befehl.ExecuteNonQuery();
                }
            }
        }





        /// <summary>
        /// Aktualisiert die Daten eines vorhandenen Kursleiters.
        /// </summary>
        /// <param name="kursleiter">Der Kursleiter mit den geänderten Daten.</param>
        public void KursleiterAktualisieren(Kursleiter kursleiter)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                // SQL-Befehl zum Aktualisieren der Kursleiterdaten
                string abfrage = @"
            UPDATE Kursleiter
            SET Vorname = @Vorname,
                Nachname = @Nachname,
                Telefon = @Telefon,
                Email = @Email
            WHERE KursleiterID = @KursleiterID";

                using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    // Werte an die SQL-Parameter übergeben
                    befehl.Parameters.AddWithValue("@Vorname", kursleiter.Vorname);
                    befehl.Parameters.AddWithValue("@Nachname", kursleiter.Nachname);
                    befehl.Parameters.AddWithValue("@Telefon", kursleiter.Telefon);
                    befehl.Parameters.AddWithValue("@Email", kursleiter.Email);
                    befehl.Parameters.AddWithValue("@KursleiterID", kursleiter.KursleiterID);

                    // SQL-Befehl ausführen
                    befehl.ExecuteNonQuery();
                }
            }
        }






        /// <summary>
        /// Löscht einen Kursleiter und alle seine Kurszuordnungen.
        /// </summary>
        /// <param name="kursleiterID">ID des zu löschenden Kursleiters.</param>
        public void KursleiterLoeschen(int kursleiterID)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                // Transaktion starten, damit beide Löschvorgänge zusammengehören
                using (SqlTransaction transaktion =
                       verbindung.BeginTransaction())
                {
                    try
                    {
                        // Zuerst alle Kurszuordnungen des Kursleiters löschen
                        string zuordnungLoeschen = @"
                    DELETE FROM KursKursleiter
                    WHERE KursleiterID = @KursleiterID";

                        using (SqlCommand befehl =
                               new SqlCommand(
                                   zuordnungLoeschen,
                                   verbindung,
                                   transaktion))
                        {
                            befehl.Parameters.AddWithValue(
                                "@KursleiterID", kursleiterID);

                            befehl.ExecuteNonQuery();
                        }

                        // Danach den Kursleiter selbst löschen
                        string kursleiterLoeschen = @"
                    DELETE FROM Kursleiter
                    WHERE KursleiterID = @KursleiterID";

                        using (SqlCommand befehl =
                               new SqlCommand(
                                   kursleiterLoeschen,
                                   verbindung,
                                   transaktion))
                        {
                            befehl.Parameters.AddWithValue(
                                "@KursleiterID", kursleiterID);

                            befehl.ExecuteNonQuery();
                        }

                        // Beide Löschvorgänge bestätigen
                        transaktion.Commit();
                    }
                    catch
                    {
                        // Bei einem Fehler alle Änderungen rückgängig machen
                        transaktion.Rollback();

                        // Fehler an die aufrufende Methode weitergeben
                        throw;
                    }
                }
            }
        }




        /// <summary>
        /// Ordnet einen Kursleiter einem Schwimmkurs zu.
        /// </summary>
        /// <param name="kursleiterID">ID des ausgewählten Kursleiters.</param>
        /// <param name="kursID">ID des ausgewählten Schwimmkurses.</param>
        public void KursZuordnen(int kursleiterID, int kursID)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                // Prüfen, ob diese Zuordnung bereits existiert
                string pruefung = @"
            SELECT COUNT(*)
            FROM KursKursleiter
            WHERE KursleiterID = @KursleiterID
              AND KursID = @KursID";

                using (SqlCommand pruefBefehl =
                       new SqlCommand(pruefung, verbindung))
                {
                    pruefBefehl.Parameters.AddWithValue(
                        "@KursleiterID", kursleiterID);

                    pruefBefehl.Parameters.AddWithValue(
                        "@KursID", kursID);

                    int anzahl = (int)pruefBefehl.ExecuteScalar();

                    // Eine doppelte Zuordnung verhindern
                    if (anzahl > 0)
                    {
                        throw new InvalidOperationException(
                            "Dieser Kursleiter ist diesem Kurs bereits zugeordnet.");
                    }
                }

                // Neue Zuordnung in der Datenbank speichern
                string abfrage = @"
            INSERT INTO KursKursleiter
            (KursID, KursleiterID)
            VALUES
            (@KursID, @KursleiterID)";

                using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    befehl.Parameters.AddWithValue("@KursID", kursID);
                    befehl.Parameters.AddWithValue("@KursleiterID", kursleiterID);

                    befehl.ExecuteNonQuery();
                }
            }
        }








        /// <summary>
        /// Lädt alle Kursleiter-Kurs-Zuordnungen aus der Datenbank.
        /// </summary>
        /// <returns>Eine Liste aller Kursleiter-Zuordnungen.</returns>
        public List<KursKursleiter> AlleZuordnungenLaden()
        {
            // Liste für alle gefundenen Zuordnungen erstellen
            List<KursKursleiter> zuordnungen =
                new List<KursKursleiter>();

            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                // Kursleiter und Kurse über die Zuordnungstabelle verbinden
                string abfrage = @"
            SELECT
                kk.KursID,
                kk.KursleiterID,
                k.Kursname,
                kl.Vorname,
                kl.Nachname
            FROM KursKursleiter kk
            INNER JOIN Kurs k
                ON kk.KursID = k.KursID
            INNER JOIN Kursleiter kl
                ON kk.KursleiterID = kl.KursleiterID
            ORDER BY kl.Nachname, k.Kursname";

                using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    // Abfrage ausführen und Ergebnisse lesen
                    using (SqlDataReader reader = befehl.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Eine neue Zuordnung erstellen
                            KursKursleiter zuordnung = new KursKursleiter();

                            zuordnung.KursID =
                                (int)reader["KursID"];

                            zuordnung.KursleiterID =
                                (int)reader["KursleiterID"];

                            zuordnung.Kursname =
                                reader["Kursname"].ToString();

                            zuordnung.Vorname =
                                reader["Vorname"].ToString();

                            zuordnung.Nachname =
                                reader["Nachname"].ToString();

                            // Zuordnung zur Liste hinzufügen
                            zuordnungen.Add(zuordnung);
                        }
                    }
                }
            }

            // Alle gefundenen Zuordnungen zurückgeben
            return zuordnungen;
        }




    }
}
