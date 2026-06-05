using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerhuisWPF_UI.Models
{
    public class BewonerUI : INotifyPropertyChanged
    {
        public BewonerUI(int id, string voornaam, string familienaam, string email, string straatnaam, string huisnummer)
        {
            Id = id;
            Voornaam = voornaam;
            Familienaam = familienaam;
            Email = email;
            Straatnaam = straatnaam;
            Huisnummer = huisnummer;
        }

        public int Id { get; set; }

        private string voornaam;
        public string Voornaam
        {
            get { return voornaam; }
            set { voornaam = value; OnPropertyChanged("Voornaam"); }
        }

        private string familienaam;
        public string Familienaam
        {
            get { return familienaam; }
            set { familienaam = value; OnPropertyChanged("Familienaam"); }
        }

        private string email;
        public string Email
        {
            get { return email; }
            set { email = value; OnPropertyChanged("Email"); }
        }

        private string straatnaam;
        public string Straatnaam
        {
            get { return straatnaam; }
            set { straatnaam = value; OnPropertyChanged("Straatnaam"); }
        }

        private string huisnummer;
        public string Huisnummer
        {
            get { return huisnummer; }
            set { huisnummer = value; OnPropertyChanged("Huisnummer"); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
