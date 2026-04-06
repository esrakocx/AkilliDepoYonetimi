using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Product;
using AkilliDepo.Managers.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductManager _productManager;

        public ProductController(IProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var product = await _productManager.GetByIdAsync(id, companyId);
                if (product == null) return NotFound(new { Success = false, Message = "Urun bulunamadi." });
                if (product.CompanyId != companyId) return Forbid();

                return Ok(new { Success = true, Data = product });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetPaginated([FromQuery] PaginatedRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _productManager.GetPaginatedAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats([FromQuery] string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var stats = await _productManager.GetDashboardStatsAsync(companyId);
                return Ok(new { Success = true, Data = stats });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _productManager.CreateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Urun basariyla olusturuldu." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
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

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                var result = await _productManager.UpdateAsync(dto);
                return Ok(new { Success = true, Data = result, Message = "Urun basariyla guncellendi." });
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

        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                return BadRequest(new { Success = false, Message = "CompanyId zorunludur." });

            try
            {
                await _productManager.SoftDeleteAsync(dto.Id, dto.CompanyId);
                return Ok(new { Success = true, Message = "Urun basariyla silindi." });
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
