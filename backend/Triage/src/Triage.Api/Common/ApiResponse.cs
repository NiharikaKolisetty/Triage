using System.Runtime.Serialization;

namespace Triage.Api.Common
{
    /// <summary>
    /// Standard response envelope returned by the API for messages and errors.
    /// </summary>
    [DataContract]
    public class ApiResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether the operation succeeded.
        /// </summary>
        [DataMember(Name = "success")]
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the human-readable message.
        /// </summary>
        [DataMember(Name = "message")]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the optional payload.
        /// </summary>
        [DataMember(Name = "data", EmitDefaultValue = false)]
        public object? Data { get; set; }

        /// <summary>
        /// Gets or sets the optional list of detailed error messages (for example validation errors).
        /// </summary>
        [DataMember(Name = "errors", EmitDefaultValue = false)]
        public List<string>? Errors { get; set; }

        /// <summary>
        /// Creates a successful response.
        /// </summary>
        /// <param name="message">The success message.</param>
        /// <param name="data">The optional payload.</param>
        /// <returns>A successful <see cref="ApiResponse"/>.</returns>
        public static ApiResponse Ok(string message, object? data = null) =>
            new() { Success = true, Message = message, Data = data };

        /// <summary>
        /// Creates a failed response.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="errors">The optional detailed errors.</param>
        /// <returns>A failed <see cref="ApiResponse"/>.</returns>
        public static ApiResponse Fail(string message, List<string>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors };
    }
}
