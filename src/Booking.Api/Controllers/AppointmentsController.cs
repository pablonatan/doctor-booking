using Booking.Api.Contracts;
using Booking.Api.Members;
using Booking.Domain.Scheduling;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/v1/appointments")]
public class AppointmentsController(IBookingService booking, ICurrentMember member) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<BookedAppointment>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<ActionResult<BookedAppointment>> Book(BookAppointmentRequest request, CancellationToken ct)
    {
        if (member.Id is not int memberId)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Who is booking? Send X-Member-Id.");

        var appointment = await booking.BookAsync(memberId, request.SlotId, ct);
        return StatusCode(StatusCodes.Status201Created, appointment);
    }
}