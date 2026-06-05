using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerhuisWPF_UI.Models
{
    public class GemeenteUI : INotifyPropertyChanged
    {
        public GemeenteUI(int id, string naam, int aantalInwoners)
        {
            Id = id;
            Naam = naam;
            AantalInwoners = aantalInwoners;
        }

        public int Id { get; set; }
        public string Naam { get; set; }

        private int aantalInwoners;
        public int AantalInwoners
        {
            get { return aantalInwoners; }
            set { aantalInwoners = value; OnPropertyChanged("AantalInwoners"); }
        }

        public override string ToString()
        {
            return Naam;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
