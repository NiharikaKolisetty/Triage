namespace Triage.Domain.Constants
{
    /// <summary>
    /// Role names used for authorization.
    /// </summary>
    public static class UserRoles
    {
        /// <summary>A customer who raises tickets.</summary>
        public const string Customer = "Customer";

        /// <summary>An agent who works tickets for a department.</summary>
        public const string Agent = "Agent";

        /// <summary>An administrator with full access.</summary>
        public const string Admin = "Admin";
    }
}
