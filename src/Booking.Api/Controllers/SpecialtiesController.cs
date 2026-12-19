using Booking.Domain.Catalog;
using Booking.Domain.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/v1/specialties")]
public class SpecialtiesController(ICatalogRepository catalog) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Specialty>>(StatusCodes.Status200OK, "application/json")]
    public async Task<IReadOnlyList<Specialty>> List(CancellationToken ct) =>
        await catalog.ListSpecialtiesAsync(ct);

    [HttpGet("{id:int}")]
    [ProducesResponseType<Specialty>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<Specialty> GetById(int id, CancellationToken ct) =>
        await catalog.FindSpecialtyAsync(id, ct)
            ?? throw new NotFoundException("Specialty", id);
}