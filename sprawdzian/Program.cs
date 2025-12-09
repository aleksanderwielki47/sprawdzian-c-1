using System;
class Program
{
    static void Main()
    {
        // 1. Powitanie użytkownika
        Console.WriteLine("=== KALKULATOR BMI ===");
        Console.WriteLine();
        // 2. Pobierz wagę
        Console.Write("Podaj swoją wagę w kg: ");
        string wagaText = Console.ReadLine();
        double waga = double.Parse(wagaText);
        // 3. Pobierz wzrost
        Console.Write("Podaj swój wzrost w metrach: ");
        string wzrostText = Console.ReadLine();
        double wzrost = double.Parse(wzrostText);
        // 4. Oblicz BMI
        // TODO: Oblicz BMI według wzoru
        double bmi = waga /(wzrost * wzrost); // UZUPEŁNIJ
                        // 5. Wyświetl wynik
        Console.WriteLine();
        Console.WriteLine($"Twoje BMI wynosi: {bmi:F2}");
        // 6. Określ kategorię i wyświetl komunikat
        // TODO: Użyj instrukcji if–else if–else
        if (bmi < 18.5)
        {
            Console.Write("Niedowaga. ");
            Console.WriteLine("nie luzna guma");
        }
        else if (bmi < 25)
        {
            Console.WriteLine("Waga prawidlowa");
            Console.WriteLine("luzna guuma!");
        }
        else if (bmi < 30)
        {
            Console.WriteLine("Nadwaga");
            Console.WriteLine("paradoksalnie to glownie dieta");
        }
        else
        {
            Console.WriteLine("Otyłość");
            Console.WriteLine("tak nie rob ok?");
        }
    }
}