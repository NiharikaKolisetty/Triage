using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Triage.Api.Common;
using Triage.Api.Models;
using Triage.Business.Interface;
using Triage.Business.Models;
using Triage.Domain.Constants;

namespace Triage.Api.Controllers
{
    /// <summary>
    /// Manages categories.
    /// </summary>
    [ApiController]
    [Route(ConstantValues.ControllerRoute)]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IValidator<CategoryRequest> _categoryValidator;
        private readonly ILogger<CategoryController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryController"/> class.
        /// </summary>
        /// <param name="categoryService">The category business service.</param>
        /// <param name="categoryValidator">Validator for category requests.</param>
        /// <param name="logger">The logger.</param>
        /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
        public CategoryController(
            ICategoryService categoryService,
            IValidator<CategoryRequest> categoryValidator,
            ILogger<CategoryController> logger)
        {
            this._categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
            this._categoryValidator = categoryValidator ?? throw new ArgumentNullException(nameof(categoryValidator));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets all categories.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The list of categories.</returns>
        [HttpGet]
        [Authorize]
        [SwaggerOperation(ConstantValues.GetCategories)]
        [SwaggerResponse(statusCode: 200, type: typeof(List<CategoryResponse>), description: "Categories retrieved successfully.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
        {
            try
            {
                var categories = await this._categoryService.GetCategoriesAsync(cancellationToken);
                return Ok(categories);
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to retrieve categories was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while retrieving categories.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.CategoryRetrieveError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.CategoryRetrieveError));
            }
        }

        /// <summary>
        /// Creates a category.
        /// </summary>
        /// <param name="request">The category details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The created category, or an error response.</returns>
        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        [SwaggerOperation(ConstantValues.AddCategory)]
        [SwaggerResponse(statusCode: 201, type: typeof(CategoryResponse), description: "Category created successfully.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed, or the department does not exist.")]
        [SwaggerResponse(statusCode: 409, type: typeof(ApiResponse), description: "Category code already exists.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> AddCategory([FromBody] CategoryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._categoryValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var result = await this._categoryService.AddCategoryAsync(new CreateCategoryModel
                {
                    CategoryCode = request.CategoryCode,
                    CategoryName = request.CategoryName,
                    DepartmentId = request.DepartmentId
                }, cancellationToken);

                return result.Status switch
                {
                    AddCategoryStatus.DepartmentNotFound => BadRequest(ApiResponse.Fail(
                        string.Format(ConstantValues.CategoryDepartmentNotFound, request.DepartmentId))),
                    AddCategoryStatus.DuplicateCode => Conflict(ApiResponse.Fail(
                        string.Format(ConstantValues.CategoryCodeExists, request.CategoryCode.Trim().ToUpperInvariant()))),
                    _ => StatusCode(StatusCodes.Status201Created, result.Category)
                };
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to add category was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while adding category.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.CategoryAddError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.CategoryAddError));
            }
        }

        /// <summary>
        /// Updates a category.
        /// </summary>
        /// <param name="id">The category identifier.</param>
        /// <param name="request">The updated category details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The updated category, or an error response.</returns>
        [HttpPut(ConstantValues.IdRoute)]
        [Authorize(Roles = UserRoles.Admin)]
        [SwaggerOperation(ConstantValues.UpdateCategory)]
        [SwaggerResponse(statusCode: 200, type: typeof(CategoryResponse), description: "Category updated successfully.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed, or the department does not exist.")]
        [SwaggerResponse(statusCode: 404, type: typeof(ApiResponse), description: "Category not found.")]
        [SwaggerResponse(statusCode: 409, type: typeof(ApiResponse), description: "Category code already exists.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._categoryValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var result = await this._categoryService.UpdateCategoryAsync(id, new CreateCategoryModel
                {
                    CategoryCode = request.CategoryCode,
                    CategoryName = request.CategoryName,
                    DepartmentId = request.DepartmentId
                }, cancellationToken);

                return result.Status switch
                {
                    UpdateCategoryStatus.NotFound => NotFound(ApiResponse.Fail(
                        string.Format(ConstantValues.CategoryNotFound, id))),
                    UpdateCategoryStatus.DepartmentNotFound => BadRequest(ApiResponse.Fail(
                        string.Format(ConstantValues.CategoryDepartmentNotFound, request.DepartmentId))),
                    UpdateCategoryStatus.DuplicateCode => Conflict(ApiResponse.Fail(
                        string.Format(ConstantValues.CategoryCodeExists, request.CategoryCode.Trim().ToUpperInvariant()))),
                    _ => Ok(result.Category)
                };
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to update category {CategoryId} was canceled.", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while updating category {CategoryId}.", id);
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "An error occurred while updating category {CategoryId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.CategoryUpdateError));
            }
        }

        /// <summary>
        /// Deletes a category.
        /// </summary>
        /// <param name="id">The category identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>No content on success, or an error response.</returns>
        [HttpDelete(ConstantValues.IdRoute)]
        [Authorize(Roles = UserRoles.Admin)]
        [SwaggerOperation(ConstantValues.DeleteCategory)]
        [SwaggerResponse(statusCode: 204, description: "Category deleted successfully.")]
        [SwaggerResponse(statusCode: 404, type: typeof(ApiResponse), description: "Category not found.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await this._categoryService.DeleteCategoryAsync(id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(ApiResponse.Fail(string.Format(ConstantValues.CategoryNotFound, id)));
                }

                return NoContent();
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to delete category {CategoryId} was canceled.", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while deleting category {CategoryId}.", id);
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "An error occurred while deleting category {CategoryId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.CategoryDeleteError));
            }
        }
    }
}
