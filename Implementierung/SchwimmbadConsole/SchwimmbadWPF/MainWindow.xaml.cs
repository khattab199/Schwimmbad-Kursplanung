using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SchwimmbadWPF
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            InhaltBereich.Content = new DashboardView();

            try
            {
                Daten.DatenbankVerbindung db = new Daten.DatenbankVerbindung();

                using (var verbindung = db.VerbindungOeffnen())
                {
                    MessageBox.Show(
                        "Verbindung zur SchwimmbadDB erfolgreich!",
                        "Datenbanktest");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Datenbankverbindung fehlgeschlagen:\n" + ex.Message,
                    "Fehler");
            }
        }



        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            InhaltBereich.Content = new DashboardView();
        }

        private void btnKursverwaltung_Click(object sender, RoutedEventArgs e)
        {
            InhaltBereich.Content = new KursverwaltungView();
        }

        private void btnTeilnehmerverwaltung_Click(object sender, RoutedEventArgs e)
        {
            InhaltBereich.Content = new TeilnehmerverwaltungView();
        }

        private void btnKursleiterverwaltung_Click(object sender, RoutedEventArgs e)
        {
            InhaltBereich.Content = new KursleiterverwaltungView();
        }

    }
}
