
using System;
using System.Windows;
using System.Windows.Controls;
using SchwimmbadWPF.Datenzugriff;

namespace SchwimmbadWPF
{
    public partial class DashboardView : UserControl
    {
        private readonly KursDatenzugriff kursDatenzugriff =
            new KursDatenzugriff();

        private readonly TeilnehmerDatenzugriff teilnehmerDatenzugriff =
    new TeilnehmerDatenzugriff();

        private readonly KursleiterDatenzugriff kursleiterDatenzugriff =
    new KursleiterDatenzugriff();

        public DashboardView()
        {
            InitializeComponent();

            KursAnzahlAnzeigen();
        }

        private void KursAnzahlAnzeigen()
        {
            try
            {
                int anzahl = kursDatenzugriff.AnzahlKurseLaden();

                txtAnzahlKurse.Text = anzahl.ToString();

                int anzahlTeilnehmer = teilnehmerDatenzugriff.AnzahlTeilnehmerLaden();
                txtAnzahlTeilnehmer.Text = anzahlTeilnehmer.ToString();

                int anzahlKursleiter =kursleiterDatenzugriff.AnzahlKursleiterLaden();

                txtAnzahlKursleiter.Text = anzahlKursleiter.ToString();


                int anzahlAnmeldungen = teilnehmerDatenzugriff.AnzahlAnmeldungenLaden();

                txtAnzahlAnmeldungen.Text = anzahlAnmeldungen.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Die Kursanzahl konnte nicht geladen werden:\n" + ex.Message,
                    "Datenbankfehler");
            }



        }
    }
}
