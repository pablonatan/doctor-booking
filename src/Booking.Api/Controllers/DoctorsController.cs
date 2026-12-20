using System.ComponentModel.DataAnnotations;
using Booking.Domain.Search;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/v1/doctors")]
public class DoctorsController(IDoctorSearch search) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<DoctorSummary>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<PagedResult<DoctorSummary>> Search(
        [FromQuery, Required] int specialtyId,
        [FromQuery, Required] int cityId,
        CancellationToken ct,
        [FromQuery, Range(1, 1000)] int page = 1,
        [FromQuery, Range(1, 50)] int pageSize = 20) =>
        await search.SearchDoctorsAsync(specialtyId, cityId, page, pageSize, ct);

    [HttpGet("{id:int}/slots")]
    [ProducesResponseType<IReadOnlyList<FreeSlot>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<FreeSlot>>> FreeSlots(
        int id,
        [FromQuery, Required] DateOnly from,
        [FromQuery, Required] DateOnly to,
        CancellationToken ct)
    {
        if (to < from || to > from.AddDays(30))
        {
            ModelState.AddModelError("to", "'to' must be between 'from' and 30 days after it.");
            return ValidationProblem(ModelState);
        }

        return Ok(await search.ListFreeSlotsAsync(id, from, to, ct));
    }
}