using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerhuisBLDL.Domein;
using VerhuisBLDL.Interfaces;

namespace VerhuisBLDL.Repo
{
    public class VerhuisRepositoryMemory : IVerhuisRepository
    {
        private List<Gemeente> gemeenten = new();
        

        public VerhuisRepositoryMemory()
        {
            Gemeente gent = new Gemeente(1, "Gent");
            Gemeente aalst = new Gemeente(2, "Aalst");
            Gemeente eeklo = new Gemeente(3, "Eeklo");
            Gemeente genk = new Gemeente(4, "Genk");

            gemeenten.Add(gent);
            gemeenten.Add(aalst);
            gemeenten.Add(eeklo);
            gemeenten.Add(genk);

            gent.VoegBewonerToe(new Bewoner(1, "Mouhannad", "Yaghi", "mouhnnad@gmail.com", "Veldstraat", "10"));
            gent.VoegBewonerToe(new Bewoner(2, "Mathieu", "Wit", "mathieu@gmail.com", "Kouter", "53"));

            aalst.VoegBewonerToe(new Bewoner(3, "Tom", "Van der Meer", "tom@gmail.com", "Stationsstraat", "8"));
            aalst.VoegBewonerToe(new Bewoner(4, "Tommy", "Claes", "tommy@gmail.com", "Stationsstraat", "8"));

            eeklo.VoegBewonerToe(new Bewoner(5, "Ashley", "De Leeuw", "ashley@gmail.com", "Molenstraat", "125"));
            eeklo.VoegBewonerToe(new Bewoner(6, "Kathy", "Black", "kathy@gmail.com", "Nieuwsstraat", "1c"));

            genk.VoegBewonerToe(new Bewoner(7, "Sofie", "Willems", "sofie@gmail.com", "Bosstraat", "46"));
            genk.VoegBewonerToe(new Bewoner(8, "Sofie", "Willems", "sofie@gmail.com", "BBstraat", "46"));
        }

        public List<Gemeente> GeefGemeenten()
        {
            return gemeenten;
        }

        public Gemeente GeefGemeente(int id)
        {
            return gemeenten.First(g => g.Id == id);
        }

        public void VerhuisBewoner(Bewoner bewoner, Gemeente oudeGemeente, Gemeente nieuweGemeente, string nieuweStraatnaam, string nieuwHuisnummer)
        {
            oudeGemeente.VerwijderBewoner(bewoner);

            bewoner.Straatnaam = nieuweStraatnaam;
            bewoner.Huisnummer = nieuwHuisnummer;

            nieuweGemeente.VoegBewonerToe(bewoner);
        }


        public void VerwijderBewoner(Gemeente gemeente, Bewoner bewoner)
        {
            gemeente.VerwijderBewoner(bewoner);
        }
    }
}
