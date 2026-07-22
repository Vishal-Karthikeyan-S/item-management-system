using Microsoft.AspNetCore.Mvc;
using ItemApi.Models;
using ItemApi.Services;

namespace ItemApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly ItemService _service;

        public ItemController(ItemService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ItemMaster item)
        {
            var code = await _service.AddAsync(item);
            return Ok(new { ItemCode = code });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPut]
        public async Task<IActionResult> Update(ItemMaster item)
        {
            await _service.UpdateAsync(item);
            return Ok("Updated");
        }

        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(string code)
        {
            await _service.DeleteAsync(code);
            return Ok("Deleted");
        }

        [HttpGet("categories")]
        public async Task<IActionResult> Categories()
        {
            return Ok(await _service.GetCategoriesAsync());
        }
    }
}