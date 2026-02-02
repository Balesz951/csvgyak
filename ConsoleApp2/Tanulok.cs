using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Tanulok
    {
        public string tanulo_neve { get; set; }
        public string osztalya { get; set; }
        public int eletkora { get; set; }
        public double feleves_atlag { get; set; }
        public double ev_vegi_atlag { get; set; }
        public Tanulok(string tanulo_neve, string osztalya, int eletkora, double feleves_atlag, double ev_vegi_atlag)
        {
            this.tanulo_neve = tanulo_neve;
            this.osztalya = osztalya;
            this.eletkora = eletkora;
            this.feleves_atlag = feleves_atlag;
            this.ev_vegi_atlag = ev_vegi_atlag;
        }

    }
}
//tanulo_neve,osztalya,eletkora,feleves_atlag,ev_vegi_atlag
