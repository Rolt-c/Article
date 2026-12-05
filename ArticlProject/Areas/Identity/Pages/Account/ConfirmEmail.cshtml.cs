using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace ArticlProject.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ConfirmEmailModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public bool Succeeded { get; set; }
        public string StatusMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string? userId, string? code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"تعذر العثور على المستخدم رقم '{userId}'.");
            }

            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                Succeeded = false;
                StatusMessage = "رابط التأكيد غير صالح.";
                return Page();
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);
            Succeeded = result.Succeeded;
            StatusMessage = result.Succeeded
                ? "شكراً لك، تم تأكيد بريدك الإلكتروني بنجاح."
                : "حدث خطأ أثناء تأكيد البريد الإلكتروني. قد يكون الرابط منتهي الصلاحية.";
            return Page();
        }
    }
}
