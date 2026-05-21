namespace GYMAPI.Application.DTOs.Attendance;

public sealed record AttendanceRecordDto(
    int Id,
    int MemberId,
    DateTime CheckInUtc,
    DateTime? CheckOutUtc,
    string? Notes);

public sealed record CreateAttendanceRecordDto(
    int MemberId,
    DateTime CheckInUtc,
    DateTime? CheckOutUtc,
    string? Notes);

public sealed record UpdateAttendanceRecordDto(
    int MemberId,
    DateTime CheckInUtc,
    DateTime? CheckOutUtc,
    string? Notes);
