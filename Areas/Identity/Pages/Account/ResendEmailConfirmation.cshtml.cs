using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using AmigoOculto.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace AmigoOculto.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class ResendEmailConfirmationModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly IdentityLinkService _identityLinks;
    private readonly ILogger<ResendEmailConfirmationModel> _logger;

    public ResendEmailConfirmationModel(
        UserManager<IdentityUser> userManager,
        IEmailSender emailSender,
        IdentityLinkService identityLinks,
        ILogger<ResendEmailConfirmationModel> logger)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _identityLinks = identityLinks;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;
    }
public string? StatusMessage { get; private set; }
    public void OnGet()
    {
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager
            .FindByEmailAsync(Input.Email.Trim());

        if (user != null &&
            !await _userManager.IsEmailConfirmedAsync(user))
        {
            try
            {
                var userId = await _userManager
                    .GetUserIdAsync(user);

                var code = await _userManager
                    .GenerateEmailConfirmationTokenAsync(user);

                code = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(code));

                var callbackUrl = _identityLinks.Criar(
                    Url,
                    "/Account/ConfirmEmail",
                    new
                    {
                        area = "Identity",
                        userId,
                        code
                    });

                var storedEmail = await _userManager
                    .GetEmailAsync(user);

                if (!string.IsNullOrWhiteSpace(storedEmail))
                {
                    await _emailSender.SendEmailAsync(
                        storedEmail,
                        "Papelzinho | Confirme seu e-mail",
                        $"""
                        <h2>Confirme seu e-mail</h2>

                        <p>Recebemos uma solicitação de
                        confirmação da sua conta.</p>

                        <p>
                            <a href="{HtmlEncoder.Default.Encode(callbackUrl)}">
                                Confirmar meu e-mail
                            </a>
                        </p>

                        <p>Se você não solicitou esta confirmação,
                        ignore esta mensagem.</p>

                        <p>Equipe Papelzinho.</p>
                        """);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "Falha no reenvio de confirmação: {TipoErro}",
                    ex.GetType().Name);
            }
        }

        StatusMessage = "Se o e-mail informado estiver cadastrado, " +
            "uma nova confirmação foi enviada.";
            return Page();
    }
}