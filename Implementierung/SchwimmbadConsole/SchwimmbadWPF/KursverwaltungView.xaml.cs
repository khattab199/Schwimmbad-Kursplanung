
using SchwimmbadWPF.Datenzugriff;
using SchwimmbadWPF.Modelle;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SchwimmbadWPF
{
    public partial class KursverwaltungView : UserControl
    {
        private readonly KursDatenzugriff kursDatenzugriff =
            new KursDatenzugriff();

        public KursverwaltungView()
        {
            InitializeComponent();

            KurseAnzeigen();
        }

        private void btnNeuerKurs_Click(object sender, RoutedEventArgs e)
        {
            NeuerKursWindow fenster = new NeuerKursWindow();

            bool? ergebnis = fenster.ShowDialog();

            if (ergebnis == true)
            {
                KurseAnzeigen();
            }
        }




        /// <summary>
        /// Öffnet das Bearbeitungsfenster für den ausgewählten Kurs.
        /// </summary>
        /// Prüft, ob ein Kurs ausgewählt wurde.
        //Übernimmt den ausgewählten Kurs.
        //Öffnet das Bearbeitungsfenster mit seinen bisherigen Daten.
        //Lädt die Kursliste nach erfolgreicher Änderung erneut.
        private void btnKursBearbeiten_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob im DataGrid ein Kurs ausgewählt wurde
            if (dgKurse.SelectedItem == null)
            {
                MessageBox.Show("Bitte wähle zuerst einen Kurs aus.");
                return;
            }

            // Ausgewählten Kurs aus dem DataGrid übernehmen
            Kurs ausgewaehlterKurs = (Kurs)dgKurse.SelectedItem;

            // Bearbeitungsfenster mit den Daten des ausgewählten Kurses erstellen
            NeuerKursWindow fenster = new NeuerKursWindow(ausgewaehlterKurs);

            // Bearbeitungsfenster öffnen
            bool? ergebnis = fenster.ShowDialog();

            // Prüfen, ob der Kurs erfolgreich geändert wurde
            if (ergebnis == true)
            {
                // Kursliste erneut aus der Datenbank laden
                KurseAnzeigen();
            }
        }



        /// <summary>
        /// Löscht den ausgewählten Kurs nach einer Sicherheitsabfrage.
        /// </summary>
        private void btnKursLoeschen_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob ein Kurs in der Tabelle ausgewählt wurde
            if (dgKurse.SelectedItem == null)
            {
                MessageBox.Show("Bitte wähle zuerst einen Kurs aus.");
                return;
            }

            // Den ausgewählten Kurs aus der Tabelle übernehmen
            Kurs ausgewaehlterKurs = (Kurs)dgKurse.SelectedItem;

            // Sicherheitsabfrage anzeigen
            MessageBoxResult ergebnis = MessageBox.Show(
                "Möchtest du den Kurs '" + ausgewaehlterKurs.Kursname + "' wirklich löschen?",
                "Kurs löschen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            // Nur löschen, wenn der Benutzer auf Ja klickt
            if (ergebnis == MessageBoxResult.Yes)
            {
                try
                {
                    // Kurs und zugehörige Zuordnungen aus der Datenbank löschen
                    kursDatenzugriff.KursLoeschen(ausgewaehlterKurs.KursID);

                    // Tabelle erneut laden
                    KurseAnzeigen();

                    // Erfolgsmeldung anzeigen
                    MessageBox.Show("Der Kurs wurde erfolgreich gelöscht.");
                }
                catch (Exception ex)
                {
                    // Fehlermeldung anzeigen, falls das Löschen nicht funktioniert
                    MessageBox.Show(
                        "Der Kurs konnte nicht gelöscht werden:\n" + ex.Message,
                        "Fehler",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }




        private void KurseAnzeigen()
        {
            try
            {
                dgKurse.ItemsSource =
                    kursDatenzugriff.AlleKurseLaden();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Die Kurse konnten nicht geladen werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }   
}
