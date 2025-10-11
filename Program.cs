using Terminal.Gui;
using System.Globalization;

// Product class
public class Produkt
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public decimal Cena { get; set; }
    public string Kategoria { get; set; } = string.Empty;
    public DateTime Utworzono { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"{Id};{Nazwa};{Cena.ToString("F2", CultureInfo.InvariantCulture)};{Kategoria};{Utworzono:yyyy-MM-dd HH:mm:ss}";
    }

    public static Produkt FromCsv(string csvLine)
    {
        var parts = csvLine.Split(';');
        return new Produkt
        {
            Id = int.Parse(parts[0]),
            Nazwa = parts[1],
            Cena = decimal.Parse(parts[2], CultureInfo.InvariantCulture),
            Kategoria = parts[3],
            Utworzono = DateTime.ParseExact(parts[4], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        };
    }
}

// Database service
public static class BazaDanych
{
    private const string PlikCsv = "produkty.csv";
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static void Inicjalizuj()
    {
        if (!File.Exists(PlikCsv))
        {
            File.WriteAllText(PlikCsv, "Id;Nazwa;Cena;Kategoria;Utworzono\n");
        }
    }

    public static List<Produkt> WczytajProdukty()
    {
        var produkty = new List<Produkt>();
        
        if (!File.Exists(PlikCsv)) return produkty;

        var lines = File.ReadAllLines(PlikCsv);
        for (int i = 1; i < lines.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(lines[i]))
            {
                produkty.Add(Produkt.FromCsv(lines[i]));
            }
        }
        
        return produkty;
    }

    public static void ZapiszProdukty(List<Produkt> produkty)
    {
        var lines = new List<string> { "Id;Nazwa;Cena;Kategoria;Utworzono" };
        lines.AddRange(produkty.Select(p => p.ToString()));
        File.WriteAllLines(PlikCsv, lines);
    }

    public static int NoweId()
    {
        var produkty = WczytajProdukty();
        return produkty.Count > 0 ? produkty.Max(p => p.Id) + 1 : 1;
    }
}

// Main application
class Program
{
    private static ListView? listView;
    private static List<Produkt> produkty = new();
    private static Window? mainWindow;

    static void Main()
    {
        Application.Init();
        BazaDanych.Inicjalizuj();
        
        try
        {
            OdswiezProdukty();
            StworzGlowneOkno();
            Application.Run();
        }
        finally
        {
            Application.Shutdown();
        }
    }

