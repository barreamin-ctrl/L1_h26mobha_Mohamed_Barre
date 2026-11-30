namespace WindCalculator;

class Program
{
    static void Main(string[] args)
    {
        // Deklarera variabler
        double temp;
        double wind;
        double result;
        bool programAktiv = true; 
        
        // Loop som håller programmet igång tills användaren väljer att avsluta
        while (programAktiv)
        {
            Console.WriteLine("\n=== VINDCHILL-MENY ===");
            Console.WriteLine("1. Räkna ut wind chill-faktor");
            Console.WriteLine("2. Avsluta program");
            Console.Write("Gör ditt val");
            string value = Console.ReadLine()?.Trim() ?? string.Empty;

            switch (value)
            {
                case "1":
                    // 1. Läs in temperatur säkert med TryParse
                    Console.Write("\nAnge temperatur (C): ");
                    while (!double.TryParse(Console.ReadLine(), out temp))
                    {
                        Console.Write("Felaktig inmatning. Skriv in ett numeriskt värde: ");
                    }

                    // 2. Fråga om vindhastighetens enhet
                    Console.WriteLine("\nVälj vindhastighetsenhet:");
                    Console.WriteLine("1. km/h");
                    Console.WriteLine("2. m/s");
                    Console.WriteLine("Val (1 eller 2): ");
                    string enhetsval = Console.ReadLine();

                    // Kontrollera att användaren faktiskt skrev 1 eller 2
                    while (enhetsval != "1" && enhetsval != "2")
                    {
                        Console.Write("Ogiltigt val! Välj 1 (km/h) eller 2 (m/s): ");
                        enhetsval = Console.ReadLine();
                    }

                    // 3. Läs in vindhastighet säkert med TryParse (och kräv att talet inte är negativt)
                    Console.Write("\nAnge vindens hastighet: ");
                    while (!double.TryParse(Console.ReadLine(), out wind) || wind < 0) 
                    {
                        Console.Write("Ange ett giltigt positivt tal för vindhastighet: ");
                    }

                    // 4. Omvandla m/s till km/h om valet var 2
                    if (enhetsval == "2")
                    {
                        wind = wind * 3.6;
                    }

                    // 5. Beräkning av WCT med formeln
                    result = 13.12 + (0.6215 * temp) - (11.37 * Math.Pow(wind, 0.16)) +
                             (0.3965 * temp * Math.Pow(wind, 0.16));

                    // 6. Skriv ut resultatet med 1 decimal
                    Console.WriteLine($"\nResultat - Wind chill-faktor: {result.ToString("F1")} °C");

                    // 7. Klassificering av WCT-värdet med if-else-kedja
                    if (result > -25)
                    {
                        Console.WriteLine("Bedömning: Kallt");
                    }
                    else if (result >= -35)
                    {
                        Console.WriteLine("Bedömning: Mycket kallt");
                    }
                    else if (result >= -60)
                    {
                        Console.WriteLine("Bedömning: Risk för frostskada");
                    }
                    else
                    {
                        Console.WriteLine("Bedömning: Stor risk för frostskada");
                    }

                    break;

                case "2":
                    Console.WriteLine("\nProgrammet stängs av. Hejdå!");
                    programAktiv = false;
                    break;

                default:
                    Console.WriteLine("\nOgiltigt menyval, ange 1 eller 2.");
                    break;
            }

        }
    }
        
}
    
