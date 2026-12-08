
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace AmigoOculto.Services;

public class EmailService
{
    private readonly IConfiguration _configuracao;

    public EmailService(IConfiguration configuracao)
    {
        _configuracao = configuracao;
    }

    public async Task EnviarEmailAsync(
        string destinatario,
        string nomeDestinatario,
        string assunto,
        string conteudo)
    {
        string host = _configuracao["Email:Host"]
            ?? "smtp.gmail.com";

        int porta = int.Parse(
            _configuracao["Email:Port"] ?? "587");

        string usuario = _configuracao["Email:Usuario"]
            ?? throw new InvalidOperationException(
                "E-mail do remetente não configurado.");

        string senha = _configuracao["Email:Senha"]
            ?? throw new InvalidOperationException(
                "Senha de aplicativo não configurada.");

        string nomeRemetente =
            _configuracao["Email:NomeRemetente"]
            ?? "Papelzinho";

        var mensagem = new MimeMessage();

        mensagem.From.Add(
            new MailboxAddress(nomeRemetente, usuario));

        mensagem.To.Add(
            new MailboxAddress(
                nomeDestinatario, destinatario));

        mensagem.Subject = assunto;

        mensagem.Body = new TextPart("html")
        {
            Text = conteudo
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
    host,
    porta,
    porta == 465
        ? SecureSocketOptions.SslOnConnect
        : SecureSocketOptions.StartTls);;

        await smtp.AuthenticateAsync(
            usuario,
            senha);

        var solicitacao = new SendRequest(mensagem);

        await smtp.SendAsync(solicitacao);

        await smtp.DisconnectAsync(true);
    }
}
