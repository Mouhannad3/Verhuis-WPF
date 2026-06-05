using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerhuisBLDL.Domein;
using VerhuisWPF_UI.Models;

namespace VerhuisWPF_UI.Mappers
{
    public static class BewoonerMapper
    {
        public static BewonerUI MapFromDomain(Bewoner b)
        {
            return new BewonerUI(
                b.Id,
                b.Voornaam,
                b.Familienaam,
                b.Email,
                b.Straatnaam,
                b.Huisnummer
            );
        }

        public static Bewoner MapToDomain(BewonerUI b)
        {
            return new Bewoner(
                b.Id,
                b.Voornaam,
                b.Familienaam,
                b.Email,
                b.Straatnaam,
                b.Huisnummer
            );
        }
    }
}
