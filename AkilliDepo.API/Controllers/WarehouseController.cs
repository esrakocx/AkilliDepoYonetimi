using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Warehouse;
using AkilliDepo.Managers.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseManager _warehouseManager;

        public WarehouseController(IWarehouseManager warehouseManager)
        {
            _warehouseManager = warehouseManager;
        }

        [HttpGet("by-company/{companyId}")]
        public async Task<IActionResult> GetByCompany(string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var data = await _warehouseManager.GetAllByCompanyAsync(companyId);
                return Ok(new { Success = true, Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateWarehouseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _warehouseManager.CreateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Depo basariyla olusturuldu." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateWarehouseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _warehouseManager.UpdateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Depo basariyla guncellendi." });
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
                await _warehouseManager.SoftDeleteAsync(dto.Id, dto.CompanyId);
                return Ok(new { Success = true, Message = "Depo basariyla silindi." });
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
