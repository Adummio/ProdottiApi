namespace ProdottiApi.Models;



public record Categoria(

    int Id,

    string Nome,

    string Descrizione,

    List<Prodotto> Prodotti);