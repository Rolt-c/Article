using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace ArticlProject.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly IDataHelper<Author> _authorHelper;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            IDataHelper<Author> authorHelper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _authorHelper = authorHelper;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "هذا الحقل مطلوب")]
            [StringLength(100, ErrorMessage = "أعلى قيمة للإدخال هي 100 حرف")]
            [DataType(DataType.Text)]
            [Display(Name = "اسمك الكامل")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "هذا الحقل مطلوب")]
            [EmailAddress(ErrorMessage = "الرجاء إدخال بريد إلكتروني صحيح")]
            [Display(Name = "الايميل")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "هذا الحقل مطلوب")]
            [StringLength(100, ErrorMessage = "كلمة السر يجب أن تكون بين {2} و {1} حرفاً.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "كلمة السر")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "تأكيد كلمة السر")]
            [Compare("Password", ErrorMessage = "كلمة السر وتأكيدها غير متطابقتين.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");
            ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new IdentityUser { UserName = Input.Email, Email = Input.Email };
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            _logger.LogInformation("User created a new account with password.");

            // Every new user gets the "User" claim (the "User" policy requires it).
            await _userManager.AddClaimAsync(user, new Claim("User", "User"));

            // Baseline Author row, so users only ever need to Edit their profile.
            var userId = await _userManager.GetUserIdAsync(user);
            _authorHelper.Add(new Author
            {
                UserId = userId,
                UserName = Input.Email,
                FullName = Input.FullName
            });

            // Real email confirmation.
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(Input.Email, "تأكيد البريد الإلكتروني - مقالاتي",
                $"<div dir='rtl' style='font-family:Tahoma,Arial,sans-serif'>مرحباً {HtmlEncoder.Default.Encode(Input.FullName)}،<br/>" +
                $"الرجاء تأكيد حسابك بالنقر على <a href='{HtmlEncoder.Default.Encode(callbackUrl!)}'>هذا الرابط</a>.</div>");

            if (_userManager.Options.SignIn.RequireConfirmedAccount)
            {
                return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl!);
        }
    }
}
