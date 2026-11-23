
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SchwimmbadWPF.Daten;
using SchwimmbadWPF.Modelle;

namespace SchwimmbadWPF.Datenzugriff
{
    public class TeilnehmerDatenzugriff
    {
        private readonly DatenbankVerbindung datenbank =
            new DatenbankVerbindung();

        public List<Teilnehmer> AlleTeilnehmerLaden()
        {
            List<Teilnehmer> teilnehmerListe =
                new List<Teilnehmer>();

            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                string abfrage = @"
                   SELECT
                        t.TeilnehmerID,
                        t.Vorname,
                        t.Nachname,
                        t.Geburtsdatum,
                        t.Telefon,
                        t.Email,
                        kt.KursID,
                        k.Kursname
                    FROM Teilnehmer t
                    LEFT JOIN KursTeilnehmer kt
                        ON t.TeilnehmerID = kt.TeilnehmerID
                    LEFT JOIN Kurs k
                        ON kt.KursID = k.KursID
                    ORDER BY t.TeilnehmerID";

                using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    using (SqlDataReader reader =
                           befehl.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Teilnehmer teilnehmer = new Teilnehmer();

                            teilnehmer.TeilnehmerID =
                                (int)reader["TeilnehmerID"];

                            teilnehmer.Vorname =
                                reader["Vorname"].ToString();

                            teilnehmer.Nachname =
                                reader["Nachname"].ToString();

                            teilnehmer.Geburtsdatum =
                                Convert.ToDateTime(reader["Geburtsdatum"]);

                            teilnehmer.Telefon =
                                reader["Telefon"].ToString();

                            teilnehmer.Email =
                                reader["Email"].ToString();

                            // KursID übernehmen, falls der Teilnehmer einem Kurs zugeordnet ist
                            if (reader["KursID"] != DBNull.Value)
                            {
                                teilnehmer.KursID = Convert.ToInt32(reader["KursID"]);
                            }
                            else
                            {
                                // 0 bedeutet: Der Teilnehmer hat noch keinen Kurs
                                teilnehmer.KursID = 0;
                            }

                            // Kursname übernehmen oder "Kein Kurs" anzeigen
                            if (reader["Kursname"] != DBNull.Value)
                            {
                                teilnehmer.Kursname = reader["Kursname"].ToString();
                            }
                            else
                            {
                                teilnehmer.Kursname = "Kein Kurs";
                            }

                            teilnehmerListe.Add(teilnehmer);
                        }
                    }
                }
            }

            return teilnehmerListe;
        }







        public int AnzahlTeilnehmerLaden()
        {
            int anzahl = 0;

            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                string abfrage = "SELECT COUNT(*) FROM Teilnehmer";

                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    anzahl = (int)befehl.ExecuteScalar();
                }
            }

            return anzahl;
        }




        public int AnzahlAnmeldungenLaden()
        {
            int anzahl = 0;

            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                string abfrage = "SELECT COUNT(*) FROM KursTeilnehmer";

                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    anzahl = (int)befehl.ExecuteScalar();
                }
            }

            return anzahl;
        }



        /// <summary>
        /// Speichert einen neuen Teilnehmer in der Datenbank.
        /// </summary>
        /// <param name="teilnehmer">Der Teilnehmer mit seinen persönlichen Daten.</param>
        public int TeilnehmerSpeichern(Teilnehmer teilnehmer)
        {
            // Verbindung zur SQL-Datenbank öffnen
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                // SQL-Befehl zum Einfügen eines neuen Teilnehmers vorbereiten
                string abfrage = @"
            INSERT INTO Teilnehmer
            (Vorname, Nachname, Geburtsdatum, Telefon, Email)
            VALUES
            (@Vorname, @Nachname, @Geburtsdatum, @Telefon, @Email);
                         SELECT CAST(SCOPE_IDENTITY() AS int);";

                // SQL-Befehl mit der Datenbankverbindung erstellen
                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    // Teilnehmerdaten an den SQL-Befehl übergeben
                    befehl.Parameters.AddWithValue("@Vorname", teilnehmer.Vorname);
                    befehl.Parameters.AddWithValue("@Nachname", teilnehmer.Nachname);
                    befehl.Parameters.AddWithValue("@Geburtsdatum", teilnehmer.Geburtsdatum);
                    befehl.Parameters.AddWithValue("@Telefon", teilnehmer.Telefon);
                    befehl.Parameters.AddWithValue("@Email", teilnehmer.Email);

                    
                    // Die automatisch erzeugte TeilnehmerID zurückgeben
                    return Convert.ToInt32(befehl.ExecuteScalar());
                }
            }
        }




        /// <summary>
        /// Aktualisiert die Daten eines vorhandenen Teilnehmers.
        /// </summary>
        /// <param name="teilnehmer">Der Teilnehmer mit den geänderten Daten.</param>
        public void TeilnehmerAktualisieren(Teilnehmer teilnehmer)
        {
            // Verbindung zur SQL-Datenbank öffnen
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                // SQL-Befehl zum Aktualisieren des Teilnehmers vorbereiten
                string abfrage = @"
            UPDATE Teilnehmer
            SET Vorname = @Vorname,
                Nachname = @Nachname,
                Geburtsdatum = @Geburtsdatum,
                Telefon = @Telefon,
                Email = @Email
            WHERE TeilnehmerID = @TeilnehmerID";

                // SQL-Befehl mit der Datenbankverbindung erstellen
                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    // TeilnehmerID bestimmt, welcher Datensatz geändert wird
                    befehl.Parameters.AddWithValue("@TeilnehmerID", teilnehmer.TeilnehmerID);

                    // Die neuen Teilnehmerdaten übergeben
                    befehl.Parameters.AddWithValue("@Vorname", teilnehmer.Vorname);
                    befehl.Parameters.AddWithValue("@Nachname", teilnehmer.Nachname);
                    befehl.Parameters.AddWithValue("@Geburtsdatum", teilnehmer.Geburtsdatum);
                    befehl.Parameters.AddWithValue("@Telefon", teilnehmer.Telefon);
                    befehl.Parameters.AddWithValue("@Email", teilnehmer.Email);

                    // SQL-Befehl ausführen und Datensatz aktualisieren
                    befehl.ExecuteNonQuery();
                }
            }
        }





        /// <summary>
        /// Löscht einen Teilnehmer anhand seiner TeilnehmerID.
        /// </summary>
        /// <param name="teilnehmerID">Die ID des zu löschenden Teilnehmers.</param>
        public void TeilnehmerLoeschen(int teilnehmerID)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                // Transaktion starten, damit alle Löschvorgänge zusammengehören
                using (SqlTransaction transaktion = verbindung.BeginTransaction())
                {
                    try
                    {
                        // Zuerst alle Kursanmeldungen des Teilnehmers löschen
                        string abfrage = @"
                    DELETE FROM KursTeilnehmer
                    WHERE TeilnehmerID = @TeilnehmerID;

                    -- Danach den Teilnehmer selbst löschen
                    DELETE FROM Teilnehmer
                    WHERE TeilnehmerID = @TeilnehmerID;";

                        // SQL-Befehl mit Verbindung und Transaktion erstellen
                        using (SqlCommand befehl = new SqlCommand(
                            abfrage, verbindung, transaktion))
                        {
                            // TeilnehmerID an den SQL-Befehl übergeben
                            befehl.Parameters.AddWithValue(
                                "@TeilnehmerID", teilnehmerID);

                            // Beide Löschbefehle ausführen
                            befehl.ExecuteNonQuery();
                        }

                        // Änderungen in der Datenbank bestätigen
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
        /// Ordnet einem Teilnehmer einen Kurs zu oder ändert seine bisherige Kurszuordnung.
        /// </summary>
        /// <param name="teilnehmerID">Die ID des Teilnehmers.</param>
        /// <param name="kursID">Die ID des ausgewählten Kurses. 0 bedeutet kein Kurs.</param>
        public void TeilnehmerKursAktualisieren(int teilnehmerID, int kursID)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                // Transaktion starten
                using (SqlTransaction transaktion = verbindung.BeginTransaction())
                {
                    try
                    {
                        // Vorhandene Kurszuordnung des Teilnehmers löschen
                        string loeschAbfrage = @"
                    DELETE FROM KursTeilnehmer
                    WHERE TeilnehmerID = @TeilnehmerID";

                        using (SqlCommand loeschBefehl =
                            new SqlCommand(loeschAbfrage, verbindung, transaktion))
                        {
                            // TeilnehmerID übergeben
                            loeschBefehl.Parameters.AddWithValue(
                                "@TeilnehmerID", teilnehmerID);

                            // Alte Kurszuordnung löschen
                            loeschBefehl.ExecuteNonQuery();
                        }

                        // Prüfen, ob ein neuer Kurs ausgewählt wurde
                        if (kursID > 0)
                        {
                            // Neue Kurszuordnung einfügen
                            // SQL-Befehl zum Einfügen der Kursanmeldung
                            string einfuegeAbfrage = @"
                            INSERT INTO KursTeilnehmer
                            (KursID, TeilnehmerID, Anmeldedatum)
                            VALUES
                            (@KursID, @TeilnehmerID, @Anmeldedatum)";

                            using (SqlCommand einfuegeBefehl =
                                new SqlCommand(einfuegeAbfrage, verbindung, transaktion))
                            {
                                // KursID und TeilnehmerID übergeben
                                einfuegeBefehl.Parameters.AddWithValue("@KursID", kursID);
                                einfuegeBefehl.Parameters.AddWithValue(
                                    "@TeilnehmerID", teilnehmerID);

                                // Aktuelles Datum als Anmeldedatum übergeben
                                einfuegeBefehl.Parameters.AddWithValue(
                                    "@Anmeldedatum", DateTime.Today);

                                // Neue Zuordnung speichern
                                einfuegeBefehl.ExecuteNonQuery();
                            }
                        }

                        // Änderungen bestätigen
                        transaktion.Commit();
                    }
                    catch
                    {
                        // Bei einem Fehler alle Änderungen rückgängig machen
                        transaktion.Rollback();

                        // Fehler weitergeben
                        throw;
                    }
                }
            }
        }








    }
}
