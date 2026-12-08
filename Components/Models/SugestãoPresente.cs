namespace AmigoOculto.Models;

public class SugestaoPresente
{
    public Guid Id {get; set;} = Guid.NewGuid();
    public Guid ParticipanteId {get; set;}
    public string Descricao {get; set;} = string.Empty;
    public string? Link {get; set;}
}