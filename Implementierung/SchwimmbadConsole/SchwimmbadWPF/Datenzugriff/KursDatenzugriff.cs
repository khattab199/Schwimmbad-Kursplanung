using SchwimmbadWPF.Modelle;
using System.Collections.Generic;
using System.Data.SqlClient;
using SchwimmbadWPF.Daten;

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
                SELECT KursID, Kursname, Wochentag,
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



    }
}
