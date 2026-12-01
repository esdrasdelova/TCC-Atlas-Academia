using System.ComponentModel.DataAnnotations;

namespace ATLAS.Models.ViewModels;

public class ModalidadeFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da modalidade.")]
    [StringLength(120)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Display(Name = "Professor responsável")]
    public int? PersonalId { get; set; }

    [Display(Name = "Duração (minutos)")]
    public int? DuracaoMinutos { get; set; }

    [StringLength(200)]
    [Display(Name = "Dias e horários")]
    public string? DiasHorarios { get; set; }

    [Display(Name = "Limite de alunos por turma")]
    public int? LimiteAlunos { get; set; }

    [Display(Name = "Valor (R$)")]
    public decimal? Valor { get; set; }

    [Display(Name = "Ativa")]
    public bool Ativa { get; set; } = true;
}

public class PlanoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do plano.")]
    [StringLength(120)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Informe o preço mensal.")]
    [Display(Name = "Preço mensal (R$)")]
    public decimal PrecoMensal { get; set; }

    [Display(Name = "Duração (meses)")]
    public int? DuracaoMeses { get; set; }

    [StringLength(60)]
    [Display(Name = "Período de contratação")]
    public string? PeriodoContratacao { get; set; }

    [Display(Name = "Taxa de matrícula (R$)")]
    public decimal? TaxaMatricula { get; set; }

    [StringLength(500)]
    [Display(Name = "Modalidades incluídas")]
    public string? ModalidadesIncluidas { get; set; }

    [StringLength(1000)]
    [Display(Name = "Benefícios (um por linha)")]
    public string? Beneficios { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;
}
