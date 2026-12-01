namespace ATLAS.Models.Entities;

public class Modalidade
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    /// <summary>Professor/personal responsável pela modalidade.</summary>
    public int? PersonalId { get; set; }
    public PersonalTrainer? Personal { get; set; }

    /// <summary>Duração padrão das aulas em minutos.</summary>
    public int? DuracaoMinutos { get; set; }

    /// <summary>Dias e horários disponíveis (texto livre).</summary>
    public string? DiasHorarios { get; set; }

    /// <summary>Limite de alunos por turma.</summary>
    public int? LimiteAlunos { get; set; }

    /// <summary>Valor da modalidade, quando aplicável.</summary>
    public decimal? Valor { get; set; }

    /// <summary>Identificador do ícone SVG usado no site.</summary>
    public string Icone { get; set; } = "dumbbell";

    /// <summary>Ordem de exibição no site institucional.</summary>
    public int OrdemExibicao { get; set; }

    public bool Ativa { get; set; } = true;
}
