using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Shelf;
using AkilliDepo.Managers.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShelfController : ControllerBase
    {
        private readonly IShelfManager _shelfManager;

        public ShelfController(IShelfManager shelfManager)
        {
            _shelfManager = shelfManager;
        }

        [HttpGet("by-company/{companyId}")]
        public async Task<IActionResult> GetByCompany(string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var data = await _shelfManager.GetAllByCompanyAsync(companyId);
                return Ok(new { Success = true, Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("by-warehouse/{warehouseId}")]
        public async Task<IActionResult> GetByWarehouse(int warehouseId, [FromQuery] string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var data = await _shelfManager.GetByWarehouseAsync(warehouseId, companyId);
                return Ok(new { Success = true, Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateShelfDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _shelfManager.CreateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Raf basariyla olusturuldu." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateShelfDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _shelfManager.UpdateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Raf basariyla guncellendi." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                await _shelfManager.SoftDeleteAsync(dto.Id, dto.CompanyId);
                return Ok(new { Success = true, Message = "Raf basariyla silindi." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
