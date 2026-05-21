using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Attendance;
using GYMAPI.Application.Exceptions;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class AttendanceService(
    IRepository<AttendanceRecord> attendanceRecords,
    IRepository<Member> members,
    IMapper mapper)
    : CrudService<AttendanceRecord, AttendanceRecordDto, CreateAttendanceRecordDto, UpdateAttendanceRecordDto>(
        attendanceRecords,
        mapper),
        IAttendanceService
{
    protected override Task ValidateCreateAsync(CreateAttendanceRecordDto dto, CancellationToken cancellationToken) =>
        EnsureMemberExistsAsync(dto.MemberId, cancellationToken);

    protected override Task ValidateUpdateAsync(UpdateAttendanceRecordDto dto, CancellationToken cancellationToken) =>
        EnsureMemberExistsAsync(dto.MemberId, cancellationToken);

    private async Task EnsureMemberExistsAsync(int memberId, CancellationToken cancellationToken)
    {
        if (!await members.ExistsAsync(memberId, cancellationToken))
        {
            throw new NotFoundException($"Member with id {memberId} was not found.");
        }
    }
}
