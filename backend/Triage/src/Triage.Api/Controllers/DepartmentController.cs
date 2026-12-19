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
    /// Manages departments.
    /// </summary>
    [ApiController]
    [Route(ConstantValues.ControllerRoute)]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly IValidator<DepartmentRequest> _departmentValidator;
        private readonly ILogger<DepartmentController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentController"/> class.
        /// </summary>
        /// <param name="departmentService">The department business service.</param>
        /// <param name="departmentValidator">Validator for department requests.</param>
        /// <param name="logger">The logger.</param>
        /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
        public DepartmentController(
            IDepartmentService departmentService,
            IValidator<DepartmentRequest> departmentValidator,
            ILogger<DepartmentController> logger)
        {
            this._departmentService = departmentService ?? throw new ArgumentNullException(nameof(departmentService));
            this._departmentValidator = departmentValidator ?? throw new ArgumentNullException(nameof(departmentValidator));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets all departments.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The list of departments.</returns>
        [HttpGet]
        [Authorize]
        [SwaggerOperation(ConstantValues.GetDepartments)]
        [SwaggerResponse(statusCode: 200, type: typeof(List<DepartmentResponse>), description: "Departments retrieved successfully.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> GetDepartments(CancellationToken cancellationToken)
        {
            try
            {
                var departments = await this._departmentService.GetDepartmentsAsync(cancellationToken);
                return Ok(departments);
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to retrieve departments was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while retrieving departments.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.DepartmentRetrieveError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.DepartmentRetrieveError));
            }
        }

        /// <summary>
        /// Creates a department.
        /// </summary>
        /// <param name="request">The department details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The created department, or an error response.</returns>
        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        [SwaggerOperation(ConstantValues.AddDepartment)]
        [SwaggerResponse(statusCode: 201, type: typeof(DepartmentResponse), description: "Department created successfully.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed.")]
        [SwaggerResponse(statusCode: 409, type: typeof(ApiResponse), description: "Department code already exists.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._departmentValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var created = await this._departmentService.AddDepartmentAsync(new CreateDepartmentModel
                {
                    DepartmentCode = request.DepartmentCode,
                    DepartmentName = request.DepartmentName
                }, cancellationToken);

                if (created is null)
                {
                    return Conflict(ApiResponse.Fail(
                        string.Format(ConstantValues.DepartmentCodeExists, request.DepartmentCode.Trim().ToUpperInvariant())));
                }

                return StatusCode(StatusCodes.Status201Created, created);
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to add department was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while adding department.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.DepartmentAddError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.DepartmentAddError));
            }
        }

        /// <summary>
        /// Updates a department.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="request">The updated department details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The updated department, or an error response.</returns>
        [HttpPut(ConstantValues.IdRoute)]
        [Authorize(Roles = UserRoles.Admin)]
        [SwaggerOperation(ConstantValues.UpdateDepartment)]
        [SwaggerResponse(statusCode: 200, type: typeof(DepartmentResponse), description: "Department updated successfully.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed.")]
        [SwaggerResponse(statusCode: 404, type: typeof(ApiResponse), description: "Department not found.")]
        [SwaggerResponse(statusCode: 409, type: typeof(ApiResponse), description: "Department code already exists.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._departmentValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var result = await this._departmentService.UpdateDepartmentAsync(id, new CreateDepartmentModel
                {
                    DepartmentCode = request.DepartmentCode,
                    DepartmentName = request.DepartmentName
                }, cancellationToken);

                return result.Status switch
                {
                    UpdateDepartmentStatus.NotFound => NotFound(ApiResponse.Fail(
                        string.Format(ConstantValues.DepartmentNotFound, id))),
                    UpdateDepartmentStatus.DuplicateCode => Conflict(ApiResponse.Fail(
                        string.Format(ConstantValues.DepartmentCodeExists, request.DepartmentCode.Trim().ToUpperInvariant()))),
                    _ => Ok(result.Department)
                };
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to update department {DepartmentId} was canceled.", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while updating department {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "An error occurred while updating department {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.DepartmentUpdateError));
            }
        }

        /// <summary>
        /// Deletes a department.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>No content on success, or an error response.</returns>
        [HttpDelete(ConstantValues.IdRoute)]
        [Authorize(Roles = UserRoles.Admin)]
        [SwaggerOperation(ConstantValues.DeleteDepartment)]
        [SwaggerResponse(statusCode: 204, description: "Department deleted successfully.")]
        [SwaggerResponse(statusCode: 404, type: typeof(ApiResponse), description: "Department not found.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> DeleteDepartment(int id, CancellationToken cancellationToken)
        {
            try
            {
                var status = await this._departmentService.DeleteDepartmentAsync(id, cancellationToken);

                return status switch
                {
                    DeleteDepartmentStatus.NotFound => NotFound(ApiResponse.Fail(
                        string.Format(ConstantValues.DepartmentNotFound, id))),
                    DeleteDepartmentStatus.InUse => Conflict(ApiResponse.Fail(
                        string.Format(ConstantValues.DepartmentInUse, id))),
                    _ => NoContent()
                };
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Request to delete department {DepartmentId} was canceled.", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access while deleting department {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "An error occurred while deleting department {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.DepartmentDeleteError));
            }
        }
    }
}
