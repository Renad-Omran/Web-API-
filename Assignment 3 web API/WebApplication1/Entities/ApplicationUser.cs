using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Entities
{
    /// <summary>
    /// Represents an application user with extended profile information.
    /// </summary>
    /// <remarks>Inherits from IdentityUser to support ASP.NET Core Identity features.</remarks>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        public string FullName { get; set; } = string.Empty;
    }
}
