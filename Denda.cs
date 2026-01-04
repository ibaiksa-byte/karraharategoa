using System;
using System.Collections.Generic;

// Klase honek harategiaren funtzionamendu nagusia kudeatzen du
namespace KarraHarategia
{
    class Denda
    {
        // Karneen zerrenda (inbentarioa)
        public List<Karnea> Inbentarioa { get; private set; }

        // Egindako eskaeren zerrenda
        public List<Eskaera> Eskaerak { get; private set; }

        // Hurrengo eskaeraren IDa kontrolatzeko
        private int hurrengoId = 1;

        // Eraikitzailea: hasierako karneak gehitzen ditu
        public Denda()
        {
            Inbentarioa = new List<Karnea>();
            Eskaerak = new List<Eskaera>();

            // Hasierako karneak
            Inbentarioa.Add(new Karnea("Txahala", 14.5));
            Inbentarioa.Add(new Karnea("Txerria", 9.8));
            Inbentarioa.Add(new Karnea("Oilaskoa", 7.2));
            Inbentarioa.Add(new Karnea("Arkumea", 13.0));
        }

        // Eskaera berri bat sortu eta zerrendan gordetzen du
        public void GehituEskaera(string bezeroa, Karnea karnea, double kiloak)
        {
            Eskaera e = new Eskaera(hurrengoId, bezeroa, karnea, kiloak);
            Eskaerak.Add(e);
            hurrengoId++;
        }

        // Eskaera guztiak pantailan erakusten ditu
        public void ErakutsiEskaerak()
        {
            if (Eskaerak.Count == 0)
            {
                Console.WriteLine("Ez dago eskaerarik.");
                return;
            }

            foreach (Eskaera e in Eskaerak)
                Console.WriteLine(e);
        }

        // Inbentarioko karne guztiak erakusten ditu
        public void ErakutsiInbentarioa()
        {
            for (int i = 0; i < Inbentarioa.Count; i++)
                Console.WriteLine((i + 1) + ". " + Inbentarioa[i]);
        }

        // Karne berri bat gehitzen du inbentariora
        public void GehituKarnea(string izena, double prezioa)
        {
            Inbentarioa.Add(new Karnea(izena, prezioa));
        }

        // Aukeratutako karnearen prezioa aldatzen du
        public void AldatuPrezioa(int idx, double prezioa)
        {
            Inbentarioa[idx].PrezioaKg = prezioa;
        }

        // Aukeratutako karnea inbentariotik ezabatzen du
        public void EzabatuKarnea(int idx)
        {
            Inbentarioa.RemoveAt(idx);
        }

        // Eskaeren estatistika sinpleak erakusten ditu
        public void Estatistikak()
        {
            if (Eskaerak.Count == 0)
            {
                Console.WriteLine("Ez dago daturik.");
                return;
            }

            double total = 0;
            double kiloTotal = 0;

            foreach (Eskaera e in Eskaerak)
            {
                total += e.PrezioTotala;
                kiloTotal += e.Kiloak;
            }

            Console.WriteLine("Eskaera kopurua: " + Eskaerak.Count);
            Console.WriteLine("Fakturazio totala: " + total.ToString("0.00") + " €");
            Console.WriteLine("Batezbesteko kiloak: " +
                              (kiloTotal / Eskaerak.Count).ToString("0.00"));
        }
    }
}

