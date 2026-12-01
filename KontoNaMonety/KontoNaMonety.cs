using System;
using System.Collections.Generic;
using System.Text;

namespace KontoNaMonety
{
    internal class KontoNaMonety
    {
        //private decimal[] _historiaWplat = new decimal[5];
        private List<decimal> _historiaWplat = new List<decimal>();
        private decimal _saldo;
        private string _numer;

        public decimal Saldo
        {
            get { return _saldo; }
            private set { _saldo = value; }
        }

        public string Numer
        {
            get { return _numer; }
        }

        public void Wplac(decimal kwota)
        {
            _saldo += kwota;
        }

        public decimal StanKonta()
        {
            return _saldo;
        }
    }

}