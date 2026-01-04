// Klase honek karne mota bat adierazten du
// Karne bakoitzak izen bat eta prezio bat dauka
namespace KarraHarategia
{
    class Karnea
    {
        // Karnearen izena (adib. Txahala)
        public string Izena { get; set; }

        // Karnearen prezioa kilo bakoitzeko
        public double PrezioaKg { get; set; }

        // Eraikitzailea: objektua sortzean balioak emateko
        public Karnea(string izena, double prezioaKg)
        {
            Izena = izena;
            PrezioaKg = prezioaKg;
        }

        // Karnea pantailan erakusteko testua sortzen du
        public override string ToString()
        {
            return Izena + " - " + PrezioaKg.ToString("0.00") + " €/kg";
        }
    }
}
