using SchwimmbadWPF.Daten;
using SchwimmbadWPF.Modelle;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SchwimmbadWPF.Datenzugriff
{
    public class KursDatenzugriff
    {
        private readonly DatenbankVerbindung datenbank =
            new DatenbankVerbindung();

        public List<Kurs> AlleKurseLaden()
        {   
            List<Kurs> kurse = new List<Kurs>();

            using (SqlConnection verbindung =
                   datenbank.VerbindungOeffnen())
            {
                string abfrage = @"
                SELECT KursID, Kursname, Beschreibung,
                   Startdatum, Enddatum, Wochentag,
                    Anfangszeit, Endzeit, MaximaleTeilnehmerzahl
                                FROM Kurs
                            ORDER BY KursID";
                       using (SqlCommand befehl =
                       new SqlCommand(abfrage, verbindung))
                {
                    using (SqlDataReader reader = befehl.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Kurs kurs = new Kurs();

                            kurs.KursID = (int)reader["KursID"];
                            kurs.Kursname = reader["Kursname"].ToString();
                            kurs.Beschreibung = reader["Beschreibung"].ToString();
                            // Startdatum und Enddatum aus der Datenbank übernehmen
                            kurs.Startdatum = Convert.ToDateTime(reader["Startdatum"]);
                            kurs.Enddatum = Convert.ToDateTime(reader["Enddatum"]);
                            kurs.Wochentag = reader["Wochentag"].ToString();
                            kurs.Beginn = reader["Anfangszeit"].ToString();
                            kurs.Ende = reader["Endzeit"].ToString();
                            kurs.MaxTeilnehmer = (int)reader["MaximaleTeilnehmerzahl"];
                            kurse.Add(kurs);
                        }
                    }
                }
            }

            return kurse;
        }





        public void KursSpeichern(Kurs kurs)
        {
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                string abfrage = @"
            INSERT INTO Kurs
            (Kursname, Beschreibung, Startdatum, Enddatum,
             Wochentag, Anfangszeit, Endzeit, MaximaleTeilnehmerzahl)
            VALUES
            (@Kursname, @Beschreibung, @Startdatum, @Enddatum,
             @Wochentag, @Anfangszeit, @Endzeit, @MaxTeilnehmer)";

                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    befehl.Parameters.AddWithValue("@Kursname", kurs.Kursname);
                    befehl.Parameters.AddWithValue("@Beschreibung", kurs.Beschreibung);
                    befehl.Parameters.AddWithValue("@Startdatum", kurs.Startdatum);
                    befehl.Parameters.AddWithValue("@Enddatum", kurs.Enddatum);
                    befehl.Parameters.AddWithValue("@Wochentag", kurs.Wochentag);
                    befehl.Parameters.AddWithValue("@Anfangszeit", TimeSpan.Parse(kurs.Beginn));
                    befehl.Parameters.AddWithValue("@Endzeit", TimeSpan.Parse(kurs.Ende));
                    befehl.Parameters.AddWithValue("@MaxTeilnehmer", kurs.MaxTeilnehmer);

                    befehl.ExecuteNonQuery();
                }
            }
        }




        /// <summary>
        /// Aktualisiert die Daten eines vorhandenen Kurses in der Datenbank.
        /// </summary>
        /// <param name="kurs">Der Kurs mit den neuen Daten.</param>
        public void KursAktualisieren(Kurs kurs)
        {
            // Verbindung zur SQL-Datenbank öffnen
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                // SQL-Befehl zum Aktualisieren eines bestimmten Kurses vorbereiten
                string abfrage = @"
            UPDATE Kurs
            SET Kursname = @Kursname,
                Beschreibung = @Beschreibung,
                Startdatum = @Startdatum,
                Enddatum = @Enddatum,
                Wochentag = @Wochentag,
                Anfangszeit = @Anfangszeit,
                Endzeit = @Endzeit,
                MaximaleTeilnehmerzahl = @MaxTeilnehmer
            WHERE KursID = @KursID";

                // SQL-Befehl mit der Datenbankverbindung erstellen
                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    // KursID festlegen, damit nur der richtige Kurs geändert wird
                    befehl.Parameters.AddWithValue("@KursID", kurs.KursID);

                    // Neue Kursdaten an den SQL-Befehl übergeben
                    befehl.Parameters.AddWithValue("@Kursname", kurs.Kursname);
                    befehl.Parameters.AddWithValue("@Beschreibung", kurs.Beschreibung);
                    befehl.Parameters.AddWithValue("@Startdatum", kurs.Startdatum);
                    befehl.Parameters.AddWithValue("@Enddatum", kurs.Enddatum);
                    befehl.Parameters.AddWithValue("@Wochentag", kurs.Wochentag);

                    // Uhrzeiten in das SQL-Zeitformat umwandeln
                    befehl.Parameters.AddWithValue("@Anfangszeit", TimeSpan.Parse(kurs.Beginn));
                    befehl.Parameters.AddWithValue("@Endzeit", TimeSpan.Parse(kurs.Ende));

                    befehl.Parameters.AddWithValue("@MaxTeilnehmer", kurs.MaxTeilnehmer);

                    // SQL-Befehl ausführen und Kursdaten aktualisieren
                    befehl.ExecuteNonQuery();
                }
            }
        }








        public int AnzahlKurseLaden()
        {
            int anzahl = 0;

            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                string abfrage = "SELECT COUNT(*) FROM Kurs";

                using (SqlCommand befehl = new SqlCommand(abfrage, verbindung))
                {
                    anzahl = (int)befehl.ExecuteScalar();
                }
            }

            return anzahl;
        }

        /// <summary>
        /// Löscht einen Kurs und seine zugehörigen Anmeldungen und Kursleiter-Zuordnungen.
        /// </summary>
        // <param name="kursID">Die ID des zu löschenden Kurses.</param>
        public void KursLoeschen(int kursID)
        {
            // Verbindung zur Datenbank öffnen
            using (SqlConnection verbindung = datenbank.VerbindungOeffnen())
            {
                // Eine Transaktion starten, damit alle Löschvorgänge zusammengehören
                using (SqlTransaction transaktion = verbindung.BeginTransaction())
                {
                    try
                    {
                        // Zuerst die Kursleiter-Zuordnungen löschen
                        string abfrage = @"
                    DELETE FROM KursKursleiter WHERE KursID = @KursID;

                    -- Danach die Teilnehmer-Anmeldungen löschen
                    DELETE FROM KursTeilnehmer WHERE KursID = @KursID;

                    -- Zum Schluss den eigentlichen Kurs löschen
                    DELETE FROM Kurs WHERE KursID = @KursID;";

                        // SQL-Befehl mit Verbindung und Transaktion erstellen
                        using (SqlCommand befehl = new SqlCommand(
                            abfrage, verbindung, transaktion))
                        {
                            // KursID an den SQL-Befehl übergeben
                            befehl.Parameters.AddWithValue("@KursID", kursID);

                            // Alle drei Löschbefehle ausführen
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


    }
}
