using CreditWorks.Core.DTOs.Categories;
using CreditWorks.Core.DTOs.Manufacturers;
using CreditWorks.Core.DTOs.Vehicles;
using CreditWorks.Core.Entities;
using CreditWorks.Core.Services;
using CreditWorks.Core.Validation;
using CreditWorks.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CreditWorks.Api.Controllers
{
    [ApiController]
    [Route("api/vehicles")]
    public class VehiclesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CategoryResolver _categoryResolver;
        private readonly VehicleValidator _vehicleValidator;

        public VehiclesController(ApplicationDbContext dbContext, CategoryResolver categoryResolver, VehicleValidator vehicleValidator)
        {
            _dbContext = dbContext;
            _categoryResolver = categoryResolver;
            _vehicleValidator = vehicleValidator;
        }
        // Create a new vehicle
        [HttpPost]
        public async Task<ActionResult<VehicleResponse>> Create(CreateVehicleRequest request, CancellationToken cancellationToken)
        {
            var validationErrors = _vehicleValidator.Validate(request, DateTime.Now.Year);

            if (validationErrors.Count > 0)
            {
                return BadRequest(new { errors = validationErrors });
            }
            // Check if the manufacturer exists
            var manufacturer = await _dbContext.Manufacturers
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.Id == request.ManufacturerId, cancellationToken);

            if (manufacturer is null)
            {
                return BadRequest(new { errors = new[] { "The selected manufacturer does not exist." } });
            }
            // Retrieve all vehicle categories from the database
            var categories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .OrderBy(c => c.MinWeightKg)
                .ToListAsync(cancellationToken);

            VehicleCategory category;
            try
            {
                category = _categoryResolver.Resolve(request.WeightKg, categories);
            }
            catch (InvalidOperationException)
            {
                return Problem(
                    title: "Invalid category configuration",
                    detail: "The vehicle weight could not be mapped to a category.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
            // Create a new vehicle entity 
            var vehicle = new Vehicle
            {
                OwnerName = request.OwnerName.Trim(),
                ManufacturerId = request.ManufacturerId,
                YearOfManufacture = request.YearOfManufacture,
                WeightKg = request.WeightKg,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.Vehicles.Add(vehicle);
            await _dbContext.SaveChangesAsync(cancellationToken);
            // Map the created vehicle to a response DTO
            var response = MapVehicleResponse(vehicle, manufacturer, category);

            return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, response);
        }

        // Get a vehicle by its ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<VehicleResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            // Retrieve the vehicle along with its manufacturer from the database
            var vehicle = await _dbContext.Vehicles
                .AsNoTracking()
                .Include(v => v.Manufacturer)
                .SingleOrDefaultAsync(
                    v => v.Id == id,
                    cancellationToken);

            if (vehicle is null)
            {
                return NotFound();
            }

            var categories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .OrderBy(c => c.MinWeightKg)
                .ToListAsync(cancellationToken);
            // get the category for the vehicle based on its weight
            var category = _categoryResolver.Resolve(
                vehicle.WeightKg,
                categories);

            return Ok(MapVehicleResponse(
                vehicle,
                vehicle.Manufacturer,
                category));
        }

        // Get all vehicles with sorting by owner name, manufacturer, year of manufacture, or weight
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleResponse>>> GetAll( [FromQuery] string sortBy = "ownerName", [FromQuery] string sortDirection = "asc", CancellationToken cancellationToken = default)
        {
            // Retrieve all vehicles along with their manufacturers from the database
            var query = _dbContext.Vehicles
                .AsNoTracking()
                .Include(v => v.Manufacturer)
                .AsQueryable();
            // Determine the sorting direction based on the query parameter
            var isDescending = string.Equals(
                sortDirection,
                "desc",
                StringComparison.OrdinalIgnoreCase);
            // Apply sorting based on the specified sortBy parameter and the determined sorting direction
            query = sortBy.ToLowerInvariant() switch
            {
                "ownername" => isDescending 
                    ? query.OrderByDescending(v => v.OwnerName)
                    : query.OrderBy(v => v.OwnerName),

                "manufacturer" => isDescending
                    ? query.OrderByDescending(v => v.Manufacturer.Name)
                    : query.OrderBy(v => v.Manufacturer.Name),

                "year" => isDescending
                    ? query.OrderByDescending(v => v.YearOfManufacture)
                    : query.OrderBy(v => v.YearOfManufacture),

                "weight" => isDescending
                    ? query.OrderByDescending(v => v.WeightKg)
                    : query.OrderBy(v => v.WeightKg),

                _ => query.OrderBy(v => v.OwnerName)
            };

            // Execute the query and retrieve the list of vehicles
            var vehicles = await query.ToListAsync(cancellationToken);

            var categories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .OrderBy(c => c.MinWeightKg)
                .ToListAsync(cancellationToken);

            var responses = vehicles.Select(vehicle =>
            {
                var category = _categoryResolver.Resolve(
                    vehicle.WeightKg,
                    categories);

                return MapVehicleResponse(
                    vehicle,
                    vehicle.Manufacturer,
                    category);
            });

            return Ok(responses);
        }

        // Helper method to map Vehicle, Manufacturer, and VehicleCategory entities to a VehicleResponse DTO
        private static VehicleResponse MapVehicleResponse(Vehicle vehicle, Manufacturer manufacturer, VehicleCategory category)
        {
            return new VehicleResponse
            {
                Id = vehicle.Id,
                OwnerName = vehicle.OwnerName,
                YearOfManufacture = vehicle.YearOfManufacture,
                WeightKg = vehicle.WeightKg,

                Manufacturer = new ManufacturerResponse
                {
                    Id = manufacturer.Id,
                    Name = manufacturer.Name
                },

                Category = new CategoryResponse
                {
                    Id = category.Id,
                    Name = category.Name,
                    MinWeightKg = category.MinWeightKg,
                    MaxWeightKg = category.MaxWeightKg,
                    IconKey = category.IconKey
                }
            };
        }
    }
}