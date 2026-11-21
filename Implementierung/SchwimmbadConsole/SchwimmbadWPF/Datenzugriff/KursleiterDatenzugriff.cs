
using System.Collections.Generic;
using System.Data.SqlClient;
using SchwimmbadWPF.Daten;
using SchwimmbadWPF.Modelle;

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


    }
}
