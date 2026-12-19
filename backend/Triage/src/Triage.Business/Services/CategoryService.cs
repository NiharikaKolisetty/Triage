using Triage.Business.Interface;
using Triage.Business.Models;
using Triage.Domain.Models;
using Triage.Repository.Interface;

namespace Triage.Business.Services
{
    /// <summary>
    /// Implements the business rules for categories.
    /// Contains the business rules only; it returns results and statuses, never HTTP responses.
    /// </summary>
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IDepartmentRepository _departmentRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryService"/> class.
        /// </summary>
        /// <param name="categoryRepository">The repository used to read and save categories.</param>
        /// <param name="departmentRepository">The repository used to check that departments exist.</param>
        /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
        public CategoryService(
            ICategoryRepository categoryRepository,
            IDepartmentRepository departmentRepository)
        {
            this._categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            this._departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
        }

        /// <summary>
        /// Gets all categories ordered by name.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The list of categories. The list is empty when none exist.</returns>
        public async Task<List<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken)
        {
            var categories = await this._categoryRepository.GetAllAsync(cancellationToken);
            return categories.Select(ToResponse).ToList();
        }

        /// <summary>
        /// Creates a category. The department must exist and the code must not already be used.
        /// The code is trimmed and stored in upper case; the name is trimmed.
        /// </summary>
        /// <param name="model">The category details.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// An <see cref="AddCategoryResult"/> with <see cref="AddCategoryStatus.Created"/> and the new category,
        /// <see cref="AddCategoryStatus.DepartmentNotFound"/> when the department does not exist,
        /// or <see cref="AddCategoryStatus.DuplicateCode"/> when the code is already used.
        /// </returns>
        public async Task<AddCategoryResult> AddCategoryAsync(CreateCategoryModel model, CancellationToken cancellationToken)
        {
            if (!await this._departmentRepository.ExistsByIdAsync(model.DepartmentId, cancellationToken))
            {
                return new AddCategoryResult(AddCategoryStatus.DepartmentNotFound);
            }

            var code = model.CategoryCode.Trim().ToUpperInvariant();

            if (await this._categoryRepository.ExistsByCodeAsync(code, null, cancellationToken))
            {
                return new AddCategoryResult(AddCategoryStatus.DuplicateCode);
            }

            var category = new Category
            {
                CategoryCode = code,
                CategoryName = model.CategoryName.Trim(),
                DepartmentId = model.DepartmentId,
                DateCreated = DateTime.UtcNow
            };

            var created = await this._categoryRepository.AddAsync(category, cancellationToken);
            return new AddCategoryResult(AddCategoryStatus.Created, ToResponse(created));
        }

        /// <summary>
        /// Updates a category. The category and the department must exist, and the code must not be used
        /// by another category. The category may be moved to a different department.
        /// </summary>
        /// <param name="id">The identifier of the category to update.</param>
        /// <param name="model">The new category details.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// An <see cref="UpdateCategoryResult"/> with <see cref="UpdateCategoryStatus.Updated"/> and the updated category,
        /// <see cref="UpdateCategoryStatus.NotFound"/> when the category does not exist,
        /// <see cref="UpdateCategoryStatus.DepartmentNotFound"/> when the department does not exist,
        /// or <see cref="UpdateCategoryStatus.DuplicateCode"/> when another category uses the code.
        /// </returns>
        public async Task<UpdateCategoryResult> UpdateCategoryAsync(int id, CreateCategoryModel model, CancellationToken cancellationToken)
        {
            var category = await this._categoryRepository.GetByIdAsync(id, cancellationToken);
            if (category is null)
            {
                return new UpdateCategoryResult(UpdateCategoryStatus.NotFound);
            }

            if (!await this._departmentRepository.ExistsByIdAsync(model.DepartmentId, cancellationToken))
            {
                return new UpdateCategoryResult(UpdateCategoryStatus.DepartmentNotFound);
            }

            var code = model.CategoryCode.Trim().ToUpperInvariant();

            // Pass id so the category doesn't conflict with itself.
            if (await this._categoryRepository.ExistsByCodeAsync(code, id, cancellationToken))
            {
                return new UpdateCategoryResult(UpdateCategoryStatus.DuplicateCode);
            }

            category.CategoryCode = code;
            category.CategoryName = model.CategoryName.Trim();
            category.DepartmentId = model.DepartmentId;

            var updated = await this._categoryRepository.UpdateAsync(category, cancellationToken);
            return new UpdateCategoryResult(UpdateCategoryStatus.Updated, ToResponse(updated));
        }

        /// <summary>
        /// Deletes a category.
        /// </summary>
        /// <param name="id">The identifier of the category to delete.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns><c>true</c> when the category was deleted; <c>false</c> when it does not exist.</returns>
        public async Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken)
        {
            var category = await this._categoryRepository.GetByIdAsync(id, cancellationToken);
            if (category is null)
            {
                return false;
            }

            return await this._categoryRepository.DeleteAsync(category, cancellationToken);
        }

        /// <summary>
        /// Maps a category entity to its response model.
        /// </summary>
        /// <param name="category">The category entity.</param>
        /// <returns>The response model.</returns>
        private static CategoryResponse ToResponse(Category category) => new()
        {
            Id = category.Id,
            CategoryCode = category.CategoryCode,
            CategoryName = category.CategoryName,
            DepartmentId = category.DepartmentId
        };
    }
}