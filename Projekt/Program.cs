namespace Projekt;

class Program
{
        const int IloscTur = 5;
        const int PunktyAkcjiNaTure = 2;
        const int PoczatkowaStabilnosc = 3;
        const int KosztWplywuNaBoga = 1;
        const int KosztZmianyTrybu = 2;
        const int TrybJednomyslny = 1;
        const int TrybWiekszosci = 2;
        const int TrybIdeaDobra = 3;
        const int IndeksZeus = 0;
        
    static void Main(string[] args)
    {
        string[] bogowie = {"Zeus", "Atena", "Ares"};
        string[] czyny = {"Obrona miasta", "Złamanie przysięgi", "Pomoc wędrowcowi", "Zemsta rodowa"};
        bool[,] lubi =
        {
          {true, false, true, false},
          {true, false, true, false},  
          {true, false, false, true}  
        };
        bool[] sprawiedliwy = {true, false, true, false};

        int trybDefinicji = TrybJednomyslny;
        int stabilnosc = PoczatkowaStabilnosc;

    }
}
