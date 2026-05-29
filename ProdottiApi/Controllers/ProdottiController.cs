using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ProdottiApi.Dtos;

using ProdottiApi.Mapping;
using ProdottiApi.Models;
using ProdottiApi.Services;



namespace ProdottiApi.Controllers;


[Authorize]
[ApiController]

[Route("api/[controller]")]

[Produces("application/json")]

[ApiVersion(1.0, Deprecated = true)]

[Route("api/v{version:apiVersion}/[controller]")]

public class ProdottiController

    : ControllerBase

{

    private readonly IProdottoService _svc;



    public ProdottiController(

        IProdottoService svc) => _svc = svc;





    [HttpGet]

    [ProducesResponseType(typeof(

        List<ProdottoDto>), 200)]

    public ActionResult<List<ProdottoDto>> GetAll([FromQuery] string? categoria)
    {

        var prodotti = _svc.GetAll();

        if (!string.IsNullOrEmpty(categoria))

            prodotti = prodotti

                .Where(p => p.Categoria

                    .Equals(categoria,

                    StringComparison

                    .OrdinalIgnoreCase))

                .ToList();



        return Ok(prodotti

            .Select(p => p.ToDto())

            .ToList());

    }


    [HttpGet("search")]
    [ProducesResponseType(typeof(List<ProdottoDto>), 200)]
    public ActionResult<List<ProdottoDto>> Search([FromQuery] string? q)
    {
        var prodotti = _svc.GetAll();

        if (!string.IsNullOrEmpty(q))
            prodotti = prodotti
                .Where(p => p.Nome
                    .Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

        return Ok(prodotti
            .Select(p => p.ToDto())
            .ToList());
    }




    [HttpPut("{id:int}")]

    [ProducesResponseType(typeof(ProdottoDto), 200)]

    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]

    [ProducesResponseType(404)]

    public ActionResult<ProdottoDto> Update(int id, UpdateProdottoDto dto)

    {

        var existing = _svc.GetById(id);

        if (existing is null)

            return NotFound();



        // validazione automatica da 

        // [ApiController]!

        _svc.Update(existing with

        {

            Nome = dto.Nome ?? existing.Nome,

            Prezzo = dto.Prezzo ?? existing.Prezzo,

            Categoria = dto.Categoria ?? existing.Categoria

        });



        //_svc.Update(existing);

        return Ok(existing.ToDto());

    }





    [HttpGet("{id:int}")]

    [ProducesResponseType(typeof(

        ProdottoDto), 200)]

    [ProducesResponseType(404)]

    public ActionResult<ProdottoDto>

        GetById(int id)

    {

        var p = _svc.GetById(id);

        return p is null

            ? NotFound()

            : Ok(p.ToDto());

    }



    [HttpPost]

    [ProducesResponseType(typeof(

        ProdottoDto), 201)]

    [ProducesResponseType(typeof(

        ValidationProblemDetails), 400)]

    public ActionResult<ProdottoDto> Create(CreateProdottoDto dto)

    {

        // validazione automatica da 

        // [ApiController]! 

        var entity = dto.ToEntity();

        var created = _svc.Add(entity);

        return CreatedAtAction(

            nameof(GetById),

            new { id = created.Id },

            created.ToDto());

    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]

    [ProducesResponseType(204)]

    [ProducesResponseType(404)]

    public IActionResult Delete(int id)

        => _svc.Delete(id)

            ? NoContent()

            : NotFound();



    // GET profilo: legge i claim dal token 

    [HttpGet("profilo")]

    public ActionResult GetProfilo()

    {

        var userId = User.FindFirst(

            ClaimTypes.NameIdentifier)?.Value;

        var role = User.FindFirst(

            ClaimTypes.Role)?.Value;

        var dept = User.FindFirst(

            "department")?.Value;

        return Ok(new { userId, role, dept });

    }

}