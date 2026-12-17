using DartsApi;
using DartsApi.Services;

var service = new DartsService();
bool fut = true;

while (fut)
{
    Console.Clear();
    Console.WriteLine("=== DARTS API PROFI KEZELŐ ===");
    Console.WriteLine("1. Összes játékos listázása");
    Console.WriteLine("2. Játékos keresése ID alapján");
    Console.WriteLine("3. Új játékos felvitele (POST)");
    Console.WriteLine("4. Játékos módosítása (PUT)");
    Console.WriteLine("5. Játékos törlése (DELETE)");
    Console.WriteLine("6. Statisztikák (LINQ)");
    Console.WriteLine("0. Kilépés");
    Console.Write("\nVálassz menüpontot: ");

    string? valasztas = Console.ReadLine();
    Console.WriteLine();

    try
    {
        switch (valasztas)
        {
            case "1":
                var lista = await service.GetAllAsync();
                foreach (var j in lista.OrderByDescending(x => x.World_Ch_Won))
                {
                    Console.WriteLine($"{j.Id,-3} | {j.Name,-25} | {j.World_Ch_Won}x VB | Szül: {j.Birth_Date}");
                }
                break;

            case "2":
                Console.Write("Add meg az ID-t: ");
                if (int.TryParse(Console.ReadLine(), out int keresettId))
                {
                    var jatekos = await service.GetByIdAsync(keresettId);
                    if (jatekos != null)
                        Console.WriteLine($"Találat: {jatekos.Name} ({jatekos.World_Ch_Won}x VB) - Profil: {jatekos.Profile_Url}");
                    else
                        Console.WriteLine("Nincs ilyen ID-val rendelkező játékos.");
                }
                break;

            case "3":
                var uj = new Darts();
                Console.Write("Név: "); uj.Name = Console.ReadLine() ?? "";
                Console.Write("Születési dátum (ÉÉÉÉ-HH-NN): "); uj.Birth_Date = Console.ReadLine() ?? "";
                Console.Write("VB címek száma: "); int.TryParse(Console.ReadLine(), out int vb); uj.World_Ch_Won = vb;

                bool sikeresPost = await service.CreateAsync(uj);
                Console.WriteLine(sikeresPost ? "Sikeresen létrehozva!" : "Hiba a létrehozáskor.");
                break;

            case "4":
                Console.Write("Módosítandó játékos ID-ja: ");
                if (int.TryParse(Console.ReadLine(), out int modId))
                {
                    var letezo = await service.GetByIdAsync(modId);
                    if (letezo == null)
                    {
                        Console.WriteLine("Nem található ilyen játékos.");
                        break;
                    }

                    Console.Write($"Új név (jelenlegi: {letezo.Name}): ");
                    string? ujNev = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(ujNev)) letezo.Name = ujNev;

                    Console.Write($"Új VB címek száma (jelenlegi: {letezo.World_Ch_Won}): ");
                    if (int.TryParse(Console.ReadLine(), out int ujVb)) letezo.World_Ch_Won = ujVb;

                    bool sikeresPut = await service.UpdateAsync(modId, letezo);
                    Console.WriteLine(sikeresPut ? "Sikeresen frissítve!" : "Hiba a frissítéskor.");
                }
                break;

            case "5":
                Console.Write("Törlendő játékos ID-ja: ");
                if (int.TryParse(Console.ReadLine(), out int torolId))
                {
                    bool sikeresDelete = await service.DeleteAsync(torolId);
                    Console.WriteLine(sikeresDelete ? "Sikeresen törölve!" : "Hiba a törléskor (lehet, hogy nem létezik az ID).");
                }
                break;

            case "6":
                var adatok = await service.GetAllAsync();
                if (adatok.Any())
                {
                    Console.WriteLine($"Játékosok száma: {adatok.Count}");
                    Console.WriteLine($"Összes VB cím: {adatok.Sum(x => x.World_Ch_Won)}");
                    Console.WriteLine($"Legtöbb VB cím: {adatok.Max(x => x.World_Ch_Won)}");
                    Console.WriteLine($"Átlagos VB cím: {adatok.Average(x => x.World_Ch_Won):F2}");
                }
                break;

            case "0":
                fut = false;
                continue;

            default:
                Console.WriteLine("Érvénytelen opció!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hiba történt: {ex.Message}");
    }

    Console.WriteLine("\nNyomj meg egy gombot a folytatáshoz...");
    Console.ReadKey();
}