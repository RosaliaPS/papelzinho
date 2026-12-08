using Microsoft.AspNetCore.Identity;

namespace AmigoOculto.Services;

public class PortugueseIdentityErrorDescriber
    : IdentityErrorDescriber
{
    public override IdentityError DefaultError() =>
        Criar(nameof(DefaultError),
            "Ocorreu um erro inesperado.");

    public override IdentityError ConcurrencyFailure() =>
        Criar(nameof(ConcurrencyFailure),
            "Não foi possível concluir a alteração. Tente novamente.");

    public override IdentityError PasswordMismatch() =>
        Criar(nameof(PasswordMismatch),
            "A senha informada está incorreta.");

    public override IdentityError InvalidToken() =>
        Criar(nameof(InvalidToken),
            "O link é inválido ou expirou. Solicite um novo.");

    public override IdentityError InvalidEmail(string? email) =>
        Criar(nameof(InvalidEmail),
            "O endereço de e-mail informado é inválido.");

    public override IdentityError InvalidUserName(string? userName) =>
        Criar(nameof(InvalidUserName),
            "O nome de usuário informado é inválido.");

    public override IdentityError DuplicateEmail(string email) =>
        Criar(nameof(DuplicateEmail),
            "Não foi possível criar a conta com este e-mail.");

    public override IdentityError DuplicateUserName(string userName) =>
        Criar(nameof(DuplicateUserName),
            "Não foi possível criar a conta com este e-mail.");

    public override IdentityError PasswordTooShort(int length) =>
        Criar(nameof(PasswordTooShort),
            $"A senha deve conter pelo menos {length} caracteres.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Criar(nameof(PasswordRequiresNonAlphanumeric),
            "A senha deve conter pelo menos um caractere especial.");

    public override IdentityError PasswordRequiresDigit() =>
        Criar(nameof(PasswordRequiresDigit),
            "A senha deve conter pelo menos um número.");

    public override IdentityError PasswordRequiresLower() =>
        Criar(nameof(PasswordRequiresLower),
            "A senha deve conter pelo menos uma letra minúscula.");

    public override IdentityError PasswordRequiresUpper() =>
        Criar(nameof(PasswordRequiresUpper),
            "A senha deve conter pelo menos uma letra maiúscula.");

    public override IdentityError PasswordRequiresUniqueChars(
        int uniqueChars) =>
        Criar(nameof(PasswordRequiresUniqueChars),
            $"A senha deve conter pelo menos {uniqueChars} caracteres diferentes.");

    public override IdentityError UserAlreadyHasPassword() =>
        Criar(nameof(UserAlreadyHasPassword),
            "Esta conta já possui uma senha cadastrada.");

    public override IdentityError RecoveryCodeRedemptionFailed() =>
        Criar(nameof(RecoveryCodeRedemptionFailed),
            "O código de recuperação é inválido.");

    private static IdentityError Criar(
        string codigo,
        string descricao)
    {
        return new IdentityError
        {
            Code = codigo,
            Description = descricao
        };
    }
}