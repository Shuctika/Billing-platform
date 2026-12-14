using Microsoft.AspNetCore.Mvc;

namespace SalesApis.Controllers
{
    [ApiController]
    [Route("api/companies/{companyId}/customers")]
    public class CustomerController(
        ICustomerService service
    ) : ControllerBase
    {
        private readonly ICustomerService _service = service;

        // CREATE CUSTOMER
        [HttpPost]
        public async Task<ActionResult<CustomerResponseDto>> Create(
            string companyId,
            [FromBody] CreateCustomerDto dto)
        {
            var customer = await _service.CreateAsync(
                companyId,
                dto
            );

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    companyId,
                    customerId = customer.Id
                },
                customer
            );
        }

        // GET ALL CUSTOMERS
        [HttpGet]
        public async Task<ActionResult<List<CustomerResponseDto>>> GetAll(
            string companyId)
        {
            var customers = await _service
                .GetAllAsync(companyId);

            return Ok(customers);
        }

        // GET CUSTOMER BY ID
        [HttpGet("{customerId}")]
        public async Task<ActionResult<CustomerResponseDto>> GetById(
            string companyId,
            string customerId)
        {
            var customer = await _service.GetByIdAsync(
                companyId,
                customerId
            );

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }


        [HttpPut("{customerId}")]
        public async Task<IActionResult> Update(
            string companyId,
            string customerId,
            [FromBody] UpdateCustomerDto dto)
        {
            var result = await _service.UpdateAsync(
                companyId,
                customerId,
                dto
            );

            if (!result)
                return NotFound(new
                {
                    message = "Customer not found."
                });

            return NoContent();
        }

        [HttpPatch("{customerId}/deactivate")]
        public async Task<IActionResult> Deactivate(
            string companyId,
            string customerId)
        {
            var result = await _service.DeactivateAsync(
                companyId,
                customerId
            );

            if (!result)
                return NotFound(new
                {
                    message = "Active customer not found."
                });

            return NoContent();
        }
    }
}