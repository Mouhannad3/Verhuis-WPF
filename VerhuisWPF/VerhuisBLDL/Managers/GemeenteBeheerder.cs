using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerhuisBLDL.Domein;
using VerhuisBLDL.Interfaces;

namespace VerhuisBLDL.Managers
{
    public class GemeenteBeheerder
    {
        private IVerhuisRepository repo;

        public GemeenteBeheerder(IVerhuisRepository repo)
        {
            this.repo = repo;
        }

        public List<Gemeente> GeefGemeenten()
        {
            return repo.GeefGemeenten();
        }

        public IReadOnlyList<Bewoner> GeefBewonersVanGemeente(Gemeente gemeente)
        {
            return gemeente.GeefBewoners();
        }

        public void VerhuisBewoner(Bewoner bewoner, Gemeente oudeGemeente, Gemeente nieuweGemeente, string nieuweStraatnaam, string nieuwHuisnummer)
        {
            repo.VerhuisBewoner(bewoner, oudeGemeente, nieuweGemeente, nieuweStraatnaam, nieuwHuisnummer);
        }

        public void VerwijderBewoner(Gemeente gemeente, Bewoner bewoner)
        {
            repo.VerwijderBewoner(gemeente, bewoner);
        }
    }
}
