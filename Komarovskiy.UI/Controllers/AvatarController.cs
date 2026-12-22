using Komarovskiy.UI.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Komarovskiy.UI.Controllers
{
    public class AvatarController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public AvatarController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> GetAvatar()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user?.AvatarImage != null && user.AvatarImage.Length > 0)
                {
                    return File(user.AvatarImage, user.AvatarMimeType ?? "image/jpeg");
                }
            }

            var defaultPath = Path.Combine(_env.WebRootPath, "Images", "default-profile-picture.png");
            if (System.IO.File.Exists(defaultPath))
                return PhysicalFile(defaultPath, "image/png");

            return NotFound();
        }
    }
}
