namespace BearingManagementApp.Shared.Services
{
    public interface IDataService
    {
        Task<IEnumerable<Bearing>> GetBearingsAsync();
        Task<Bearing?> GetBearingAsync(Guid id);
        Task<Bearing?> CreateBearingAsync(Bearing bearing);
        Task<bool> UpdateBearingAsync(Bearing bearing);
        Task<bool> DeleteBearingAsync(Guid id);
    }
}
