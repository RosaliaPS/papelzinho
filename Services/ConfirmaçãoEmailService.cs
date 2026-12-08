
using AmigoOculto.Models;
using AmigoOculto.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Net;

namespace AmigoOculto.Services;

public class ConfirmacaoEmailService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    private readonly IConfiguration _configuracao;

    private readonly EmailService _emailService;

    public ConfirmacaoEmailService(
        IDbContextFactory<AppDbContext> dbFactory,
        IConfiguration configuracao)
    {
        _dbFactory = dbFactory;
        _configuracao = configuracao;
        _emailService = new EmailService(configuracao);
    }

    public string PrepararConfirmacao(Participante participante)
    {
        string token = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32));

        participante.EmailConfirmado = false;

        participante.TokenEmailHash = GerarHash(token);

        participante.TokenEmailExpiraEm =
            DateTime.UtcNow.AddHours(24);

        return token;
    }

    private static string GerarHash(string token)
    {
        byte[] dados = Encoding.UTF8.GetBytes(token);

        byte[] hash = SHA256.HashData(dados);

        return Convert.ToHexString(hash);
    }

    public async Task EnviarConfirmacaoAsync(
        Participante participante,
        string token)
    {
        if (string.IsNullOrWhiteSpace(participante.Email) ||
            !participante.AutorizaEmail)
        {
            throw new InvalidOperationException(
                "E-mail ou autorização inválidos.");
        }

        string urlBase = _configuracao["App:UrlBase"]
            ?? throw new InvalidOperationException(
                "Endereço do aplicativo não configurado.");

        if (!Uri.TryCreate(
                urlBase,
                UriKind.Absolute,
                out var endereco) ||
            !(endereco.Scheme == "https" ||
              (endereco.Scheme == "http" && endereco.IsLoopback)) ||
            !string.IsNullOrEmpty(endereco.UserInfo) ||
            !string.IsNullOrEmpty(endereco.Query) ||
            !string.IsNullOrEmpty(endereco.Fragment))
        {
            throw new InvalidOperationException(
                "Endereço do aplicativo inválido.");
        }

        string link =
            $"{urlBase.TrimEnd('/')}/confirmar-email/" +
            $"{participante.Id}/{token}";

        string nome = WebUtility.HtmlEncode(
            participante.Nome);

        link = WebUtility.HtmlEncode(link);

        string conteudo = $"""
            <html>
            <body style="background:#f3eee5;
                         font-family:Arial,sans-serif;
                         padding:24px;">

                <div style="max-width:500px;
                            margin:auto;
                            background:#ffffff;
                            padding:32px;
                            border-radius:16px;">

                    <h1 style="color:#31594b;">
                        papelzinho.
                    </h1>

                    <h2>Confirme seu e-mail</h2>

                    <p>Olá, {nome}!</p>

                    <p>
                        Você foi cadastrado em um grupo
                        de amigo oculto.
                    </p>

                    <p>
                        Confirme seu endereço para receber
                        o resultado do sorteio.
                    </p>

                    <p style="margin:30px 0;">

                        <a href="{link}"
                           style="background:#31594b;
                                  color:white;
                                  padding:14px 24px;
                                  text-decoration:none;
                                  border-radius:8px;">

                            Confirmar meu e-mail

                        </a>

                    </p>

                    <p>Este link é válido por 24 horas.</p>

                    <p>
                        Se você não realizou esse cadastro,
                        ignore esta mensagem.
                    </p>

                </div>

            </body>
            </html>
            """;

        await _emailService.EnviarEmailAsync(
            participante.Email,
            participante.Nome,
            "Papelzinho - Confirme seu e-mail",
            conteudo);
    }

    public async Task<bool> ConfirmarEmailAsync(
        Guid participanteId,
        string token)
    {
        if (string.IsNullOrWhiteSpace(token) ||
            token.Length != 64 ||
            !token.All(Uri.IsHexDigit))
        {
            return false;
        }

        string hash = GerarHash(token);

        DateTime agora = DateTime.UtcNow;

        await using var db =
            await _dbFactory.CreateDbContextAsync();

        int atualizados = await db.Participantes

            .Where(p =>
                p.Id == participanteId &&
                !p.EmailConfirmado &&
                p.AutorizaEmail &&
                p.Email != null &&
                p.TokenEmailHash == hash &&
                p.TokenEmailExpiraEm > agora)

            .ExecuteUpdateAsync(setters => setters

                .SetProperty(
                    p => p.EmailConfirmado, true)

                .SetProperty(
                    p => p.TokenEmailHash, (string?)null)

                .SetProperty(
                    p => p.TokenEmailExpiraEm, (DateTime?)null));

        return atualizados == 1;
    }
}
