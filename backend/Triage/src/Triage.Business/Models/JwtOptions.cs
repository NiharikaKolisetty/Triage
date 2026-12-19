namespace Triage.Business.Models
{
    /// <summary>
    /// Configuration options used to create JWT tokens.
    /// </summary>
    public class JwtOptions
    {
        /// <summary>Gets or sets the token issuer.</summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>Gets or sets the token audience.</summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>Gets or sets the symmetric signing key.</summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>Gets or sets the token lifetime in minutes.</summary>
        public int ExpirationMinutes { get; set; } = 60;
    }
}
