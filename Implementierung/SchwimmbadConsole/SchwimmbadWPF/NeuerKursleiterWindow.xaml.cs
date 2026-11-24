
using System;
using System.Windows;
using SchwimmbadWPF.Datenzugriff;
using SchwimmbadWPF.Modelle;

namespace SchwimmbadWPF
{
    public partial class NeuerKursleiterWindow : Window
    {
        // Zugriff auf die Kursleiter-Datenbank
        private readonly KursleiterDatenzugriff kursleiterDatenzugriff =
            new KursleiterDatenzugriff();

        // Speichert den Kursleiter, der bearbeitet werden soll
        private Kursleiter kursleiterZumBearbeiten;

        /// <summary>
        /// Konstruktor zum Anlegen eines neuen Kursleiters.
        /// </summary>
        public NeuerKursleiterWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Konstruktor zum Bearbeiten eines vorhandenen Kursleiters.
        /// </summary>
        public NeuerKursleiterWindow(Kursleiter kursleiter) : this()
        {
            kursleiterZumBearbeiten = kursleiter;

            // Fenstertitel ändern
            Title = "Kursleiter bearbeiten";

            // Vorhandene Daten in die Eingabefelder laden
            txtVorname.Text = kursleiter.Vorname;
            txtNachname.Text = kursleiter.Nachname;
            txtTelefon.Text = kursleiter.Telefon;
            txtEmail.Text = kursleiter.Email;
        }

        /// <summary>
        /// Speichert einen neuen oder aktualisiert einen vorhandenen Kursleiter.
        /// </summary>
        private void btnKursleiterSpeichern_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob alle Felder ausgefüllt wurden
            if (string.IsNullOrWhiteSpace(txtVorname.Text) ||
                string.IsNullOrWhiteSpace(txtNachname.Text) ||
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

            // Kursleiter-Objekt mit den eingegebenen Daten erstellen
            Kursleiter neuerKursleiter = new Kursleiter
            {
                Vorname = txtVorname.Text.Trim(),
                Nachname = txtNachname.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            try
            {
                if (kursleiterZumBearbeiten == null)
                {
                    // Neuen Kursleiter in der Datenbank speichern
                    kursleiterDatenzugriff.KursleiterSpeichern(neuerKursleiter);

                    MessageBox.Show(
                        "Der Kursleiter wurde erfolgreich angelegt.",
                        "Erfolgreich",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    // ID des vorhandenen Kursleiters übernehmen
                    neuerKursleiter.KursleiterID =
                        kursleiterZumBearbeiten.KursleiterID;

                    // Vorhandenen Kursleiter aktualisieren
                    kursleiterDatenzugriff.KursleiterAktualisieren(neuerKursleiter);

                    MessageBox.Show(
                        "Der Kursleiter wurde erfolgreich bearbeitet.",
                        "Erfolgreich",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                // Fenster schließen und Erfolg zurückgeben
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Der Kursleiter konnte nicht gespeichert werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
