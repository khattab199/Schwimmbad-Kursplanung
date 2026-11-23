
using System;
using System.Windows;
using SchwimmbadWPF.Datenzugriff;
using SchwimmbadWPF.Modelle;

namespace SchwimmbadWPF
{
    public partial class NeuerTeilnehmerWindow : Window
    {
        // Datenzugriff für die Teilnehmerverwaltung erstellen
        private readonly TeilnehmerDatenzugriff teilnehmerDatenzugriff =
            new TeilnehmerDatenzugriff();


        // Datenzugriff für die Kursliste erstellen
        private readonly KursDatenzugriff kursDatenzugriff =
            new KursDatenzugriff();

        /// <summary>
        /// Initialisiert das Fenster zum Anlegen eines Teilnehmers.
        /// </summary>
        // Teilnehmer, der gerade bearbeitet wird
        private Teilnehmer teilnehmerZumBearbeiten;

        /// <summary>
        /// Initialisiert das Fenster zum Anlegen eines neuen Teilnehmers.
        /// </summary>
        public NeuerTeilnehmerWindow()
        {
            InitializeComponent();

            KurseLaden();
        }

        /// <summary>
        /// Lädt alle vorhandenen Kurse und zeigt sie in der ComboBox an.
        /// </summary>
        private void KurseLaden()
        {
            try
            {
                // Alle Kurse aus der Datenbank laden
                cmbKurs.ItemsSource = kursDatenzugriff.AlleKurseLaden();
            }
            catch (Exception ex)
            {
                // Fehlermeldung anzeigen, falls die Kurse nicht geladen werden können
                MessageBox.Show(
                    "Die Kurse konnten nicht geladen werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }





        /// <summary>
        /// Öffnet das Fenster mit den vorhandenen Daten eines Teilnehmers.
        /// </summary>
        public NeuerTeilnehmerWindow(Teilnehmer teilnehmer) : this()
        {
            // Den ausgewählten Teilnehmer speichern
            teilnehmerZumBearbeiten = teilnehmer;

            // Fenstertitel ändern
            Title = "Teilnehmer bearbeiten";

            // Vorhandene Teilnehmerdaten in die Eingabefelder einsetzen
            txtVorname.Text = teilnehmer.Vorname;
            txtNachname.Text = teilnehmer.Nachname;
            dpGeburtsdatum.SelectedDate = teilnehmer.Geburtsdatum;
            txtTelefon.Text = teilnehmer.Telefon;
            txtEmail.Text = teilnehmer.Email;
            // Bisherigen Schwimmkurs automatisch auswählen
            cmbKurs.SelectedValue = teilnehmer.KursID;
        }
        /// <summary>
        /// Prüft die Eingaben und speichert den neuen Teilnehmer.
        /// </summary>
        private void btnTeilnehmerSpeichern_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob alle Pflichtfelder ausgefüllt wurden
            if (string.IsNullOrWhiteSpace(txtVorname.Text) ||
                string.IsNullOrWhiteSpace(txtNachname.Text) ||
                dpGeburtsdatum.SelectedDate == null ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Bitte fülle alle Felder aus.",
                    "Fehlende Angaben",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Geburtsdatum übernehmen
            DateTime geburtsdatum = dpGeburtsdatum.SelectedDate.Value;

            // Prüfen, ob das Geburtsdatum nicht in der Zukunft liegt
            if (geburtsdatum.Date > DateTime.Today)
            {
                MessageBox.Show("Das Geburtsdatum darf nicht in der Zukunft liegen.");
                return;
            }

            // Neuen Teilnehmer mit den eingegebenen Daten erstellen
            Teilnehmer neuerTeilnehmer = new Teilnehmer();

            neuerTeilnehmer.Vorname = txtVorname.Text.Trim();
            neuerTeilnehmer.Nachname = txtNachname.Text.Trim();
            neuerTeilnehmer.Geburtsdatum = geburtsdatum;
            neuerTeilnehmer.Telefon = txtTelefon.Text.Trim();
            neuerTeilnehmer.Email = txtEmail.Text.Trim();



            try
            {
                // Prüfen, ob ein Schwimmkurs ausgewählt wurde
                if (cmbKurs.SelectedValue == null)
                {
                    MessageBox.Show("Bitte wähle einen Schwimmkurs aus.");
                    return;
                }

                // ID des ausgewählten Kurses übernehmen
                int ausgewaehlteKursID =
                    Convert.ToInt32(cmbKurs.SelectedValue);

                // Prüfen, ob ein neuer Teilnehmer angelegt wird
                if (teilnehmerZumBearbeiten == null)
                {
                    // Neuen Teilnehmer speichern und seine ID zurückbekommen
                    int neueTeilnehmerID =
                        teilnehmerDatenzugriff.TeilnehmerSpeichern(neuerTeilnehmer);

                    // Teilnehmer dem ausgewählten Kurs zuordnen
                    teilnehmerDatenzugriff.TeilnehmerKursAktualisieren(
                        neueTeilnehmerID, ausgewaehlteKursID);

                    MessageBox.Show("Der Teilnehmer wurde erfolgreich angelegt und einem Kurs zugeordnet.");
                }
                else
                {
                    // ID des vorhandenen Teilnehmers übernehmen
                    neuerTeilnehmer.TeilnehmerID =
                        teilnehmerZumBearbeiten.TeilnehmerID;

                    // Teilnehmerdaten aktualisieren
                    teilnehmerDatenzugriff.TeilnehmerAktualisieren(neuerTeilnehmer);

                    // Kurszuordnung aktualisieren
                    teilnehmerDatenzugriff.TeilnehmerKursAktualisieren(
                        neuerTeilnehmer.TeilnehmerID, ausgewaehlteKursID);

                    MessageBox.Show("Der Teilnehmer wurde erfolgreich aktualisiert.");
                }

                // Fenster schließen und Erfolg zurückgeben
                DialogResult = true;
            }
            catch (Exception ex)
            {
                // Fehlermeldung anzeigen, falls ein Fehler auftritt
                MessageBox.Show(
                    "Der Teilnehmer konnte nicht gespeichert werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

        }
    }
}
