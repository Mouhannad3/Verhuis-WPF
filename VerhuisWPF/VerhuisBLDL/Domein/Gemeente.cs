using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerhuisBLDL.Domein
{
    public class Gemeente
    {
        private List<Bewoner> bewoners = new List<Bewoner>();

        public Gemeente(int id, string naam)
        {
            Id = id;
            Naam = naam;
        }

        public int Id { get; set; }
        public string Naam { get; set; }

        public int AantalInwoners
        {
            get { return bewoners.Count; }
        }

        public IReadOnlyList<Bewoner> GeefBewoners()
        {
            return bewoners.AsReadOnly();
        }

        public void VoegBewonerToe(Bewoner bewoner)
        {
            bewoners.Add(bewoner);
        }

        public void VerwijderBewoner(Bewoner bewoner)
        {
            bewoners.Remove(bewoner);
        }

        public override string ToString()
        {
            return Naam;
        }
    }
}
