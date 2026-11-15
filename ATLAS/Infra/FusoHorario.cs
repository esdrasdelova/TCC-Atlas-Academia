namespace ATLAS;

/// <summary>
/// Datas no fuso da academia (Barra Bonita - SP), independente do fuso do servidor.
///
/// Regra do projeto:
/// • Momentos registrados pelo sistema (CriadoEm, DataCriacao, EnviadaEm, DataPagamento,
///   DataTreino...) são gravados com DateTime.UtcNow → exibir com <see cref="ParaHorarioLocal"/>.
/// • Datas escolhidas em formulário (vencimento, medição, nascimento, próxima avaliação)
///   não têm fuso → exibir como estão, SEM conversão.
///
/// ToLocalTime() não serve: usa o fuso do servidor (UTC em hospedagens como o Render) e
/// trata datas "sem fuso" como UTC, recuando-as para o dia anterior.
/// </summary>
public static class FusoHorario
{
    public static readonly TimeZoneInfo Academia = ObterFuso();

    /// <summary>Agora, no horário da academia.</summary>
    public static DateTime Agora => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Academia);

    /// <summary>Data de hoje (00:00) no horário da academia.</summary>
    public static DateTime Hoje => Agora.Date;

    /// <summary>Converte um momento gravado em UTC para o horário da academia.</summary>
    public static DateTime ParaHorarioLocal(this DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Academia);

    /// <summary>Converte um horário da academia (sem fuso) para UTC.</summary>
    public static DateTime ParaUtc(DateTime horarioLocal) =>
        horarioLocal.Kind == DateTimeKind.Utc
            ? horarioLocal
            : TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(horarioLocal, DateTimeKind.Unspecified), Academia);

    private static TimeZoneInfo ObterFuso()
    {
        // IANA (Linux/macOS e Windows com ICU) e, como alternativa, o ID do Windows.
        foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return TimeZoneInfo.Local;
    }
}
