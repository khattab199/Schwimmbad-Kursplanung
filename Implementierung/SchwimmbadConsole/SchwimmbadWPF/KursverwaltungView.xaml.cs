
using System;
using System.Windows;
using System.Windows.Controls;
using SchwimmbadWPF.Datenzugriff;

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
