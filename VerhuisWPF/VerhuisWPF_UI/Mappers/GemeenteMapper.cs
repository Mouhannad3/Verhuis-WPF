using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerhuisBLDL.Domein;
using VerhuisWPF_UI.Models;

namespace VerhuisWPF_UI.Mappers
{
   public static class GemeenteMapper
    {
        public static GemeenteUI MapFromDomain(Gemeente gemeente)
        {
            return new GemeenteUI(
                gemeente.Id,
                gemeente.Naam,
                gemeente.AantalInwoners
            );
        }

        public static Gemeente MapToDomain(GemeenteUI gemeente)
        {
            return new Gemeente(
                gemeente.Id,
                gemeente.Naam
            );
        }
    }
}
