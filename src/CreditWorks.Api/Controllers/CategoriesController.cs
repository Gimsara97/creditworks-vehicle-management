using CreditWorks.Core.DTOs.Categories;
using CreditWorks.Core.Entities;
using CreditWorks.Core.Services;
using CreditWorks.Core.Validation;
using CreditWorks.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols;

namespace CreditWorks.Api.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CategoryConfigurationValidator _configurationValidator;
        private readonly CategoryValidator _categoryValidator;

        public CategoriesController(ApplicationDbContext dbContext, CategoryConfigurationValidator configurationValidator, CategoryValidator categoryValidator)
        {
            _dbContext = dbContext;
            _configurationValidator = configurationValidator;
            _categoryValidator = categoryValidator;
        }

        // get all categories by weight range, ordered by min weight
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAll(
            CancellationToken cancellationToken)
        {
            var categories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .OrderBy(c => c.MinWeightKg)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    MinWeightKg = c.MinWeightKg,
                    MaxWeightKg = c.MaxWeightKg,
                    IconKey = c.IconKey
                })
                .ToListAsync(cancellationToken);

            return Ok(categories);
        }
        // create a new category 
        [HttpPost]
        public async Task<ActionResult<CategoryResponse>> Create(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            var inputErrors = _categoryValidator.Validate(
                request.Name,
                request.MinWeightKg,
                request.MaxWeightKg,
                request.IconKey);

            if (inputErrors.Count > 0)
            {
                return BadRequest(new
                {
                    errors = inputErrors
                });
            }
            // Check if a category with the same name already exists (case-insensitive).
            var nameExists = await _dbContext.VehicleCategories
                .AnyAsync(
                    c => c.Name == request.Name.Trim(),
                    cancellationToken);

            if (nameExists)
            {
                return Conflict(new
                {
                    error = "A category with this name already exists."
                });
            }
            // Validate the proposed configuration with the new category added.
            var existingCategories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var newCategory = new VehicleCategory
            {
                Name = request.Name.Trim(),
                MinWeightKg = request.MinWeightKg,
                MaxWeightKg = request.MaxWeightKg,
                IconKey = request.IconKey.Trim()
            };
            // Create a proposed configuration that includes the new category.
            var proposedConfiguration = existingCategories
                .Append(newCategory)
                .ToList();
            // Validate the proposed configuration.
            var validationResult =
                _configurationValidator.Validate(proposedConfiguration);

            if (!validationResult.IsValid)
            {
                return BadRequest(new
                {
                    error = validationResult.ErrorMessage
                });
            }
            // Add the new category to the database.
            _dbContext.VehicleCategories.Add(newCategory);

            await _dbContext.SaveChangesAsync(cancellationToken);
            // Return the created category with a 201 Created response.
            return CreatedAtAction(
                nameof(GetById),
                new { id = newCategory.Id },
                MapCategoryResponse(newCategory));
        }
        // get a category by id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryResponse>> GetById( int id, CancellationToken cancellationToken)
        {
            var category = await _dbContext.VehicleCategories
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    c => c.Id == id,
                    cancellationToken);

            if (category is null)
            {
                return NotFound();
            }

            return Ok(MapCategoryResponse(category));
        }
        // update a category by id
        [HttpPut("{id:int}")]
        public async Task<ActionResult<CategoryResponse>> Update( int id, UpdateCategoryRequest request, CancellationToken cancellationToken)
        {
            var inputErrors = _categoryValidator.Validate(
                request.Name,
                request.MinWeightKg,
                request.MaxWeightKg,
                request.IconKey);

            if (inputErrors.Count > 0)
            {
                return BadRequest(new
                {
                    errors = inputErrors
                });
            }

            var category = await _dbContext.VehicleCategories
                .SingleOrDefaultAsync(
                    c => c.Id == id,
                    cancellationToken);

            if (category is null)
            {
                return NotFound();
            }

            var normalizedName = request.Name.Trim();
            // Check if a category with the same name already exists (case-insensitive), excluding the current category.
            var duplicateNameExists = await _dbContext.VehicleCategories
                .AnyAsync(
                    c => c.Id != id &&
                         c.Name == normalizedName,
                    cancellationToken);

            if (duplicateNameExists)
            {
                return Conflict(new
                {
                    error = "A category with this name already exists."
                });
            }
            // Validate the proposed configuration with the updated category.
            var categories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            // Create a proposed configuration that includes the updated category.
            var proposedConfiguration = categories
                .Select(c =>
                    c.Id == id
                        ? new VehicleCategory
                        {
                            Id = c.Id,
                            Name = normalizedName,
                            MinWeightKg = request.MinWeightKg,
                            MaxWeightKg = request.MaxWeightKg,
                            IconKey = request.IconKey.Trim()
                        }
                        : c)
                .ToList();
            // Validate the proposed configuration.
            var validationResult = _configurationValidator.Validate(proposedConfiguration);

            if (!validationResult.IsValid)
            {
                return BadRequest(new
                {
                    error = validationResult.ErrorMessage
                });
            }

            category.Name = normalizedName;
            category.MinWeightKg = request.MinWeightKg;
            category.MaxWeightKg = request.MaxWeightKg;
            category.IconKey = request.IconKey.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(MapCategoryResponse(category));
        }
        // delete a category by id
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete( int id, CancellationToken cancellationToken)
        {
            // get the category to delete
            var category = await _dbContext.VehicleCategories
                .SingleOrDefaultAsync(
                    c => c.Id == id,
                    cancellationToken);

            if (category is null)
            {
                return NotFound();
            }
            // Validate the proposed configuration without the category to be deleted.
            var categories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            
            var proposedConfiguration = categories
                .Where(c => c.Id != id)
                .ToList();

            var validationResult =
                _configurationValidator.Validate(proposedConfiguration);

            if (!validationResult.IsValid)
            {
                return Conflict(new
                {
                    error =
                        "The category cannot be deleted because it would leave an invalid category configuration.",
                    detail = validationResult.ErrorMessage
                });
            }

            _dbContext.VehicleCategories.Remove(category);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
        // update the entire category configuration
        [HttpPut("configuration")]
        public async Task<ActionResult<IEnumerable<CategoryResponse>>> UpdateConfiguration( IReadOnlyCollection<CategoryConfigurationItemRequest> request, CancellationToken cancellationToken)
        {
            if (request.Count == 0)
            {
                return BadRequest(new
                {
                    error = "At least one category is required."
                });
            }

            // Validate individual category input first.
            var inputErrors = request
                .SelectMany(item =>
                    _categoryValidator.Validate(
                        item.Name,
                        item.MinWeightKg,
                        item.MaxWeightKg,
                        item.IconKey))
                .Distinct()
                .ToList();

            if (inputErrors.Count > 0)
            {
                return BadRequest(new
                {
                    errors = inputErrors
                });
            }

            // Check for duplicate names in the request (case-insensitive).
            var duplicateNames = request
                .GroupBy(
                    item => item.Name.Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();

            if (duplicateNames.Count > 0)
            {
                return Conflict(new
                {
                    error = "Category names must be unique."
                });
            }

            // Get all duplicate ids in the request (if any) to ensure that the same category is not being updated more than once.
            var duplicateIds = request
                .Where(item => item.Id.HasValue)
                .GroupBy(item => item.Id!.Value)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();

            if (duplicateIds.Count > 0)
            {
                return BadRequest(new
                {
                    error = "The same category cannot appear more than once."
                });
            }
            // Map the request to a list of VehicleCategory objects for validation.
            var proposedCategories = request
                .Select(item => new VehicleCategory
                {
                    Id = item.Id ?? 0,
                    Name = item.Name.Trim(),
                    MinWeightKg = item.MinWeightKg,
                    MaxWeightKg = item.MaxWeightKg,
                    IconKey = item.IconKey.Trim()
                })
                .ToList();

            var configurationValidation =
                _configurationValidator.Validate(proposedCategories);

            if (!configurationValidation.IsValid)
            {
                return BadRequest(new
                {
                    error = configurationValidation.ErrorMessage
                });
            }

            var existingCategories = await _dbContext.VehicleCategories
                .ToListAsync(cancellationToken);

            var existingById = existingCategories
                .ToDictionary(category => category.Id);

            // Check if any of the requested existing IDs do not exist in the database.
            var requestedExistingIds = request
                .Where(item => item.Id.HasValue)
                .Select(item => item.Id!.Value)
                .ToHashSet();

            var unknownIds = requestedExistingIds
                .Where(id => !existingById.ContainsKey(id))
                .ToList();

            if (unknownIds.Count > 0)
            {
                return BadRequest(new
                {
                    error = "One or more category IDs do not exist."
                });
            }

            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                // Update existing categories.
                foreach (var item in request.Where(item => item.Id.HasValue))
                {
                    var category = existingById[item.Id!.Value];

                    category.Name = item.Name.Trim();
                    category.MinWeightKg = item.MinWeightKg;
                    category.MaxWeightKg = item.MaxWeightKg;
                    category.IconKey = item.IconKey.Trim();
                }

                // Add new categories.
                foreach (var item in request.Where(item => !item.Id.HasValue))
                {
                    _dbContext.VehicleCategories.Add(
                        new VehicleCategory
                        {
                            Name = item.Name.Trim(),
                            MinWeightKg = item.MinWeightKg,
                            MaxWeightKg = item.MaxWeightKg,
                            IconKey = item.IconKey.Trim()
                        });
                }

                // Delete categories omitted from the new configuration.
                var categoriesToDelete = existingCategories
                    .Where(category =>
                        !requestedExistingIds.Contains(category.Id))
                    .ToList();

                _dbContext.VehicleCategories.RemoveRange(categoriesToDelete);

                await _dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }

            var updatedCategories = await _dbContext.VehicleCategories
                .AsNoTracking()
                .OrderBy(category => category.MinWeightKg)
                .ToListAsync(cancellationToken);

            return Ok(
                updatedCategories.Select(MapCategoryResponse));
        }

        // Helper method to map VehicleCategory to CategoryResponse
        private static CategoryResponse MapCategoryResponse( VehicleCategory category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                MinWeightKg = category.MinWeightKg,
                MaxWeightKg = category.MaxWeightKg,
                IconKey = category.IconKey
            };
        }
    }
}
