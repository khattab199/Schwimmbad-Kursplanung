
using SchwimmbadWPF.Datenzugriff;
using SchwimmbadWPF.Modelle;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SchwimmbadWPF
{
    public partial class KursleiterverwaltungView : UserControl
    {
        private readonly KursleiterDatenzugriff kursleiterDatenzugriff =
            new KursleiterDatenzugriff();

        public KursleiterverwaltungView()
        {
            InitializeComponent();

            KursleiterAnzeigen();

            ZuordnungenAnzeigen();
        }

        private void KursleiterAnzeigen()
        {
            try
            {
                dgKursleiter.ItemsSource =
                    kursleiterDatenzugriff.AlleKursleiterLaden();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Die Kursleiter konnten nicht geladen werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }




        /// <summary>
        /// Öffnet das Fenster zum Anlegen eines neuen Kursleiters.
        /// </summary>
        private void btnNeuerKursleiter_Click(
            object sender, RoutedEventArgs e)
        {
            // Fenster zum Anlegen eines Kursleiters öffnen
            NeuerKursleiterWindow fenster =
                new NeuerKursleiterWindow();

            // Prüfen, ob der Kursleiter erfolgreich gespeichert wurde
            if (fenster.ShowDialog() == true)
            {
                // Kursleitertabelle aktualisieren
                KursleiterAnzeigen();

                // Zuordnungstabelle ebenfalls aktualisieren
                ZuordnungenAnzeigen();
            }
        }




        /// <summary>
        /// Öffnet das Fenster zum Bearbeiten des ausgewählten Kursleiters.
        /// </summary>
        private void btnKursleiterBearbeiten_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob ein Kursleiter in der Tabelle ausgewählt wurde
            if (dgKursleiter.SelectedItem == null)
            {
                MessageBox.Show(
                    "Bitte wähle zuerst einen Kursleiter aus.",
                    "Keine Auswahl",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Ausgewählten Kursleiter aus der Tabelle übernehmen
            Kursleiter ausgewaehlterKursleiter =
                dgKursleiter.SelectedItem as Kursleiter;

            // Bearbeitungsfenster mit den vorhandenen Daten öffnen
            NeuerKursleiterWindow fenster =
                new NeuerKursleiterWindow(ausgewaehlterKursleiter);

            // Prüfen, ob die Änderungen gespeichert wurden
            if (fenster.ShowDialog() == true)
            {
                // Beide Tabellen aktualisieren
                KursleiterAnzeigen();
                ZuordnungenAnzeigen();
            }
        }






        /// <summary>
        /// Öffnet das Fenster zur Zuordnung eines Kursleiters zu einem Kurs.
        /// </summary>
        private void btnKursZuordnen_Click(object sender, RoutedEventArgs e)
        {
            // Fenster für die Kurszuordnung öffnen
            KursZuordnenWindow fenster = new KursZuordnenWindow();

            // Prüfen, ob die Zuordnung erfolgreich gespeichert wurde
            if (fenster.ShowDialog() == true)
            {
                // Die Tabellen mit den aktuellen Daten aktualisieren
                KursleiterAnzeigen();
                ZuordnungenAnzeigen();
            }
        }






        /// <summary>
        /// Löscht den ausgewählten Kursleiter und seine Kurszuordnungen.
        /// </summary>
        private void btnKursleiterLoeschen_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob ein Kursleiter in der Tabelle ausgewählt wurde
            if (dgKursleiter.SelectedItem == null)
            {
                MessageBox.Show(
                    "Bitte wähle zuerst einen Kursleiter aus.",
                    "Keine Auswahl",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Den ausgewählten Eintrag in ein Kursleiter-Objekt umwandeln
            Kursleiter ausgewaehlterKursleiter =
                dgKursleiter.SelectedItem as Kursleiter;

            // Vor dem Löschen eine Bestätigung verlangen
            MessageBoxResult antwort = MessageBox.Show(
                "Möchtest du diesen Kursleiter wirklich löschen?",
                "Kursleiter löschen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            // Nur löschen, wenn der Benutzer Ja auswählt
            if (antwort == MessageBoxResult.Yes)
            {
                try
                {
                    // Kursleiter und seine Zuordnungen aus der Datenbank löschen
                    kursleiterDatenzugriff.KursleiterLoeschen(
                        ausgewaehlterKursleiter.KursleiterID);

                    // Beide Tabellen aktualisieren
                    KursleiterAnzeigen();
                    ZuordnungenAnzeigen();

                    MessageBox.Show(
                        "Der Kursleiter wurde erfolgreich gelöscht.",
                        "Erfolgreich",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    // Fehlermeldung anzeigen, falls das Löschen fehlschlägt
                    MessageBox.Show(
                        "Der Kursleiter konnte nicht gelöscht werden:\n" + ex.Message,
                        "Datenbankfehler",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }



        /// <summary>
        /// Lädt alle Kursleiter-Kurs-Zuordnungen und zeigt sie in der Tabelle an.
        /// </summary>
        private void ZuordnungenAnzeigen()
        {
            try
            {
                // Alle Zuordnungen aus der Datenbank laden
                dgZuordnungen.ItemsSource =
                    kursleiterDatenzugriff.AlleZuordnungenLaden();
            }
            catch (Exception ex)
            {
                // Fehlermeldung anzeigen, falls das Laden nicht funktioniert
                MessageBox.Show(
                    "Die Kursleiter-Zuordnungen konnten nicht geladen werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }






    }
}