    static void StworzGlowneOkno()
    {
        var top = Application.Top;

        // Main menu
        var menu = new MenuBar(new MenuBarItem[] {
            new MenuBarItem("_Plik", new MenuItem[] {
                new MenuItem("_Eksportuj CSV", "Eksportuj dane", EksportujDoCsv),
                new MenuItem("_Wyjście", "Zamknij aplikację", () => Application.RequestStop())
            }),
            new MenuBarItem("_Produkty", new MenuItem[] {
                new MenuItem("_Dodaj", "Dodaj nowy produkt", DodajProdukt),
                new MenuItem("_Edytuj", "Edytuj produkt", EdytujProdukt),
                new MenuItem("_Usuń", "Usuń produkt", UsunProdukt)
            })
        });

        // Main window
        mainWindow = new Window("System Zarządzania Produktami")
        {
            X = 0,
            Y = 1,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        // Products list
        var listLabel = new Label("Lista produktów:")
        {
            X = 1,
            Y = 1
        };

        listView = new ListView(produkty.Select(p => $"{p.Id}. {p.Nazwa} - {p.Cena:C} - {p.Kategoria}").ToList())
        {
            X = 1,
            Y = 2,
            Width = Dim.Fill() - 2,
            Height = Dim.Fill() - 6
        };

        // Buttons
        var dodajBtn = new Button("Dodaj produkt")
        {
            X = 1,
            Y = Pos.Bottom(listView) + 1
        };
        dodajBtn.Clicked += DodajProdukt;

        var edytujBtn = new Button("Edytuj produkt")
        {
            X = Pos.Right(dodajBtn) + 2,
            Y = Pos.Bottom(listView) + 1
        };
        edytujBtn.Clicked += EdytujProdukt;

        var usunBtn = new Button("Usuń produkt")
        {
            X = Pos.Right(edytujBtn) + 2,
            Y = Pos.Bottom(listView) + 1
        };
        usunBtn.Clicked += UsunProdukt;

        var eksportBtn = new Button("Eksportuj CSV")
        {
            X = Pos.Right(usunBtn) + 2,
            Y = Pos.Bottom(listView) + 1
        };
        eksportBtn.Clicked += EksportujDoCsv;

        var wyjscieBtn = new Button("Wyjście")
        {
            X = Pos.Right(eksportBtn) + 2,
            Y = Pos.Bottom(listView) + 1
        };
        wyjscieBtn.Clicked += () => Application.RequestStop();

        mainWindow.Add(listLabel, listView, dodajBtn, edytujBtn, usunBtn, eksportBtn, wyjscieBtn);
        top.Add(menu, mainWindow);
    }

    static void OdswiezProdukty()
    {
        produkty = BazaDanych.WczytajProdukty();
        listView?.SetSource(produkty.Select(p => $"{p.Id}. {p.Nazwa} - {p.Cena:C} - {p.Kategoria}").ToList());
    }

    static void DodajProdukt()
    {
        var dialog = new Dialog("Dodaj nowy produkt", 60, 20);

        var nazwaLabel = new Label("Nazwa:") { X = 1, Y = 1 };
        var nazwaField = new TextField("") { X = 1, Y = 2, Width = Dim.Fill() - 2 };

        var cenaLabel = new Label("Cena:") { X = 1, Y = 4 };
        var cenaField = new TextField("") { X = 1, Y = 5, Width = 20 };

        var kategoriaLabel = new Label("Kategoria:") { X = 1, Y = 7 };
        var kategoriaField = new TextField("") { X = 1, Y = 8, Width = Dim.Fill() - 2 };

        var zapiszBtn = new Button("Zapisz")
        {
            X = 1,
            Y = 11
        };
        
        var anulujBtn = new Button("Anuluj")
        {
            X = Pos.Right(zapiszBtn) + 2,
            Y = 11
        };

        zapiszBtn.Clicked += () =>
        {
            if (string.IsNullOrWhiteSpace(nazwaField.Text.ToString()))
            {
                MessageBox.ErrorQuery("Błąd", "Nazwa jest wymagana!", "OK");
                return;
            }

            if (!decimal.TryParse(cenaField.Text.ToString().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cena) || cena <= 0)
            {
                MessageBox.ErrorQuery("Błąd", "Podaj poprawną cenę!", "OK");
                return;
            }

            var nowyProdukt = new Produkt
            {
                Id = BazaDanych.NoweId(),
                Nazwa = nazwaField.Text.ToString()!,
                Cena = cena,
                Kategoria = kategoriaField.Text.ToString() ?? "",
                Utworzono = DateTime.Now
            };

            produkty.Add(nowyProdukt);
            BazaDanych.ZapiszProdukty(produkty);
            OdswiezProdukty();
            Application.RequestStop();
        };

        anulujBtn.Clicked += () => Application.RequestStop();

        dialog.Add(nazwaLabel, nazwaField, cenaLabel, cenaField, kategoriaLabel, kategoriaField, zapiszBtn, anulujBtn);
        Application.Run(dialog);
    }

    static void EdytujProdukt()
    {
        if (listView?.SelectedItem == -1 || produkty.Count == 0)
        {
            MessageBox.ErrorQuery("Błąd", "Wybierz produkt do edycji!", "OK");
            return;
        }

        var produkt = produkty[listView.SelectedItem];
        var dialog = new Dialog("Edytuj produkt", 60, 20);

        var nazwaLabel = new Label("Nazwa:") { X = 1, Y = 1 };
        var nazwaField = new TextField(produkt.Nazwa) { X = 1, Y = 2, Width = Dim.Fill() - 2 };

        var cenaLabel = new Label("Cena:") { X = 1, Y = 4 };
        var cenaField = new TextField(produkt.Cena.ToString(CultureInfo.InvariantCulture)) { X = 1, Y = 5, Width = 20 };

        var kategoriaLabel = new Label("Kategoria:") { X = 1, Y = 7 };
        var kategoriaField = new TextField(produkt.Kategoria) { X = 1, Y = 8, Width = Dim.Fill() - 2 };

        var zapiszBtn = new Button("Zapisz")
        {
            X = 1,
            Y = 11
        };
        
        var anulujBtn = new Button("Anuluj")
        {
            X = Pos.Right(zapiszBtn) + 2,
            Y = 11
        };

        zapiszBtn.Clicked += () =>
        {
            if (string.IsNullOrWhiteSpace(nazwaField.Text.ToString()))
            {
                MessageBox.ErrorQuery("Błąd", "Nazwa jest wymagana!", "OK");
                return;
            }

            if (!decimal.TryParse(cenaField.Text.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cena) || cena <= 0)
            {
                MessageBox.ErrorQuery("Błąd", "Podaj poprawną cenę!", "OK");
                return;
            }

            produkt.Nazwa = nazwaField.Text.ToString()!;
            produkt.Cena = cena;
            produkt.Kategoria = kategoriaField.Text.ToString() ?? "";

            BazaDanych.ZapiszProdukty(produkty);
            OdswiezProdukty();
            Application.RequestStop();
        };

        anulujBtn.Clicked += () => Application.RequestStop();

        dialog.Add(nazwaLabel, nazwaField, cenaLabel, cenaField, kategoriaLabel, kategoriaField, zapiszBtn, anulujBtn);
        Application.Run(dialog);
    }

    static void UsunProdukt()
    {
        if (listView?.SelectedItem == -1 || produkty.Count == 0)
        {
            MessageBox.ErrorQuery("Błąd", "Wybierz produkt do usunięcia!", "OK");
            return;
        }

        var produkt = produkty[listView.SelectedItem];
        var result = MessageBox.Query("Usuwanie", $"Czy na pewno chcesz usunąć produkt:\n{produkt.Nazwa}?", "Tak", "Nie");
        
        if (result == 0)
        {
            produkty.RemoveAt(listView.SelectedItem);
            BazaDanych.ZapiszProdukty(produkty);
            OdswiezProdukty();
        }
    }

    static void EksportujDoCsv()
    {
        var dialog = new SaveDialog("Eksportuj do CSV", "Wybierz lokalizację pliku:");
        dialog.AllowedFileTypes = new[] { ".csv" };
        dialog.FilePath = $"produkty_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

        Application.Run(dialog);

        if (!string.IsNullOrEmpty(dialog.FilePath?.ToString()))
        {
            try
            {
                File.Copy("produkty.csv", dialog.FilePath.ToString(), true);
                MessageBox.Query("Sukces", "Dane zostały wyeksportowane!", "OK");
            }
            catch (Exception ex)
            {
                MessageBox.ErrorQuery("Błąd", $"Nie udało się wyeksportować: {ex.Message}", "OK");
            }
        }
    }
}