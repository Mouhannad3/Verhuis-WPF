using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VerhuisBLDL.Domein;
using VerhuisBLDL.Managers;
using VerhuisBLDL.Repo;
using VerhuisWPF_UI.Mappers;
using VerhuisWPF_UI.Models;

namespace VerhuisWPF_UI
{
    public partial class MainWindow : Window
    {
        private GemeenteBeheerder gemeenteBeheerder;

        private List<Gemeente> gemeenten;
        private ObservableCollection<GemeenteUI> gemeentenUI;
        private ObservableCollection<BewonerUI> bewonersUI;

        public MainWindow()
        {
            InitializeComponent();

            gemeenteBeheerder = new GemeenteBeheerder(new VerhuisRepositoryMemory());

            gemeenten = gemeenteBeheerder.GeefGemeenten();

            gemeentenUI = new ObservableCollection<GemeenteUI>();
            bewonersUI = new ObservableCollection<BewonerUI>();

            foreach (Gemeente gemeente in gemeenten)
            {
                gemeentenUI.Add(GemeenteMapper.MapFromDomain(gemeente));
            }

            DataGridGemeenten.ItemsSource = gemeentenUI;
            DataGridBewoners.ItemsSource = bewonersUI;
        }
        
        
        private void DataGridGemeenten_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bewonersUI.Clear();

            GemeenteUI geselecteerdeGemeenteUI = (GemeenteUI)DataGridGemeenten.SelectedItem;

            Gemeente geselecteerdeGemeente =
                gemeenten.First(g => g.Id == geselecteerdeGemeenteUI.Id);

            foreach (Bewoner bewoner in gemeenteBeheerder.GeefBewonersVanGemeente(geselecteerdeGemeente))
            {
                bewonersUI.Add(BewoonerMapper.MapFromDomain(bewoner));
            }
        }

        private void Verhuis_Click(object sender, RoutedEventArgs e)
        {
            GemeenteUI oudeGemeenteUI = (GemeenteUI)DataGridGemeenten.SelectedItem;
            BewonerUI bewonerUI = (BewonerUI)DataGridBewoners.SelectedItem;

            Gemeente oudeGemeente =
                gemeenten.First(g => g.Id == oudeGemeenteUI.Id);

            Bewoner bewoner =
                oudeGemeente.GeefBewoners().First(b => b.Id == bewonerUI.Id);

            WindowVerhuis window = new WindowVerhuis(
                gemeenteBeheerder,
                bewoner,
                oudeGemeente
            );

            if (window.ShowDialog() == true)
            {
                bewonersUI.Remove(bewonerUI);

                UpdateAantalInwoners();
            }
        }

        private void UpdateAantalInwoners()
        {
            foreach (Gemeente gemeente in gemeenten)
            {
                GemeenteUI gemeenteUI =
                    gemeentenUI.First(g => g.Id == gemeente.Id);

                gemeenteUI.AantalInwoners = gemeente.AantalInwoners;
            }
        }
    }
}