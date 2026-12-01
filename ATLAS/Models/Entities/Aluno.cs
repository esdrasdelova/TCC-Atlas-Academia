using ATLAS.Models.Enums;

namespace ATLAS.Models.Entities;

public class Aluno : Usuario
{
    /// <summary>Personal responsável pelo aluno (Aluno → Personal → Treinos).</summary>
    public int? PersonalId { get; set; }
    public PersonalTrainer? Personal { get; set; }

    /// <summary>Plano contratado pelo aluno.</summary>
    public int? PlanoId { get; set; }
    public Plano? Plano { get; set; }

    /// <summary>Validade do plano contratado.</summary>
    public DateTime? PlanoValidade { get; set; }

    public string? Objetivo { get; set; }

    public string? FotoUrl { get; set; }

    public DateTime? ProximaAvaliacao { get; set; }

    public ICollection<Treino> Treinos { get; set; } = new List<Treino>();

    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();

    public ICollection<MedidaCorporal> Medidas { get; set; } = new List<MedidaCorporal>();

    public ICollection<FotoProgresso> Fotos { get; set; } = new List<FotoProgresso>();

    public ICollection<Fatura> Faturas { get; set; } = new List<Fatura>();

    public ICollection<RegistroFrequencia> Frequencias { get; set; } = new List<RegistroFrequencia>();
}
