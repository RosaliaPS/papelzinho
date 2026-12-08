using Microsoft.AspNetCore.Mvc;

namespace AmigoOculto.Services;

public class IdentityLinkService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public IdentityLinkService(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public string Criar(
        IUrlHelper url,
        string pagina,
        object parametros)
    {
        var endereco = _configuration["App:UrlBase"];

        if (!Uri.TryCreate(endereco, UriKind.Absolute, out var origem)
            || !string.IsNullOrEmpty(origem.UserInfo)
            || !string.IsNullOrEmpty(origem.Query)
            || !string.IsNullOrEmpty(origem.Fragment)
            || origem.AbsolutePath != "/")
        {
            throw new InvalidOperationException(
                "Endereço base da aplicação inválido.");
        }

        bool enderecoSeguro =
            origem.Scheme == Uri.UriSchemeHttps ||
            (_environment.IsDevelopment() &&
             origem.IsLoopback &&
             origem.Scheme == Uri.UriSchemeHttp);

        if (!enderecoSeguro)
        {
            throw new InvalidOperationException(
                "Endereço base da aplicação não permitido.");
        }

        return url.Page(
            pagina,
            pageHandler: null,
            values: parametros,
            protocol: origem.Scheme,
            host: origem.Authority)
            ?? throw new InvalidOperationException(
                "Não foi possível gerar o link.");
    }
}