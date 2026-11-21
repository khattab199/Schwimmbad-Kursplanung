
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
                    SELECT TeilnehmerID, Vorname, Nachname,
                           Geburtsdatum, Telefon, Email
                    FROM Teilnehmer
                    ORDER BY TeilnehmerID";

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


    }
}
