namespace Triage.Api.Common
{
    /// <summary>
    /// Central place for route templates, Swagger summaries, validation patterns and API messages.
    /// </summary>
    public static class ConstantValues
    {
        #region Routes

        /// <summary>Base route used by every controller.</summary>
        public const string ControllerRoute = "api/[controller]";

        /// <summary>Route segment for an integer identifier.</summary>
        public const string IdRoute = "{id:int}";

        /// <summary>Route segment for registration.</summary>
        public const string RegisterRoute = "register";

        /// <summary>Route segment for login.</summary>
        public const string LoginRoute = "login";

        /// <summary>Route segment for forgot password.</summary>
        public const string ForgotPasswordRoute = "forgot-password";

        /// <summary>Route segment for reset password.</summary>
        public const string ResetPasswordRoute = "reset-password";

        #endregion

        #region Swagger operation summaries

        public const string Register = "Registers a new user account.";
        public const string Login = "Authenticates a user and returns the login response.";
        public const string ForgotPassword = "Sends a password reset token to the registered email address.";
        public const string ResetPassword = "Resets the password using a valid reset token.";

        public const string GetDepartments = "Gets all departments.";
        public const string AddDepartment = "Creates a new department.";
        public const string UpdateDepartment = "Updates an existing department.";
        public const string DeleteDepartment = "Deletes a department.";

        public const string GetCategories = "Gets all categories.";
        public const string AddCategory = "Creates a new category.";
        public const string UpdateCategory = "Updates an existing category.";
        public const string DeleteCategory = "Deletes a category.";

        #endregion

        #region Validation patterns and messages

        /// <summary>Letters, numbers, hyphen and underscore only.</summary>
        public const string CodePattern = @"^[A-Za-z0-9_-]+$";

        /// <summary>Only @gmail.com addresses are accepted.</summary>
        public const string GmailPattern = @"^(?i)[a-z0-9._%+-]+@gmail\.com$";

        /// <summary>At least one lowercase, uppercase, digit and special character.</summary>
        public const string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$";

        public const string CodePatternMessage = "Code can contain only letters, numbers, - and _.";
        public const string GmailPatternMessage = "Email must be a valid @gmail.com address.";
        public const string PasswordPatternMessage = "Password needs an uppercase letter, a lowercase letter, a number and a special character.";
        public const string PasswordLengthMessage = "Password must be between 8 and 100 characters long.";

        #endregion

        #region Common messages

        public const string ValidationFailed = "One or more validation errors occurred.";
        public const string Forbidden = "You do not have permission to perform this action.";

        #endregion

        #region Auth messages

        public const string EmailAlreadyRegistered = "Email is already registered.";
        public const string InvalidCredentials = "Invalid email or password.";
        public const string ForgotPasswordSent = "If the account exists, a reset token has been sent.";
        public const string InvalidOrExpiredToken = "Invalid or expired token.";
        public const string PasswordUpdated = "Password updated.";
        public const string RegistrationError = "An error occurred during registration.";
        public const string LoginError = "An error occurred during login.";
        public const string ForgotPasswordError = "An error occurred during forgot password.";
        public const string ResetPasswordError = "An error occurred during password reset.";

        #endregion

        #region Department messages (use string.Format)

        public const string DepartmentNotFound = "Department with id {0} was not found.";
        public const string DepartmentCodeExists = "Department with code '{0}' already exists.";
        public const string DepartmentRetrieveError = "An error occurred while retrieving departments.";
        public const string DepartmentAddError = "An error occurred while adding the department.";
        public const string DepartmentUpdateError = "An error occurred while updating the department.";
        public const string DepartmentDeleteError = "An error occurred while deleting the department.";

        #endregion

        #region Category messages (use string.Format)

        public const string CategoryNotFound = "Category with id {0} was not found.";
        public const string CategoryCodeExists = "Category with code '{0}' already exists.";
        public const string CategoryDepartmentNotFound = "Department with id {0} was not found.";
        public const string CategoryRetrieveError = "An error occurred while retrieving categories.";
        public const string CategoryAddError = "An error occurred while adding the category.";
        public const string CategoryUpdateError = "An error occurred while updating the category.";
        public const string CategoryDeleteError = "An error occurred while deleting the category.";
        public const string DepartmentInUse = "Department with id {0} cannot be deleted because it is in use.";

        #endregion
    }
}
