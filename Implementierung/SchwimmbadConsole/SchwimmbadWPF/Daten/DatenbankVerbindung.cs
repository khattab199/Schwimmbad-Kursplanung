
using System.Data.SqlClient;

namespace SchwimmbadWPF.Daten
{
    public class DatenbankVerbindung
    {
        private readonly string verbindungsString =
            @"Data Source=khaled\KURSSQLSERVER;Initial Catalog=SchwimmbadDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection VerbindungOeffnen()
        {
            SqlConnection verbindung = new SqlConnection(verbindungsString);

            verbindung.Open();

            return verbindung;
        }
    }
}
