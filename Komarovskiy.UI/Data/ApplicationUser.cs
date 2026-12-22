using Microsoft.AspNetCore.Identity;

namespace Komarovskiy.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? AvatarImage { get; set; }
        public string? AvatarMimeType { get; set; }
    }
}