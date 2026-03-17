using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestorantApi.DTOs.MenuDtos;
using RestorantApi.Response;
using RestorantApi.Services.Interfaces;

namespace RestorantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        // GET: api/Menu
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var menu = await _menuService.GetAllAsync();
                return Ok(ApiResponseExtions.Succsess(menu));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("Error server occurde"));
            }
        }

        // GET: api/Menu/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var menu = await _menuService.GetByIdAsync(id);
                if (menu == null) return NotFound(ApiResponseExtions.Fail("menu not found"));
                return Ok(ApiResponseExtions.Succsess(menu));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error occurde"));
            }
        }

        // POST: api/Menu
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] MenuCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtions.Fail("Invalide date"));
                var menu = await _menuService.CreateAsync(dto);
                return Ok(ApiResponseExtions.Succsess(menu, "crate sucssesfail"));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("server error occurde"));
            }
        }

        // PUT: api/Menu/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] MenuUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtions.Fail("Invalide date"));
                var UpdateMenu = await _menuService.UpdateAsync(id, dto);
                if (UpdateMenu == null) return NotFound(ApiResponseExtions.Fail("Menu not found"));
                return Ok(ApiResponseExtions.Succsess(UpdateMenu, "Menu Update succsessfail"));
            }
            catch (System.Exception)
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error occurde"));
            }
        }

        // DELETE: api/Menu/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var succsess = await _menuService.DeleteAsync(id);
                if (!succsess)
                    return NotFound(ApiResponseExtions.Fail("Menu not found"));
                return Ok(ApiResponseExtions.Succsess(null, "Menu delete succsessfail"));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error Occurde"));
            }
        }
    }
}