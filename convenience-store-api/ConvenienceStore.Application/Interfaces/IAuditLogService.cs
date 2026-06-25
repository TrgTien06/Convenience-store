using ConvenienceStore.Application.DTOs.AuditLogs;
using ConvenienceStore.Application.DTOs.Common;

namespace ConvenienceStore.Application.Interfaces;

public interface IAuditLogService
{
    Task<ApiResponse<PagedResult<AuditLogDto>>> GetLogsAsync(AuditLogFilterDto filter);
    Task LogAsync(string userType, int? userId, string userName, string action, 
        string entityType, int? entityId = null, string? oldValues = null, 
        string? newValues = null, string? ipAddress = null);
}
