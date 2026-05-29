namespace ProdottiApi.Services;
using ProdottiApi.Models;


public interface ICategoriaService
{
    List<Categoria> GetAll();

    Categoria? GetById(int id);

    Categoria Add(Categoria categoria);

    List<Prodotto> GetProdottiByCategoriaId(int categoriaId);

    bool Delete(int id);
}