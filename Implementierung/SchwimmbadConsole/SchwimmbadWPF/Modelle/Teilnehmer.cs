
using System;

namespace SchwimmbadWPF.Modelle
{
    public class Teilnehmer
    {
        public int TeilnehmerID { get; set; }

        public string Vorname { get; set; }

        public string Nachname { get; set; }

        public DateTime Geburtsdatum { get; set; }

        public string Telefon { get; set; }

        public string Email { get; set; }


        // ID des Kurses, für den der Teilnehmer angemeldet ist
        public int KursID { get; set; }

        // Name des angemeldeten Schwimmkurses
        public string Kursname { get; set; }
    }
}
