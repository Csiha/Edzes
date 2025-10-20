using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edzes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Név bekérése
            string nev;
            while (true)
            {
                Console.Write("Add meg a neved (Vezetéknév Keresztnév): ");
                nev = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(nev) && nev.Trim().Contains(" "))
                {
                    TextInfo textInfo = new CultureInfo("hu-HU", false).TextInfo;
                    nev = textInfo.ToTitleCase(nev.ToLower());
                    break;
                }
                else
                {
                    Console.WriteLine(" Hiba: A névnek két tagból kell állnia (vezetéknév és keresztnév).");
                }
            }

            // 2. Testsúly bekérése
            double testsuly;
            while (true)
            {
                Console.Write("Add meg a testsúlyod kilogrammban (50–120 között): ");
                if (double.TryParse(Console.ReadLine(), out testsuly) && testsuly >= 50 && testsuly <= 120)
                {
                    break;
                }
                else
                {
                    Console.WriteLine(" Hiba: A testsúlynak 50 és 120 közötti számnak kell lennie!");
                }
            }

            // 3. Edzés célja
            int cel;
            Console.WriteLine("\nVálaszd ki az edzés célját:");
            Console.WriteLine("1 - Állóképesség fejlesztése");
            Console.WriteLine("2 - Izomtömeg növelése");
            Console.WriteLine("3 - Fogyás");
            Console.Write("Választásod (1-3): ");
            bool siker = int.TryParse(Console.ReadLine(), out cel);

            string tipus;
            int alaphossz;
            double kaloriaSzorzo;

            if (!siker || cel < 1 || cel > 3)
            {
                Console.WriteLine("\n Hibás célérték!");
                tipus = "Érvénytelen cél";
                alaphossz = 0;
                kaloriaSzorzo = 0;
            }
            else
            {
                switch (cel)
                {
                    case 1:
                        tipus = "Futás / Kerékpározás";
                        alaphossz = 45;
                        kaloriaSzorzo = 0.12;
                        break;
                    case 2:
                        tipus = "Súlyzós edzés";
                        alaphossz = 60;
                        kaloriaSzorzo = 0.10;
                        break;
                    case 3:
                        tipus = "Intervall edzés";
                        alaphossz = 30;
                        kaloriaSzorzo = 0.15;
                        break;
                    default:
                        tipus = "Érvénytelen cél";
                        alaphossz = 0;
                        kaloriaSzorzo = 0;
                        break;
                }
            }

            // --- 3. Feladat: heti edzésnapok és erősség bekérése ---
            double hetiOsszesIdo = 0;

            if (alaphossz > 0)
            {
                int napok;
                while (true)
                {
                    Console.Write("\nHány napot szeretnél edzeni a héten (1–7)? ");
                    if (int.TryParse(Console.ReadLine(), out napok) && napok >= 1 && napok <= 7)
                        break;
                    else
                        Console.WriteLine(" Hiba: 1 és 7 közötti számot adj meg!");
                }

                Console.WriteLine("\n--- Napi edzésidők ---");

                for (int i = 1; i <= napok; i++)
                {
                    int erosseg;
                    while (true)
                    {
                        Console.Write($"Add meg a(z) {i}. nap erősségi szintjét (1–5): ");
                        if (int.TryParse(Console.ReadLine(), out erosseg) && erosseg >= 1 && erosseg <= 5)
                            break;
                        else
                            Console.WriteLine(" Hiba: csak 1 és 5 közötti érték lehet!");
                    }

                    double edzesido = alaphossz * (1 + 0.1 * erosseg);
                    hetiOsszesIdo += edzesido;

                    Console.WriteLine($" {i}. nap: {edzesido:F1} perc");
                }
            }

            // --- 4. Feladat: heti kalória számítása ---
            double elegetettKaloria = testsuly * hetiOsszesIdo * kaloriaSzorzo;

            // --- Eredmények kiírása ---
            Console.WriteLine("\n==============================");
            Console.WriteLine("          ÖSSZESÍTÉS");
            Console.WriteLine("==============================");
            Console.WriteLine($"Név: {nev}");
            Console.WriteLine($"Testsúly: {testsuly} kg");
            Console.WriteLine($"Edzés célja: {tipus}");
            Console.WriteLine($"Teljes heti edzésidő: {hetiOsszesIdo:F1} perc");
            Console.WriteLine($"Elégetett kalória: {elegetettKaloria:F1} kcal");
            Console.WriteLine("==============================");
            Console.WriteLine("Köszönöm, hogy használtad a programot!");

        }
    }
}
