using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.StockMovement;
using AkilliDepo.Managers.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockMovementController : ControllerBase
    {
        private readonly IStockMovementManager _movementManager;

        public StockMovementController(IStockMovementManager movementManager)
        {
            _movementManager = movementManager;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetPaginated([FromQuery] PaginatedRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _movementManager.GetPaginatedAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateStockMovementDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _movementManager.CreateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Stok hareketi basariyla kaydedildi." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
