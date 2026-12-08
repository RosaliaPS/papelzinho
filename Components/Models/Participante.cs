
namespace AmigoOculto.Models;

public class Participante
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string? Email { get; set; }

    public bool AutorizaEmail { get; set; }

    public bool EmailConfirmado { get; set; }

    public string? TokenEmailHash { get; set; }

    public DateTime? TokenEmailExpiraEm { get; set; }

    public Guid GrupoId { get; set; }

    public List<SugestaoPresente> Sugestoes { get; set; } = new();
}
