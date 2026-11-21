
using System;
using System.Windows;
using System.Windows.Controls;
using SchwimmbadWPF.Datenzugriff;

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
    }
}
