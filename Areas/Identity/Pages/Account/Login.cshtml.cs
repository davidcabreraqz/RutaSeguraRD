using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RutaSeguraRD.Services;

namespace RutaSeguraRD.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ILogger<LoginModel> _logger;
    private readonly RecaptchaVerificationService _recaptchaVerificationService;

    public LoginModel(
        SignInManager<IdentityUser> signInManager,
        ILogger<LoginModel> logger,
        RecaptchaVerificationService recaptchaVerificationService)
    {
        _signInManager = signInManager;
        _logger = logger;
        _recaptchaVerificationService = recaptchaVerificationService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        var authError = Request.Query["authError"].ToString();

        if (authError == "google_cancelled")
        {
            ModelState.AddModelError(string.Empty, "Inicio de sesión con Google cancelado. Puedes intentarlo nuevamente.");
        }
        else if (!string.IsNullOrEmpty(ErrorMessage))
        {
            ModelState.AddModelError(string.Empty, ErrorMessage);
        }

        returnUrl ??= Url.Content("~/");

        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var recaptchaToken = Request.Form["g-recaptcha-response"].ToString();
        var recaptcha = await _recaptchaVerificationService.VerifyAsync(
            recaptchaToken,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        if (!recaptcha.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, recaptcha.ErrorMessage ?? "Captcha inválido.");
            return Page();
        }

        var result = await _signInManager.PasswordSignInAsync(
            Input.Email,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            _logger.LogInformation("User logged in.");
            return LocalRedirect(returnUrl);
        }

        if (result.RequiresTwoFactor)
        {
            return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, Input.RememberMe });
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("User account locked out.");
            ModelState.AddModelError(string.Empty, "Tu cuenta fue bloqueada temporalmente por demasiados intentos fallidos. Intenta más tarde.");
            return Page();
        }

        ModelState.AddModelError(string.Empty, "Intento de inicio de sesión no válido.");
        return Page();
    }
}
