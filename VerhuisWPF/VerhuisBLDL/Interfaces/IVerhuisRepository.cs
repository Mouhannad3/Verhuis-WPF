using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerhuisBLDL.Domein;

namespace VerhuisBLDL.Interfaces
{
    public interface IVerhuisRepository
    {
        List<Gemeente> GeefGemeenten();

        Gemeente GeefGemeente(int id);

        void VerhuisBewoner(
            Bewoner bewoner,
            Gemeente oudeGemeente,
            Gemeente nieuweGemeente,
            string nieuweStraatnaam,
            string nieuwHuisnummer);

        

       void VerwijderBewoner(Gemeente gemeente, Bewoner bewoner);
    }
}
