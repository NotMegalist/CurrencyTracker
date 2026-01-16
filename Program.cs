using CurrencyTracker.Models;
using CurrencyTracker.Services;

namespace CurrencyTracker;

class Program
{
    static async Task Main(string[] args)
    {
        var service = new CurrencyService();
        List<Currency> currencies = new List<Currency>();

        Console.WriteLine("Veriler yükleniyor...");
        currencies = await service.GetCurrenciesAsync();

        if (currencies.Count == 0)
        {
            Console.WriteLine("Döviz verileri alınamadı. Uygulama kapatılıyor.");
            return;
        }

        Console.WriteLine("Veriler başarıyla yüklendi.");
        
        while (true)
        {
            Console.WriteLine("\n===== CurrencyTracker =====");
            Console.WriteLine("1. Tüm dövizleri listele");
            Console.WriteLine("2. Koda göre döviz ara");
            Console.WriteLine("3. Belirli bir değerden büyük dövizleri listele");
            Console.WriteLine("4. Dövizleri değere göre sırala");
            Console.WriteLine("5. İstatistiksel özet göster");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminiz: ");

            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    ListAllCurrencies(currencies);
                    break;
                case "2":
                    SearchByCode(currencies);
                    break;
                case "3":
                    FilterByValue(currencies);
                    break;
                case "4":
                    SortByValue(currencies);
                    break;
                case "5":
                    ShowStatistics(currencies);
                    break;
                case "0":
                    Console.WriteLine("Çıkış yapılıyor...");
                    return;
                default:
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                    break;
            }
        }
    }

    // 1. Tüm dövizleri listele
    static void ListAllCurrencies(List<Currency> currencies)
    {
        Console.WriteLine("\n--- Tüm Dövizler ---");
        var query = currencies.Select(c => c);
        
        foreach (var c in query)
        {
            Console.WriteLine($"{c.Code}: {c.Rate}");
        }
    }

    // 2. Koda göre döviz ara
    static void SearchByCode(List<Currency> currencies)
    {
        Console.Write("\nDöviz Kodu Girin: ");
        var code = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(code))
        {
            Console.WriteLine("Geçersiz kod.");
            return;
        }

        var results = currencies.Where(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).ToList();

        if (results.Any())
        {
            foreach (var c in results)
            {
                Console.WriteLine($"{c.Code}: {c.Rate}");
            }
        }
        else
        {
            Console.WriteLine("Döviz bulunamadı.");
        }
    }

    // 3. Belirli bir değerden büyük dövizleri listele
    static void FilterByValue(List<Currency> currencies)
    {
        Console.Write("\nMinimum Değer Girin: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal minVal))
        {
            var results = currencies.Where(c => c.Rate > minVal).ToList();
            
            Console.WriteLine($"\n{minVal} değerinden büyük {results.Count} döviz bulundu:");
            foreach (var c in results)
            {
                Console.WriteLine($"{c.Code}: {c.Rate}");
            }
        }
        else
        {
            Console.WriteLine("Geçersiz sayı formatı.");
        }
    }

    // 4. Dövizleri değere göre sırala
    static void SortByValue(List<Currency> currencies)
    {
        Console.Write("\nSıralama Türü (1: Artan, 2: Azalan): ");
        var choice = Console.ReadLine();

        if (choice == "1")
        {
            var sorted = currencies.OrderBy(c => c.Rate);
            foreach (var c in sorted)
            {
                Console.WriteLine($"{c.Code}: {c.Rate}");
            }
        }
        else if (choice == "2")
        {
            var sorted = currencies.OrderByDescending(c => c.Rate);
            foreach (var c in sorted)
            {
                Console.WriteLine($"{c.Code}: {c.Rate}");
            }
        }
        else
        {
            Console.WriteLine("Geçersiz seçim.");
        }
    }

    // 5. İstatistiksel özet göster
    static void ShowStatistics(List<Currency> currencies)
    {
        Console.WriteLine("\n--- İstatistiksel Özet ---");
        
        var count = currencies.Count();
        var max = currencies.Max(c => c.Rate);
        var min = currencies.Min(c => c.Rate);
        var average = currencies.Average(c => c.Rate);
        
        var maxCurrency = currencies.First(c => c.Rate == max);
        var minCurrency = currencies.First(c => c.Rate == min);

        Console.WriteLine($"Toplam Döviz Sayısı: {count}");
        Console.WriteLine($"En Yüksek Kur: {maxCurrency.Code} ({max})");
        Console.WriteLine($"En Düşük Kur: {minCurrency.Code} ({min})");
        Console.WriteLine($"Ortalama Kur: {average:F4}");
    }
}
