using System.ComponentModel.DataAnnotations;
using Booking.Domain.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/v1/cities")]
public class CitiesController(ICatalogRepository catalog) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<City>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IReadOnlyList<City>> Search(
        [FromQuery, Required, MinLength(2)] string search,
        CancellationToken ct) =>
        await catalog.SearchCitiesAsync(search, ct);
}