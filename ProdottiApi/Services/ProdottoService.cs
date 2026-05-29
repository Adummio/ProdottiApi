// Services/ProdottoService.cs 

using ProdottiApi.Models;

namespace ProdottiApi.Services;



public class ProdottoService : IProdottoService

{

    private readonly List<Prodotto> _prodotti =

    [

        new(1, "Monitor 4K", 599.99m, "Elettronica"),

        new(2, "Tastiera Meccanica", 149.99m, "Periferiche"),

        new(3, "Mouse Wireless", 79.99m, "Periferiche"),

        new(4, "Smartphone", 899.99m, "Elettronica"),

        new(5, "Cuffie Bluetooth", 199.99m, "Audio"),

        new(6, "Stampante 3D", 499.99m, "Elettronica"),

        new(7, "Router Wi-Fi 6", 129.99m, "Networking"),

        new(8, "Hard Disk Esterno", 89.99m, "Storage"),

        new(9, "Scheda Grafica", 699.99m, "Componenti"),

        new(10, "Altoparlante Smart", 149.99m, "Audio"),

        new(11, "Webcam HD", 59.99m, "Periferiche"),

        new(12, "Tablet", 399.99m, "Elettronica"),

        new(13, "Power Bank", 49.99m, "Accessori"),
        new(14, "Smartwatch", 199.99m, "Elettronica"),
        new(15, "Microfono USB", 89.99m, "Audio"),
        new(16, "Scheda Madre", 299.99m, "Componenti"),
        new(17, "Processore", 399.99m, "Componenti"),
        new(18, "RAM 16GB", 129.99m, "Componenti"),
        new(19, "SSD 1TB", 149.99m, "Storage"),
        new(20, "Case PC", 99.99m, "Componenti")
    ];

    private int _nextId = 4;



    private readonly ILogger<ProdottoService>

        _logger;



    public ProdottoService(

        ILogger<ProdottoService> logger)

        => _logger = logger;



    public List<Prodotto> GetAll()

    {

        _logger.LogInformation(

            "Restituiti {Count} prodotti",

            _prodotti.Count);

        return _prodotti;

    }



    public Prodotto? GetById(int id)

        => _prodotti.FirstOrDefault(

            p => p.Id == id);



    public Prodotto Add(Prodotto prodotto)

    {

        var nuovo = prodotto with

        { Id = _nextId++ };

        _prodotti.Add(nuovo);

        _logger.LogInformation(

            "Aggiunto prodotto {Id}: {Nome}",

            nuovo.Id, nuovo.Nome);

        return nuovo;

    }

    public Prodotto? Update(Prodotto prodotto)

    {

        var index = _prodotti.FindIndex(

            p => p.Id == prodotto.Id);

        if (index == -1)

            return null;

        _prodotti[index] = prodotto;

        _logger.LogInformation(

            "Aggiornato prodotto {Id}: {Nome}",

            prodotto.Id, prodotto.Nome);

        return prodotto;

    }



    public bool Delete(int id)

    {

        var removed = _prodotti

            .RemoveAll(p => p.Id == id);

        return removed > 0;

    }

}