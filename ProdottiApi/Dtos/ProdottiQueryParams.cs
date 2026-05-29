// Dtos/ProdottiQueryParams.cs 

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace ProdottiApi.Dtos; 

 

public record ProdottiQueryParams 

{ 

    private const int MaxPageSize = 50; 

    private int _pageSize = 10; 

 

    public int Page { get; init; } = 1; 

    public int PageSize 

    { 

        get => _pageSize; 

        init => _pageSize = 

            Math.Min(value, MaxPageSize); 

    } 

    public string? Categoria { get; init; } 

    public string? OrderBy { get; init; } 

    [FromQuery(Name = "afterId")]
    [DefaultValue(0)]
    public int AfterId { get; init; } = 0;

    [FromQuery(Name = "limit")]
    [Range(1, 100)]
    [DefaultValue(5)]
    public int Limit { get; init; } = 5;

} 