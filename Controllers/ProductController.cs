using Microsoft.AspNetCore.Mvc;
using MyWebAPI.Models;
using MyWebAPI.Services;

namespace MyWebAPI.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service=service;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()=>Ok(await _service.GetAllAsync());


        [HttpGet("id")]
        public async Task<IActionResult> GetById(int id)
    {
        var p=await _service.GetByIdAsync(id);
        if(p==null) return NotFound();
        return Ok(p);
    }


    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    =>Ok(await _service.AddAsync(product));

    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product){

        product.Id=id;
        var updated=await _service.UpdateAsync(product);
        if(updated==null) return NotFound();
        return Ok(updated);

    }

    

    [HttpDelete("{id}")]
    public async  Task<IActionResult> Delete(int id)
        {
            var deleted=await _service.DeleteAsync(id);
            if(!deleted) return NotFound();
            return Ok();
        }



    }
}