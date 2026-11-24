
namespace SchwimmbadWPF.Modelle
{
    // Speichert die Zuordnung zwischen einem Kurs und einem Kursleiter
    public class KursKursleiter
    {
        // ID des zugeordneten Schwimmkurses
        public int KursID { get; set; }

        // ID des zugeordneten Kursleiters
        public int KursleiterID { get; set; }

        // Name des Schwimmkurses
        public string Kursname { get; set; }

        // Vorname des Kursleiters
        public string Vorname { get; set; }

        // Nachname des Kursleiters
        public string Nachname { get; set; }
    }
}
