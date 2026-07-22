using ItemApi.Models;
using ItemApi.Repositories;

namespace ItemApi.Services
{
    public class ItemService
    {
        private readonly ItemRepository _repo;

        public ItemService(ItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<string> AddAsync(ItemMaster item)
        {
            if (string.IsNullOrWhiteSpace(item.ItemName))
                throw new Exception("Item Name required");

            if (item.WarrantyEndDate <= item.WarrantyStartDate)
                throw new Exception("End date must be greater");

            if (item.ItemType != "P" && item.ItemType != "T")
                throw new Exception("Invalid ItemType");

            return await _repo.AddAsync(item);
        }

        public async Task<List<ItemMaster>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task UpdateAsync(ItemMaster item)
            => await _repo.UpdateAsync(item);

        public async Task DeleteAsync(string code)
            => await _repo.DeleteAsync(code);

        public async Task<List<Category>> GetCategoriesAsync()
            => await _repo.GetCategoriesAsync();
    }
}