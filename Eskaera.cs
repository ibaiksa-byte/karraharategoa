using System;

// Klase honek bezero batek egindako eskaera bat adierazten du
namespace KarraHarategia
{
    class Eskaera
    {
        // Eskaeraren identifikadorea
        public int Id { get; set; }

        // Bezeroaren izena
        public string Bezeroa { get; set; }

        // Eskaeran aukeratutako karnea
        public Karnea Karnea { get; set; }

        // Eskatutako kilo kopurua
        public double Kiloak { get; set; }

        // Eskaeraren prezio totala
        public double PrezioTotala { get; set; }

        // Eraikitzailea: eskaera sortzeko erabiltzen da
        public Eskaera(int id, string bezeroa, Karnea karnea, double kiloak)
        {
            Id = id;
            Bezeroa = bezeroa;
            Karnea = karnea;
            Kiloak = kiloak;

            // Prezioa kalkulatzen da sortzean
            PrezioTotala = KalkulatuPrezioa();
        }

        // Prezio totala kalkulatzen duen metodo pribatua
        // 5 kilo edo gehiago badira, %5 deskontua aplikatzen da
        private double KalkulatuPrezioa()
        {
            double totala = Karnea.PrezioaKg * Kiloak;

            if (Kiloak >= 5)
                totala *= 0.95;

            return totala;
        }

        // Eskaera pantailan modu ulergarrian erakusteko
        public override string ToString()
        {
            return "ID: " + Id +
                   " | Bezeroa: " + Bezeroa +
                   " | Karnea: " + Karnea.Izena +
                   " | Kiloak: " + Kiloak +
                   " | Prezioa: " + PrezioTotala.ToString("0.00") + " €";
        }
    }
}
`
