
using SchwimmbadWPF.Datenzugriff;
using SchwimmbadWPF.Modelle;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SchwimmbadWPF
{
    public partial class TeilnehmerverwaltungView : UserControl
    {
        private readonly TeilnehmerDatenzugriff teilnehmerDatenzugriff =
            new TeilnehmerDatenzugriff();

        public TeilnehmerverwaltungView()
        {
            InitializeComponent();

            TeilnehmerAnzeigen();
        }

        private void TeilnehmerAnzeigen()
        {
            try
            {
                dgTeilnehmer.ItemsSource =
                    teilnehmerDatenzugriff.AlleTeilnehmerLaden();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Die Teilnehmer konnten nicht geladen werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }




        /// <summary>
        /// Öffnet das Fenster zum Bearbeiten des ausgewählten Teilnehmers.
        /// </summary>
        private void btnTeilnehmerBearbeiten_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob ein Teilnehmer ausgewählt wurde
            if (dgTeilnehmer.SelectedItem == null)
            {
                MessageBox.Show("Bitte wähle zuerst einen Teilnehmer aus.");
                return;
            }

            // Ausgewählten Teilnehmer aus der Tabelle übernehmen
            Teilnehmer ausgewaehlterTeilnehmer =
                (Teilnehmer)dgTeilnehmer.SelectedItem;

            // Bearbeitungsfenster mit den vorhandenen Daten öffnen
            NeuerTeilnehmerWindow fenster =
                new NeuerTeilnehmerWindow(ausgewaehlterTeilnehmer);

            // Auf das Schließen des Fensters warten
            bool? ergebnis = fenster.ShowDialog();

            // Prüfen, ob die Änderungen gespeichert wurden
            if (ergebnis == true)
            {
                // Teilnehmerliste erneut laden
                TeilnehmerAnzeigen();
            }
        }




        /// <summary>
        /// Löscht den ausgewählten Teilnehmer nach einer Sicherheitsabfrage.
        /// </summary>
        private void btnTeilnehmerLoeschen_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob ein Teilnehmer ausgewählt wurde
            if (dgTeilnehmer.SelectedItem == null)
            {
                MessageBox.Show("Bitte wähle zuerst einen Teilnehmer aus.");
                return;
            }

            // Ausgewählten Teilnehmer übernehmen
            Teilnehmer ausgewaehlterTeilnehmer =
                (Teilnehmer)dgTeilnehmer.SelectedItem;

            // Sicherheitsabfrage anzeigen
            MessageBoxResult ergebnis = MessageBox.Show(
                "Möchtest du den Teilnehmer '" +
                ausgewaehlterTeilnehmer.Vorname + " " +
                ausgewaehlterTeilnehmer.Nachname +
                "' wirklich löschen?",
                "Teilnehmer löschen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            // Nur löschen, wenn der Benutzer Ja auswählt
            if (ergebnis == MessageBoxResult.Yes)
            {
                try
                {
                    // Teilnehmer und seine Kursanmeldungen löschen
                    teilnehmerDatenzugriff.TeilnehmerLoeschen(
                        ausgewaehlterTeilnehmer.TeilnehmerID);

                    // Teilnehmerliste erneut laden
                    TeilnehmerAnzeigen();

                    // Erfolgsmeldung anzeigen
                    MessageBox.Show("Der Teilnehmer wurde erfolgreich gelöscht.");
                }
                catch (Exception ex)
                {
                    // Fehlermeldung anzeigen, falls das Löschen fehlschlägt
                    MessageBox.Show(
                        "Der Teilnehmer konnte nicht gelöscht werden:\n" + ex.Message,
                        "Fehler",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }





        /// <summary>
        /// Öffnet das Fenster zum Anlegen eines neuen Teilnehmers.
        /// </summary>
        private void btnNeuerTeilnehmer_Click(object sender, RoutedEventArgs e)
        {
            // Neues Fenster für einen Teilnehmer erstellen
            NeuerTeilnehmerWindow fenster = new NeuerTeilnehmerWindow();

            // Fenster anzeigen und auf das Ergebnis warten
            bool? ergebnis = fenster.ShowDialog();

            // Prüfen, ob der Teilnehmer erfolgreich gespeichert wurde
            if (ergebnis == true)
            {
                // Teilnehmerliste erneut aus der Datenbank laden
                TeilnehmerAnzeigen();
            }
        }



    }
}
