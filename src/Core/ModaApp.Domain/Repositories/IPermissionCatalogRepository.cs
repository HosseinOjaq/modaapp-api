using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Permissions;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Repositories;

public interface IPermissionCatalogRepository
{
    Task<PagedResult<Permission>> GetAllAsync(GetAllPermissionCatalogRequestDto request);
    Task<Permission?> GetAsNoTrackingAsync(PermissionType id);
}
