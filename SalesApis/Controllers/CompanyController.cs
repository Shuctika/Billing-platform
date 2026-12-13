using Microsoft.AspNetCore.Mvc;

namespace SalesApis.Controllers
{
    [ApiController]
    [Route("api/companies")]
    public class CompanyController(ICompanyService services):ControllerBase
    {
        private readonly ICompanyService _services = services;
        [HttpPost]
        public async Task<ActionResult<CompanyResponseDto>> CreateCompany(
            [FromBody] CreateCompanyDto dto)
        {
            var company= await _services.CreateCompanyAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
        }
        [HttpGet]
        public async Task<ActionResult<List<CompanyResponseDto>>> GetAll()
        {
            var companies= await _services.GetAllAsync();
            return Ok(companies);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyResponseDto?>> GetById(string id)
        {
            var company= await _services.GetByIdAsync(id);
            if(company==null)
            {
                return NotFound();
            }
            return Ok(company);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
        string id,
        [FromBody] UpdateCompanyDto dto)
        {
            var result = await _services.UpdateAsync(id,dto);

            if (!result)
                return NotFound(new
                {
                    message = "Company not found."
                });

            return NoContent();
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<IActionResult> Deactivate(string id)
        {
            var result = await _services.DeactivateAsync(id);

            if (!result)
                return NotFound(new
                {
                    message = "Active company not found."
                });

            return NoContent();
        }
        [HttpGet("{companyId}/payment-settings")]
        public async Task<IActionResult> GetPaymentSettings(string companyId)
        {
            var settings = await _services.GetPaymentSettingsAsync(companyId);

            return Ok(settings);
        }

        [HttpPut("{companyId}/payment-settings")]
        public async Task<IActionResult> SavePaymentSettings(
    string companyId,
    [FromBody] SaveCompanyPaymentSettingsDto dto)
        {
            var settings = await _services
                .SavePaymentSettingsAsync(companyId, dto);

            return Ok(settings);
        }   
    }
}
