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
using System.Windows.Shapes;
using VerhuisBLDL.Domein;
using VerhuisBLDL.Managers;

namespace VerhuisWPF_UI
{
    /// <summary>
    /// Interaction logic for WindowVerhuis.xaml
    /// </summary>
    public partial class WindowVerhuis : Window
    {
        GemeenteBeheerder gemeenteBeheerder;
        Bewoner bewoner;
        Gemeente oudeGemeente;
        public WindowVerhuis(GemeenteBeheerder gemeenteBeheerder, Bewoner bewoner, Gemeente oudeGemeente)
        {
            InitializeComponent();
            this.gemeenteBeheerder = gemeenteBeheerder;
            this.bewoner = bewoner;
            this.oudeGemeente = oudeGemeente;

            TextBoxId.Text = bewoner.Id.ToString();
            TextBoxOudeGemeente.Text = oudeGemeente.Naam;
            TextBoxNaam.Text = $"{bewoner.Voornaam} {bewoner.Familienaam}";
            TextBoxOudAdres.Text = $"{bewoner.Straatnaam} {bewoner.Huisnummer}";

            ComboBoxNieuweGemeente.ItemsSource =
                gemeenteBeheerder.GeefGemeenten()
                                 .Where(g => g.Id != oudeGemeente.Id)
                                 .ToList();

            ComboBoxNieuweGemeente.SelectedIndex = 0;
        }

        private void ButtonVerhuis_Click(object sender, RoutedEventArgs e)
        {
            Gemeente nieuweGemeente = (Gemeente)ComboBoxNieuweGemeente.SelectedItem;

            gemeenteBeheerder.VerhuisBewoner(
                bewoner,
                oudeGemeente,
                nieuweGemeente,
                TextBoxNieuweStraatnaam.Text,
                TextBoxNieuwHuisnummer.Text
            );

            MessageBox.Show("Verhuis is in orde",  $"Verhuis van {bewoner.Voornaam} {bewoner.Familienaam}");
            DialogResult = true;
            Close();
        }
    }
    
            
}

