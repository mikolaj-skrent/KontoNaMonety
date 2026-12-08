using System.Globalization;

namespace KontoNaMonety
{
    internal class Automat
    {

        private readonly decimal[] nominaly = [5, 2, 1, 0.5m, 0.2m, 0.1m];
        private readonly int[] liczniki;
        private const int Pojemnosc = 4;

        public Automat()
        {
            liczniki = new int[nominaly.Length];
        }


        public void PokazMonety()
        {
            Console.WriteLine("Monety w automacie:");

            decimal suma = 0;
            for (int i = 0; i < nominaly.Length; i++)
            {
                Console.WriteLine(nominaly[i].ToString("F2") + " zł: " + liczniki[i]);
                suma += nominaly[i] * liczniki[i];
            }

            Console.WriteLine("Łączna wartość monet: " + suma + " zł");
        }


        private readonly decimal[] przyjmowaneMonety = [5, 2, 1, 0.5m, 0.2m, 0.1m];

        public bool WrzucMonete(KontoNaMonety kontoBankowe, string wartoscMonety)
        {
            bool czyUdanyParse = decimal.TryParse(wartoscMonety, CultureInfo.InvariantCulture, out decimal wartosc);

            if (!czyUdanyParse)
            {
                Console.WriteLine("Nieudany odczyt monety.");
                return false;
            }

            int indeks = Array.IndexOf(nominaly, wartosc);
            if (indeks >= 0)
            {
                if (liczniki[indeks] >= Pojemnosc)
                {
                    Console.WriteLine("Brak miejsca na monetę: " + wartosc + " zł. --- ZWROT");
                    return false;
                }


                Console.WriteLine("Moneta przyjęta: " + wartosc + " zł.");
                kontoBankowe.Wplac(wartosc);
                liczniki[indeks]++;
                return true;
            }
            else
            {
                Console.WriteLine("Zła moneta: " + wartosc + " zł.");
                return false;
            }
        }

         public void WrzucMonety(KontoNaMonety kontoBankowe, string monety)
        {
            int zwrocone = 0;
            int przyjete = 0;


            foreach (string moneta in monety.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (WrzucMonete(kontoBankowe, moneta))
                {
                    przyjete++;
                }
                else
                {
                    zwrocone++;
                }

                Console.WriteLine("Przyjęto: " + przyjete + ", zwrócono: " + zwrocone);

            }
        }








        // autmoatyczne dodawanie numeru konta do kazdego z kont bankowych
        public void WyswietlNumerKonta(KontoNaMonety kontoBankowe)
        { 
            Console.WriteLine("Numer konta: " + kontoBankowe.Numer);
        }
    }
}

