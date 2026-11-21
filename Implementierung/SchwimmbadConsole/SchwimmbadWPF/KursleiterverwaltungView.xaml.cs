
using System;
using System.Windows;
using System.Windows.Controls;
using SchwimmbadWPF.Datenzugriff;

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
    }
}
