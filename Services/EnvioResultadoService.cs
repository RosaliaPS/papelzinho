
using AmigoOculto.Models;
using AmigoOculto.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net;
using System.Text;

namespace AmigoOculto.Services;

public class EnvioResultadoService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly EmailService _emailService;
    private readonly SorteioService _sorteioService;

    private static readonly SemaphoreSlim Bloqueio = new(1, 1);

    public EnvioResultadoService(
        IDbContextFactory<AppDbContext> dbFactory,
        IConfiguration configuracao,
        SorteioService sorteioService)
    {
        _dbFactory = dbFactory;
        _emailService = new EmailService(configuracao);
        _sorteioService = sorteioService;
    }

    public async Task<(int Enviados, int Falhas)> ProcessarAsync(
    Guid grupoId, string organizadorId, bool realizarSorteio)
{
    if (string.IsNullOrWhiteSpace(organizadorId))
    {
        throw new InvalidOperationException(
            "Acesso não autorizado.");
    }
        if (!await Bloqueio.WaitAsync(0))
        {
            throw new InvalidOperationException(
                "Já existe um envio em andamento.");
        }

        try
        {
            await using var db =
                await _dbFactory.CreateDbContextAsync();

            var grupo = await BuscarGrupoAsync(db, grupoId, organizadorId);

            SorteioService.ValidarParticipantes(grupo);

            if (realizarSorteio)
            {
                await _sorteioService
                    .RealizarESalvarSorteioAsync(grupoId, organizadorId);

                grupo = await BuscarGrupoAsync(db, grupoId, organizadorId);

                SorteioService.ValidarParticipantes(grupo);
            }

            if (!grupo.SorteioRealizado)
            {
                throw new InvalidOperationException(
                    "O sorteio ainda não foi realizado.");
            }

            var resultados = await db.Sorteios
                .Where(s => s.GrupoId == grupoId)
                .ToListAsync();

            if (resultados.Count != grupo.Participantes.Count)
            {
                throw new InvalidOperationException(
                    "Os resultados do sorteio estão incompletos.");
            }

            int enviados = 0;
            int falhas = 0;

            foreach (var resultado in resultados)
            {
                if (resultado.MensagemEnviada)
                {
                    continue;
                }

                var participante = grupo.Participantes
                    .First(p => p.Id == resultado.ParticipanteId);

                var amigoOculto = grupo.Participantes
                    .First(p => p.Id == resultado.AmigoOcultoId);

                string conteudo = GerarHtml(
                    grupo, participante, amigoOculto);

                try
                {
                    await _emailService.EnviarEmailAsync(
                        participante.Email!,
                        participante.Nome,
                        "Papelzinho - Seu amigo oculto foi revelado!",
                        conteudo);
                }
                catch (Exception ex)
                {
                    falhas++;

                    Console.WriteLine(
                        $"Falha no envio: {ex.GetType().Name}");

                    continue;
                }

                resultado.MensagemEnviada = true;

                resultado.DataEnvio = DateTime.UtcNow;

                await db.SaveChangesAsync();

                enviados++;
            }

            return (enviados, falhas);
        }
        finally
        {
            Bloqueio.Release();
        }
    }

    private async Task<Grupo> BuscarGrupoAsync(
    AppDbContext db, Guid grupoId, string organizadorId)
{
    return await db.Grupos
        .AsNoTracking()
        .Include(g => g.Participantes)
        .ThenInclude(p => p.Sugestoes)
        .FirstOrDefaultAsync(g =>
            g.Id == grupoId &&
            g.OrganizadorId == organizadorId)
        ?? throw new InvalidOperationException(
            "Grupo não encontrado ou indisponível.");
}

    private string GerarHtml(
        Grupo grupo,
        Participante participante,
        Participante amigoOculto)
    {
        var cultura = new CultureInfo("pt-BR");

        var presentes = new StringBuilder();

        if (amigoOculto.Sugestoes.Count == 0)
        {
            presentes.Append(
                "<li>Nenhuma sugestão cadastrada.</li>");
        }
        else
        {
            foreach (var sugestao in amigoOculto.Sugestoes.Take(4))
            {
                presentes.Append(
                    $"<li>{WebUtility.HtmlEncode(sugestao.Descricao)}");

                if (Uri.TryCreate(
                        sugestao.Link,
                        UriKind.Absolute,
                        out var uri) &&
                    (uri.Scheme == "https" ||
                     uri.Scheme == "http"))
                {
                    string link =
                        WebUtility.HtmlEncode(uri.AbsoluteUri);

                    presentes.Append(
                        $"<br><a href=\"{link}\">Ver presente</a>");
                }

                presentes.Append("</li>");
            }
        }

        string minimo =
            grupo.ValorMinimo.ToString("C", cultura);

        string maximo =
            grupo.ValorMaximo.ToString("C", cultura);

        string nome =
            WebUtility.HtmlEncode(participante.Nome);

        string amigo =
            WebUtility.HtmlEncode(amigoOculto.Nome);

        string nomeGrupo =
            WebUtility.HtmlEncode(grupo.Nome);

        return $"""
            <html>
            <body style="background:#f3eee5;
                         font-family:Arial,sans-serif;
                         padding:24px;color:#333;">

                <div style="max-width:550px;
                            margin:auto;
                            background:#fff;
                            padding:28px;
                            border-radius:16px;">

                    <h1 style="color:#31594b;">
                        papelzinho.
                    </h1>

                    <p>Olá, {nome}!</p>

                    <p>
                        O sorteio do grupo
                        <strong>{nomeGrupo}</strong>
                        foi realizado.
                    </p>

                    <div style="background:#23483b;
                                color:white;
                                padding:28px;
                                text-align:center;
                                border-radius:12px;">

                        <p>Seu amigo oculto é...</p>

                        <h1 style="color:#eed4a3;">
                            {amigo}
                        </h1>

                    </div>

                    <h2 style="color:#31594b;">
                        Sugestões de presentes
                    </h2>

                    <ul style="line-height:1.8;">
                        {presentes}
                    </ul>

                    <hr>

                    <p>
                        <strong>Valor do presente:</strong>
                        {minimo} a {maximo}
                    </p>

                    <p>
                        <strong>Confraternização:</strong>
                        {grupo.DataConfraternizacao:dd/MM/yyyy}
                    </p>

                    <p style="text-align:center;
                              background:#f3eee5;
                              padding:16px;">
                        Guarde seu segredo até a confraternização!
                    </p>

                    <p style="font-size:12px;
                              color:#777;
                              text-align:center;">
                        Mensagem automática do Papelzinho.
                    </p>

                </div>
            </body>
            </html>
            """;
    }
}
