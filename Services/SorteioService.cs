
using AmigoOculto.Models;
using AmigoOculto.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Net.Mail;

namespace AmigoOculto.Services;

public class SorteioService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public SorteioService(
        IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public static void ValidarParticipantes(Grupo grupo)
    {
        if (grupo.Participantes.Count < 3)
        {
            throw new InvalidOperationException(
                "São necessários pelo menos três participantes.");
        }

        if (grupo.Participantes.Any(p =>
            !p.AutorizaEmail ||
            string.IsNullOrWhiteSpace(p.Email) ||
            !MailAddress.TryCreate(p.Email, out _)))
        {
            throw new InvalidOperationException(
                "Existem participantes sem e-mail válido ou autorização.");
        }

        int pendentes = grupo.Participantes.Count(
            p => !p.EmailConfirmado);

        if (pendentes > 0)
        {
            throw new InvalidOperationException(
                $"{pendentes} participante(s) ainda precisam " +
                "confirmar seus e-mails.");
        }
    }

    public List<Sorteio> RealizarSorteio(Grupo grupo)
    {
        if (grupo.SorteioRealizado)
        {
            throw new InvalidOperationException(
                "Este grupo já realizou o sorteio.");
        }

        ValidarParticipantes(grupo);

        var participantes = grupo.Participantes;

        if (participantes.Select(p => p.Id)
            .Distinct().Count() != participantes.Count)
        {
            throw new InvalidOperationException(
                "Existem participantes duplicados.");
        }

        var sorteados = participantes.ToList();

        do
        {
            Embaralhar(sorteados);
        }
        while (participantes
            .Where((p, i) => p.Id == sorteados[i].Id)
            .Any());

        var resultados = new List<Sorteio>();

        for (int i = 0; i < participantes.Count; i++)
        {
            resultados.Add(new Sorteio
            {
                GrupoId = grupo.Id,
                ParticipanteId = participantes[i].Id,
                AmigoOcultoId = sorteados[i].Id,
                MensagemEnviada = false
            });
        }

        return resultados;
    }

public async Task RealizarESalvarSorteioAsync(
    Guid grupoId, string organizadorId)
{
    if (string.IsNullOrWhiteSpace(organizadorId))
    {
        throw new InvalidOperationException(
            "Acesso não autorizado.");
    }

    await using var db =
        await _dbFactory.CreateDbContextAsync();

    await using var transacao =
        await db.Database.BeginTransactionAsync();

    var grupo = await db.Grupos
        .Include(g => g.Participantes)
        .FirstOrDefaultAsync(g =>
            g.Id == grupoId &&
            g.OrganizadorId == organizadorId);

    if (grupo is null)
    {
        throw new InvalidOperationException(
            "Grupo não encontrado ou indisponível.");
    }

    var resultados = RealizarSorteio(grupo);

    db.Sorteios.AddRange(resultados);

    grupo.SorteioRealizado = true;

    await db.SaveChangesAsync();

    await transacao.CommitAsync();
}
    private void Embaralhar(List<Participante> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);

            (lista[i], lista[j]) =
                (lista[j], lista[i]);
        }
    }
}
