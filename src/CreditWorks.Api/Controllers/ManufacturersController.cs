using CreditWorks.Core.DTOs.Manufacturers;
using CreditWorks.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CreditWorks.Api.Controllers
{
    [ApiController]
    [Route("api/manufacturers")]
    public class ManufacturersController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public ManufacturersController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        // Get all manufacturers by name in ascending order
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ManufacturerResponse>>> GetAll(
            CancellationToken cancellationToken)
        {
            var manufacturers = await _dbContext.Manufacturers
                .AsNoTracking()
                .OrderBy(m => m.Name)
                .Select(m => new ManufacturerResponse
                {
                    Id = m.Id,
                    Name = m.Name
                })
                .ToListAsync(cancellationToken);

            return Ok(manufacturers);
        }
    }
}
