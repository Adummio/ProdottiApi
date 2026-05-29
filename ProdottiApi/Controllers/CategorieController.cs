using Microsoft.AspNetCore.Mvc;

using ProdottiApi.Models;

using ProdottiApi.Services;



namespace ProdottiApi.Controllers;



[ApiController]

[Route("api/[controller]")]

public class CategorieController : ControllerBase

{

    private readonly ICategoriaService _service;



    public CategorieController(

        ICategoriaService service)

        => _service = service;



    [HttpGet]

    public ActionResult<List<Categoria>> GetAll()

        => Ok(_service.GetAll());



    [HttpGet("{id}")]

    public ActionResult<Categoria> GetById(int id)

    {

        var p = _service.GetById(id);

        return p is null

            ? NotFound()

            : Ok(p);

    }

    [HttpGet("{id}/prodotti")]
    public ActionResult<List<Prodotto>> GetProdottiByCategoriaId(int id)

    {

        var prodotti = _service.GetProdottiByCategoriaId(id);

        return prodotti is null

            ? NotFound()

            : Ok(prodotti);

    }



    [HttpPost]

    public ActionResult<Categoria> Create(

        Categoria categoria)

    {

        var nuova = _service.Add(categoria);

        return CreatedAtAction(

            nameof(GetById),

            new { id = nuova.Id },

            nuova);

    }



    [HttpDelete("{id}")]

    public IActionResult Delete(int id)

        => _service.Delete(id)

            ? NoContent()

            : NotFound();

}