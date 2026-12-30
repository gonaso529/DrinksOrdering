using DrinksOrdering.DTOs.Requests.Tabs;

namespace DrinksOrdering.Services.Interfaces
{
    public interface ITabService
    {
        Task<List<TabDto>> GetPublicAsync(int establishmentId);
        Task<List<TabDto>> GetMineAsync();
        Task<TabDto?> CreateAsync(CreateTabDto dto);
        Task<bool> UpdateAsync(int id, UpdateTabDto dto);
        Task<bool> DeleteAsync(int id);   
    }
}
