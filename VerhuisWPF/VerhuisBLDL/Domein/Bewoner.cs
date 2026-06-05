using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerhuisBLDL.Domein
{
    public class Bewoner
    {
        public Bewoner(int id, string voornaam, string familienaam, string email, string straatnaam, string huisnummer)
        {
            Id = id;
            Voornaam = voornaam;
            Familienaam = familienaam;
            Email = email;
            Straatnaam = straatnaam;
            Huisnummer = huisnummer;
        }

        public int Id { get; set; }
        public string Voornaam { get; set; }
        public string Familienaam { get; set; }
        public string Email { get; set; }
        public string Straatnaam { get; set; }
        public string Huisnummer { get; set; }

    }
}
