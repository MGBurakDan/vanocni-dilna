using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VanocniDilna
{
    internal class Darek
    {
        private string _nazev;
        private double _cena;

        public Darek(string nazev, double cena)
        {
            _nazev = nazev;
            if(cena >0)
            {
                _cena = cena;
            }
        }

        public string Nazev
        {
            get { return _nazev; }
        }

        public double Cena
        {
            get { return _cena; }
        }
    }
}
