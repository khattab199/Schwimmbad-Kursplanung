
using System;

namespace SchwimmbadWPF.Modelle
{
    public class Kurs
    {
        public int KursID { get; set; }

        public string Kursname { get; set; }

        public string Wochentag { get; set; }

        public string Beginn { get; set; }

        public string Ende { get; set; }

        public int MaxTeilnehmer { get; set; }

        public string Beschreibung { get; set; }

        public DateTime Startdatum { get; set; }

        public DateTime Enddatum { get; set; }
    }
}
