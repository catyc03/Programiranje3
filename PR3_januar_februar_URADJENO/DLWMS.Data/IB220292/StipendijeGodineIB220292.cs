using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLWMS.Data.IB220292
{
    public class StipendijeGodineIB220292
    {
        public int Id { get; set; }
        public int Godina { get; set; }
        public int Iznos { get; set; }
        public int StipendijaId { get; set; }
        public StipendijeIB220292 Stipendija { get; set; }
        public override string ToString()
        {
            return Stipendija.Naziv;
        }
    }
}
