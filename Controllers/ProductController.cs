using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestorantApi.DTOs.ProductDtos;
using RestorantApi.Response;
using RestorantApi.Services.Interfaces;

namespace RestorantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Product
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var product = await _productService.GetAllAsync();
                return Ok(ApiResponseExtions.Succsess(product, "Menu Not found"));
            }
            catch (System.Exception)
            {

                return StatusCode(500, ApiResponseExtions.Fail("server errror occurde"));
            }
        }

        // GET: api/Product/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var product = await _productService.GetByIdAsync(id);
                if (product == null) return NotFound(ApiResponseExtions.Fail("Product not found"));
                return Ok(ApiResponseExtions.Succsess(product, "Product succsesfail"));
            }
            catch (System.Exception)
            {

                return StatusCode(500, ApiResponseExtions.Fail("server error occurde"));
            }
        }

        // POST: api/Product
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtions.Fail("Invalide date"));
                var product = await _productService.CreateAsync(dto);
                return Ok(ApiResponseExtions.Succsess(product, "create succsesfail"));
            }
            catch (System.Exception)
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error occurde"));
            }
        }

        // PUT: api/Product/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtions.Fail("Invalide date"));
                var UpdateProduct = await _productService.UpdateAsync(id, dto);
                if (UpdateProduct == null) return NotFound(ApiResponseExtions.Fail("Product not found"));
                return Ok(ApiResponseExtions.Succsess(UpdateProduct, "Product succsesfail"));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error occurde"));
            }
        }

        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var succsess = await _productService.DeleteAsync(id);
                if (!succsess)
                    return NotFound(ApiResponseExtions.Fail("Product not found"));
                return Ok(ApiResponseExtions.Succsess(succsess, "Delet product"));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error occurde"));
            }
        }
    }
}