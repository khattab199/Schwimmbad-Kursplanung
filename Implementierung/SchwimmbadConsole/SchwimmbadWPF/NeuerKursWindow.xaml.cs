using SchwimmbadWPF.Datenzugriff;
using SchwimmbadWPF.Modelle;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace SchwimmbadWPF
{
    /// <summary>
    /// Interaktionslogik für NeuerKursWindow.xaml
    /// </summary>
    public partial class NeuerKursWindow : Window
    {

        private Kurs kursZumBearbeiten;
        public NeuerKursWindow()
        {
            InitializeComponent();
        }



//        Der Konstruktor bekommt einen vorhandenen Kurs als Parameter.
//- kurs enthält die gespeicherten Kursdaten.
//- kursZumBearbeiten = kurs merkt sich den Kurs für die spätere Aktualisierung.
//- Die Textfelder und Datumsfelder werden mit den bisherigen Daten gefüllt.
//- Die foreach-Schleife sucht den passenden Wochentag in der ComboBox.
//Was bedeutet : this ()?

//Damit wird zuerst der normale Konstruktor aufgerufen. Dieser führt InitializeComponent() aus und erstellt die Oberfläche, bevor wir die Felder befüllen.
        /// <summary>
        /// Öffnet das Fenster zum Bearbeiten eines vorhandenen Kurses.
        /// Die bisherigen Kursdaten werden automatisch in die Eingabefelder eingetragen.
        /// </summary>
        public NeuerKursWindow(Kurs kurs) : this()
        {
            // Den ausgewählten Kurs für die spätere Aktualisierung speichern
            kursZumBearbeiten = kurs;

            // Fenstertitel ändern
            Title = "Kurs bearbeiten";

            // Kursname und Beschreibung in die Textfelder eintragen
            txtKursname.Text = kurs.Kursname;
            txtBeschreibung.Text = kurs.Beschreibung;

            // Startdatum und Enddatum in die Datumsfelder eintragen
            dpStartdatum.SelectedDate = kurs.Startdatum;
            dpEnddatum.SelectedDate = kurs.Enddatum;

            // Anfangszeit und Endzeit eintragen
            txtAnfangszeit.Text = kurs.Beginn;
            txtEndzeit.Text = kurs.Ende;

            // Maximale Teilnehmerzahl eintragen
            txtMaxTeilnehmer.Text = kurs.MaxTeilnehmer.ToString();

            // Den gespeicherten Wochentag in der ComboBox auswählen
            foreach (ComboBoxItem item in cmbWochentag.Items)
            {
                // Prüfen, ob der Eintrag dem Wochentag des Kurses entspricht
                if (item.Content.ToString() == kurs.Wochentag)
                {
                    // Passenden Wochentag auswählen
                    cmbWochentag.SelectedItem = item;
                    break;
                }
            }
        }
        //        Was macht die Methode btnKursSpeichern_Click()?
        //Diese Methode wird aufgerufen, wenn der Benutzer auf „Kurs speichern“ klickt.

        //Sie übernimmt vier Aufgaben:
        //1. Sie erstellt den Zugriff auf die Datenbank.
        //2. Sie prüft, ob ein neuer Kurs oder ein bestehender Kurs gespeichert werden soll.
        //3. Sie speichert oder aktualisiert die Kursdaten.
        //4. Sie zeigt eine Erfolgsmeldung und schließt das Fenster.
        //Wichtig: Wir haben nur Kommentare ergänzt.Die eigentliche Funktion bleibt unverändert.
        private void btnKursSpeichern_Click(object sender, RoutedEventArgs e)
        {
            // Prüfen, ob alle Pflichtfelder ausgefüllt sind
            if (string.IsNullOrWhiteSpace(txtKursname.Text) ||
                string.IsNullOrWhiteSpace(txtMaxTeilnehmer.Text) ||
                dpStartdatum.SelectedDate == null ||
                dpEnddatum.SelectedDate == null ||
                cmbWochentag.SelectedItem == null)
            {
                MessageBox.Show("Bitte fülle alle Pflichtfelder aus.");
                return;
            }

            // Teilnehmerzahl prüfen
            if (!int.TryParse(txtMaxTeilnehmer.Text, out int maxTeilnehmer) ||
                maxTeilnehmer <= 0)
            {
                MessageBox.Show("Bitte gib eine gültige Teilnehmerzahl ein.");
                return;
            }

            // Uhrzeiten prüfen
            if (!TimeSpan.TryParse(txtAnfangszeit.Text, out TimeSpan anfang) ||
                !TimeSpan.TryParse(txtEndzeit.Text, out TimeSpan ende) ||
                ende <= anfang)
            {
                MessageBox.Show("Bitte gib gültige Uhrzeiten ein. Die Endzeit muss nach der Anfangszeit liegen.");
                return;
            }

            // Datumsangaben prüfen
            DateTime startdatum = dpStartdatum.SelectedDate.Value;
            DateTime enddatum = dpEnddatum.SelectedDate.Value;

            if (enddatum < startdatum)
            {
                MessageBox.Show("Das Enddatum darf nicht vor dem Startdatum liegen.");
                return;
            }

            // Ausgewählten Wochentag auslesen
            ComboBoxItem ausgewaehlt =
                (ComboBoxItem)cmbWochentag.SelectedItem;

            // Neues Kursobjekt erstellen
            Kurs neuerKurs = new Kurs();

            neuerKurs.Kursname = txtKursname.Text;
            neuerKurs.Beschreibung = txtBeschreibung.Text;
            neuerKurs.Startdatum = startdatum;
            neuerKurs.Enddatum = enddatum;
            neuerKurs.Wochentag = ausgewaehlt.Content.ToString();
            neuerKurs.Beginn = anfang.ToString();
            neuerKurs.Ende = ende.ToString();
            neuerKurs.MaxTeilnehmer = maxTeilnehmer;


            try
            {
                // Objekt für den Zugriff auf die Kursdatenbank erstellen
                KursDatenzugriff daten = new KursDatenzugriff();

                // Prüfen, ob ein neuer Kurs angelegt werden soll
                if (kursZumBearbeiten == null)
                {
                    // Neuen Kurs in der Datenbank speichern
                    daten.KursSpeichern(neuerKurs);
                }
                else
                {
                    // Die ID des bestehenden Kurses übernehmen
                    neuerKurs.KursID = kursZumBearbeiten.KursID;

                    // Bestehenden Kurs in der Datenbank aktualisieren
                    daten.KursAktualisieren(neuerKurs);
                }

                // Erfolgsmeldung anzeigen
                MessageBox.Show("Der Kurs wurde erfolgreich gespeichert.");

                // Fenster schließen und Erfolg an die Kursverwaltung zurückgeben
                DialogResult = true;
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "Der Kurs konnte nicht gespeichert werden:\n" + ex.Message,
                    "Datenbankfehler",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }




    }
}
