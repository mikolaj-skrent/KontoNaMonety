using System;
using System.Collections.Generic;
using System.Text;

namespace KontoNaMonety
{
    internal class KontoNaMonety
    {
        //private decimal[] _historiaWplat = new decimal[5];
        private List<decimal> _historiaWplat = new List<decimal>();

        private static int _ostatniNumerKonta = 0;
        private decimal _saldo;
        private string _numer;

        public string Numer
        {
            get { return _numer; }
        }

        public void Wplac(decimal kwota)
        {
            _saldo += kwota;
            _historiaWplat.Add(kwota);
        }

        public decimal StanKonta()
        {
            return _saldo;
        }

        public KontoNaMonety()
        {
            _ostatniNumerKonta++;
            _numer = _ostatniNumerKonta.ToString();
        }

        public void PokazHistorieWplat()
        {
            Console.WriteLine("Historia wpłat:");
            for (int i = 0; i < _historiaWplat.Count; i++)
            {
                Console.WriteLine($"Wpłata {i + 1}: {_historiaWplat[i]} zł ");
            }
        }
    }

}