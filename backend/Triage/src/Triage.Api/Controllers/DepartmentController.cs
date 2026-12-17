using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Triage.Api.Common;
using Triage.Api.Models;
using Triage.Business.Interface;
using Triage.Business.Models;
using Triage.Domain.Constants;
namespace Triage.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(IDepartmentService departmentService, ILogger<DepartmentController> logger)
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<DepartmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDepartments(CancellationToken cancellationToken)
        {
            try
            {
                var departments = await _departmentService.GetDepartmentsAsync(cancellationToken);
                return Ok(departments);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Request to retrieve departments was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving departments.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving departments."
                });
            }
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        [ProducesResponseType(typeof(DepartmentResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                return BadRequest(new ApiResponse { Success = false, Message = errors });
            }

            try
            {
                var created = await _departmentService.AddDepartmentAsync(new CreateDepartmentModel
                {
                    DepartmentCode = request.DepartmentCode,
                    DepartmentName = request.DepartmentName
                }, cancellationToken);

                if (created is null)
                {
                    return Conflict(new ApiResponse
                    {
                        Success = false,
                        Message = $"Department with code '{request.DepartmentCode.Trim().ToUpperInvariant()}' already exists."
                    });
                }

                return StatusCode(StatusCodes.Status201Created, created);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Request to add department was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the department.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while adding the department."
                });
            }
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = UserRoles.Admin)]
        [ProducesResponseType(typeof(DepartmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                return BadRequest(new ApiResponse { Success = false, Message = errors });
            }

            try
            {
                var result = await _departmentService.UpdateDepartmentAsync(id, new CreateDepartmentModel
                {
                    DepartmentCode = request.DepartmentCode,
                    DepartmentName = request.DepartmentName
                }, cancellationToken);

                return result.Status switch
                {
                    UpdateDepartmentStatus.NotFound => NotFound(new ApiResponse
                    {
                        Success = false,
                        Message = $"Department with id {id} was not found."
                    }),
                    UpdateDepartmentStatus.DuplicateCode => Conflict(new ApiResponse
                    {
                        Success = false,
                        Message = $"Department with code '{request.DepartmentCode.Trim().ToUpperInvariant()}' already exists."
                    }),
                    _ => Ok(result.Department)
                };
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Request to update department was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating department {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while updating the department."
                });
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = UserRoles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDepartment(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _departmentService.DeleteDepartmentAsync(id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(new ApiResponse
                    {
                        Success = false,
                        Message = $"Department with id {id} was not found."
                    });
                }

                return NoContent();
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Request to delete department was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting department {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the department."
                });
            }
        }
    }
}