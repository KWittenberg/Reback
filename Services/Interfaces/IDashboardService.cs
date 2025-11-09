namespace Reback.Services.Interfaces;

public interface IDashboardService
{
    Task<Result<DashboardDto>> GetAllAsync();
}