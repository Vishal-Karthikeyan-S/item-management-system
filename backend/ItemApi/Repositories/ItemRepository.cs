using ItemApi.Models;
using ItemApi.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ItemApi.Repositories
{
    public class ItemRepository
    {
        private readonly DbHelper _db;

        public ItemRepository(DbHelper db)
        {
            _db = db;
        }

        // 🔥 INSERT
        public async Task<string> AddAsync(ItemMaster item)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_InsertItem", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
            cmd.Parameters.AddWithValue("@CategoryCode", item.CategoryCode);
            cmd.Parameters.AddWithValue("@WarrantyStartDate", item.WarrantyStartDate);
            cmd.Parameters.AddWithValue("@WarrantyEndDate", item.WarrantyEndDate);
            cmd.Parameters.AddWithValue("@ItemType", item.ItemType);
            cmd.Parameters.AddWithValue("@IsActive", item.IsActive);

            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString() ?? "";
        }

        // 🔥 GET ALL
        public async Task<List<ItemMaster>> GetAllAsync()
        {
            var list = new List<ItemMaster>();

            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_GetAllItems", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ItemMaster
                {
                    ItemCode = reader["ItemCode"]?.ToString(),
                    ItemName = reader["ItemName"]?.ToString() ?? "",
                    CategoryCode = Convert.ToInt32(reader["CategoryCode"]),
                    CategoryName = reader["CategoryName"]?.ToString(),
                    WarrantyStartDate = Convert.ToDateTime(reader["WarrantyStartDate"]),
                    WarrantyEndDate = Convert.ToDateTime(reader["WarrantyEndDate"]),
                    ItemType = reader["ItemType"]?.ToString() ?? "",
                    IsActive = reader["IsActive"]?.ToString() ?? ""
                });
            }

            return list;
        }

        // 🔥 UPDATE
        public async Task UpdateAsync(ItemMaster item)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_UpdateItem", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", item.ItemCode);
            cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
            cmd.Parameters.AddWithValue("@CategoryCode", item.CategoryCode);
            cmd.Parameters.AddWithValue("@WarrantyStartDate", item.WarrantyStartDate);
            cmd.Parameters.AddWithValue("@WarrantyEndDate", item.WarrantyEndDate);
            cmd.Parameters.AddWithValue("@ItemType", item.ItemType);
            cmd.Parameters.AddWithValue("@IsActive", item.IsActive);

            await cmd.ExecuteNonQueryAsync();
        }

        // 🔥 DELETE
        public async Task DeleteAsync(string code)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_DeleteItem", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", code);

            await cmd.ExecuteNonQueryAsync();
        }

        // 🔥 GET CATEGORIES
        public async Task<List<Category>> GetCategoriesAsync()
        {
            var list = new List<Category>();

            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_GetCategories", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Category
                {
                    CategoryCode = Convert.ToInt32(reader["CategoryCode"]),
                    CategoryName = reader["CategoryName"].ToString()!
                });
            }

            return list;
        }
    }
}