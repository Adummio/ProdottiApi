// Services/IProdottoService.cs 

using ProdottiApi.Models;

namespace ProdottiApi.Services;



public interface IProdottoService

{

    List<Prodotto> GetAll();

    Prodotto? GetById(int id);

    Prodotto Add(Prodotto prodotto);

    Prodotto? Update(Prodotto prodotto);

    bool Delete(int id);
    

}