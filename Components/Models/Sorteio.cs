namespace AmigoOculto.Models;

public class Sorteio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid GrupoId { get; set; }
    public Guid ParticipanteId { get; set; }
    public Guid AmigoOcultoId { get; set; }
    public bool MensagemEnviada { get; set; }
    public DateTime? DataEnvio { get; set; }

}