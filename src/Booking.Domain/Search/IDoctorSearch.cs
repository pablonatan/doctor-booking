namespace Booking.Domain.Search;

public interface IDoctorSearch
{
    Task<PagedResult<DoctorSummary>> SearchDoctorsAsync(
        int specialtyId, int cityId, int page, int pageSize, CancellationToken ct);

    Task<IReadOnlyList<FreeSlot>> ListFreeSlotsAsync(
        int doctorId, DateOnly from, DateOnly to, CancellationToken ct);
}