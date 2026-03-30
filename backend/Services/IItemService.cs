using BuildMaster13.Models;

namespace BuildMaster13.Services;

public interface IItemService
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
    Task<Item> CreateAsync(Item item);
    Task DeleteAsync(int id);
}
