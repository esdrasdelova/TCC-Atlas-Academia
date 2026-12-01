namespace ATLAS.Models.Entities;

public class Plano
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public decimal PrecoMensal { get; set; }

    /// <summary>Duração/validade do plano em meses.</summary>
    public int? DuracaoMeses { get; set; }

    /// <summary>Período de contratação (ex.: Mensal, Trimestral).</summary>
    public string? PeriodoContratacao { get; set; }

    /// <summary>Taxa de matrícula, quando aplicável.</summary>
    public decimal? TaxaMatricula { get; set; }

    /// <summary>Modalidades incluídas (texto separado por vírgula).</summary>
    public string? ModalidadesIncluidas { get; set; }

    /// <summary>Benefícios exibidos, um por linha.</summary>
    public string? Beneficios { get; set; }

    public int OrdemExibicao { get; set; }

    public bool Ativo { get; set; } = true;
}
