#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace NorthwindWeb.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ExternalLoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser>   _userManager;
        private readonly IUserStore<IdentityUser>    _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly IEmailSender                _emailSender;
        private readonly ILogger<ExternalLoginModel> _logger;

        public ExternalLoginModel(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser>   userManager,
            IUserStore<IdentityUser>    userStore,
            ILogger<ExternalLoginModel> logger,
            IEmailSender emailSender)
        {
            _signInManager = signInManager;
            _userManager   = userManager;
            _userStore     = userStore;
            _emailStore    = GetEmailStore();
            _logger        = logger;
            _emailSender   = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ProviderDisplayName { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Correo electrónico")]
            public string Email { get; set; }
        }

        public IActionResult OnGet() => RedirectToPage("./Login");

        public IActionResult OnPost(string provider, string returnUrl = null)
        {
            var redirectUrl = Url.Page(
                "./ExternalLogin",
                pageHandler: "Callback",
                values: new { returnUrl });

            var properties = _signInManager
                .ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            return new ChallengeResult(provider, properties);
        }

        public async Task<IActionResult> OnGetCallbackAsync(
            string returnUrl = null, string remoteError = null)
        {
            returnUrl ??= Url.Content("~/");

            if (remoteError != null)
            {
                ErrorMessage = $"Error del proveedor externo: {remoteError}";
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = "No se pudo cargar la información del proveedor externo.";
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }

            var result = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider,
                info.ProviderKey,
                isPersistent:    false,
                bypassTwoFactor: true);

            if (result.Succeeded)
            {
                _logger.LogInformation(
                    "{Name} inició sesión con el proveedor {LoginProvider}.",
                    info.Principal.Identity?.Name, info.LoginProvider);
                return LocalRedirect(returnUrl);
            }

            if (result.IsLockedOut)
                return RedirectToPage("./Lockout");

            ReturnUrl           = returnUrl;
            ProviderDisplayName = info.ProviderDisplayName;
            if (info.Principal.HasClaim(c => c.Type == ClaimTypes.Email))
            {
                Input = new InputModel
                {
                    Email = info.Principal.FindFirstValue(ClaimTypes.Email)
                };
            }
            return Page();
        }

        public async Task<IActionResult> OnPostConfirmationAsync(
            string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = "Error al cargar información del proveedor externo durante la confirmación.";
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }

            if (ModelState.IsValid)
            {
                var user = CreateUser();
                await _userStore.SetUserNameAsync(
                    user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(
                    user, Input.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user);

                if (result.Succeeded)
                {
                    result = await _userManager.AddLoginAsync(user, info);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation(
                            "Usuario creado con proveedor {Name}. " +
                            "Sin roles asignados (principio de menor privilegio).",
                            info.LoginProvider);

                        var userId = await _userManager.GetUserIdAsync(user);
                        var code   = await _userManager
                            .GenerateEmailConfirmationTokenAsync(user);
                        code = WebEncoders.Base64UrlEncode(
                            Encoding.UTF8.GetBytes(code));

                        var callbackUrl = Url.Page(
                            "/Account/ConfirmEmail",
                            pageHandler: null,
                            values: new
                            {
                                area      = "Identity",
                                userId    = userId,
                                code      = code,
                                returnUrl = returnUrl
                            },
                            protocol: Request.Scheme);

                        var enlaceSeguro = HtmlEncoder.Default.Encode(callbackUrl);
                        var htmlConfirmacion = $"""
<!DOCTYPE html>
<html lang="es">
<body style="margin:0;padding:30px;background:#f3f6f4;
             font-family:Arial,sans-serif;">
  <div style="max-width:540px;margin:auto;background:white;
              border-radius:12px;overflow:hidden;">
    <div style="background:#10553D;color:white;
                padding:28px;text-align:center;">
      <h1 style="margin:0;">NORTHWIND</h1>
      <p style="color:#a8d5be;">Inicio de sesión con Google</p>
    </div>
    <div style="padding:30px;">
      <h2>Confirme su cuenta de Northwind</h2>
      <p>
        Ha vinculado su cuenta de <strong>Google</strong> con
        Northwind. Confirme su dirección de correo electrónico
        para completar el registro.
      </p>
      <div style="text-align:center;margin:32px 0;">
        <a href="{enlaceSeguro}"
           style="background:#17734F;color:white;padding:14px 24px;
                  border-radius:7px;text-decoration:none;
                  display:inline-block;">
          Confirmar mi cuenta
        </a>
      </div>
      <p style="color:#666;font-size:13px;">
        Si no solicitó esta vinculación, ignore este mensaje
        y su cuenta no será modificada.
      </p>
    </div>
    <div style="background:#edf3ef;padding:16px;
                text-align:center;color:#555;font-size:12px;">
      Northwind | Notificación automática de seguridad
    </div>
  </div>
</body>
</html>
""";

                        await _emailSender.SendEmailAsync(
                            Input.Email,
                            "Confirme su cuenta de Northwind (Google)",
                            htmlConfirmacion);

                        if (_userManager.Options.SignIn.RequireConfirmedAccount)
                        {
                            return RedirectToPage(
                                "./RegisterConfirmation",
                                new { Email = Input.Email });
                        }

                        await _signInManager.SignInAsync(
                            user, isPersistent: false, info.LoginProvider);
                        return LocalRedirect(returnUrl);
                    }
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            ProviderDisplayName = info.ProviderDisplayName;
            ReturnUrl = returnUrl;
            return Page();
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<IdentityUser>();
            }
            catch
            {
                throw new InvalidOperationException(
                    $"No se puede crear una instancia de '{nameof(IdentityUser)}'. " +
                    $"Asegúrese de que no sea una clase abstracta y " +
                    $"tenga un constructor sin parámetros.");
            }
        }

        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
                throw new NotSupportedException(
                    "La UI de Identity requiere un almacén de usuarios con soporte de email.");
            return (IUserEmailStore<IdentityUser>)_userStore;
        }
    }
}
