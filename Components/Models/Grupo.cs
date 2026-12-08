
namespace AmigoOculto.Models;

public class Grupo
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string? OrganizadorId { get; set; }

    public decimal ValorMinimo { get; set; } = 50m;

    public decimal ValorMaximo { get; set; } = 100m;

    public DateTime DataConfraternizacao { get; set; }

    public bool SorteioRealizado { get; set; }

    public List<Participante> Participantes { get; set; } = new();
}
