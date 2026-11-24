
using System;
using System.Windows;
using SchwimmbadWPF.Datenzugriff;

namespace SchwimmbadWPF
{
    public partial class KursZuordnenWindow : Window
    {
        // Zugriff auf die Kursleiter-Tabelle
        private readonly KursleiterDatenzugriff kursleiterDatenzugriff =
            new KursleiterDatenzugriff();

        // Zugriff auf die Kurs-Tabelle
        private readonly KursDatenzugriff kursDatenzugriff =
            new KursDatenzugriff();

        /// <summary>
        /// Erstellt das Fenster und lädt die vorhandenen Kursleiter und Kurse.
        /// </summary>
        public KursZuordnenWindow()
        {
            InitializeComponent();

            // Kursleiter und Kurse in die Auswahlfelder laden
            KursleiterLaden();
            KurseLaden();
        }

        /// <summary>
        /// Lädt alle Kursleiter aus der Datenbank in das Auswahlfeld.
        /// </summary>
        private void KursleiterLaden()
        {
            try
            {
                cmbKursleiter.ItemsSource =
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
        /// Lädt alle Schwimmkurse aus der Datenbank in das Auswahlfeld.
        /// </summary>
        private void KurseLaden()
        {
            try
            {
                cmbKurs.ItemsSource =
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






        /// <summary>
        /// Speichert die Zuordnung zwischen einem Kursleiter und einem Schwimmkurs.
        /// </summary>
        private void btnZuordnungSpeichern_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob ein Kursleiter ausgewählt wurde
            if (cmbKursleiter.SelectedItem == null)
            {
                MessageBox.Show(
                    "Bitte wähle einen Kursleiter aus.",
                    "Fehlende Auswahl",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Prüfen, ob ein Schwimmkurs ausgewählt wurde
            if (cmbKurs.SelectedItem == null)
            {
                MessageBox.Show(
                    "Bitte wähle einen Schwimmkurs aus.",
                    "Fehlende Auswahl",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // IDs aus den ausgewählten Objekten auslesen
            int kursleiterID =
                ((SchwimmbadWPF.Modelle.Kursleiter)cmbKursleiter.SelectedItem).KursleiterID;

            int kursID =
                ((SchwimmbadWPF.Modelle.Kurs)cmbKurs.SelectedItem).KursID;

            try
            {
                // Zuordnung in der Datenbank speichern
                kursleiterDatenzugriff.KursZuordnen(kursleiterID, kursID);

                MessageBox.Show(
                    "Der Kursleiter wurde erfolgreich dem Kurs zugeordnet.",
                    "Erfolgreich",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Fenster schließen und Erfolg zurückgeben
                DialogResult = true;
            }
            catch (Exception ex)
            {
                // Fehlermeldung anzeigen, falls das Speichern fehlschlägt
                MessageBox.Show(
                    "Die Zuordnung konnte nicht gespeichert werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }





    }
}
