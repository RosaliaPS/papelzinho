using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace AmigoOculto.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class ConfirmEmailModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;

    public ConfirmEmailModel(
        UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    [TempData]
    public string StatusMessage { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(
        string? userId,
        string? code)
    {
        const string mensagemInvalida =
            "Error: O link de confirmação é inválido ou expirou.";

        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(code))
        {
            StatusMessage = mensagemInvalida;
            return Page();
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            StatusMessage = mensagemInvalida;
            return Page();
        }

        string token;

        try
        {
            token = Encoding.UTF8.GetString(
                WebEncoders.Base64UrlDecode(code));
        }
        catch (FormatException)
        {
            StatusMessage = mensagemInvalida;
            return Page();
        }

        var result = await _userManager.ConfirmEmailAsync(
            user, token);

        StatusMessage = result.Succeeded
            ? "Seu e-mail foi confirmado com sucesso!"
            : mensagemInvalida;

        return Page();
    }
}