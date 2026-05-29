using ProdottiApi.Models;

namespace ProdottiApi.Services;


public class CategoriaService : ICategoriaService
{

    private readonly List<Categoria> _categorie =

    [

        new(1, "Periferiche", "Tastiere, mouse e altro", new List<Prodotto>()),

        new(2, "Elettronica", "Monitor, TV e altro", new List<Prodotto>()),

        new(3, "Abbigliamento", "Vestiti, scarpe e altro", new List<Prodotto>()),

    ];

    private readonly ILogger<CategoriaService> _logger;

    private int _nextId = 4;

    public CategoriaService(

        ILogger<CategoriaService> logger)

        => _logger = logger;

    public List<Categoria> GetAll()
    {
        _logger.LogInformation(

            "Restituiti {Count} categorie",

            _categorie.Count);

        return _categorie;
    }

    public Categoria? GetById(int id)
    => _categorie.FirstOrDefault(

            c => c.Id == id);

    public Categoria Add(Categoria categoria)
    {
        var nuova = categoria with

        { Id = _nextId++ };

        _categorie.Add(nuova);

        _logger.LogInformation(

            "Aggiunta categoria {Id}: {Nome}",

            nuova.Id, nuova.Nome);

        return nuova;
    }

    public List<Prodotto> GetProdottiByCategoriaId(int categoriaId)
    => _categorie.FirstOrDefault(

            c => c.Id == categoriaId)?.Prodotti ?? new List<Prodotto>();

    public bool Delete(int id)
    {
        var removed = _categorie

            .RemoveAll(c => c.Id == id);

        return removed > 0;
    }
}