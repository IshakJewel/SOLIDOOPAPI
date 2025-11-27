using Microsoft.AspNetCore.Mvc;
using SOLIDOOPAPI.Entities;
using SOLIDOOPAPI.Service;

namespace SOLIDOOPAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Post(Product model)
            => Ok(await _service.AddAsync(model));

        [HttpPut]
        public async Task<IActionResult> Put(Product model)
            => Ok(await _service.UpdateAsync(model));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteAsync(id));
    }

}
