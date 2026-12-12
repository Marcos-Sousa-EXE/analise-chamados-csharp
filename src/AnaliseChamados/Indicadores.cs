namespace AnaliseChamados;

public record ResumoGeral(
    int Total,
    int EmAndamento,
    double TempoMedioHoras,
    double PctNoSla,
    double PctRespondeuPesquisa,
    double Csat,
    double NotaMedia,
    double PctReabertura);

public record LinhaGrupo(
    string Grupo,
    int Chamados,
    double TempoMedioHoras,
    double PctNoSla,
    double NotaMedia,
    double Csat);

public record LinhaMes(string Mes, int Chamados, double PctNoSla);

/// <summary>
/// Indicadores de um SAC: tempo médio de resolução, % no SLA, CSAT e reabertura.
/// Percentuais vão de 0 a 100. Tempo e SLA consideram só chamados finalizados;
/// o CSAT considera só quem respondeu a pesquisa (notas 4 e 5 = satisfeito).
/// </summary>
public static class Indicadores
{
    public const double SlaPadraoHoras = 24;

    public static ResumoGeral Gerais(IReadOnlyCollection<Chamado> chamados, double slaHoras = SlaPadraoHoras)
    {
        if (chamados.Count == 0)
            throw new ArgumentException("Nenhum chamado para analisar.", nameof(chamados));

        var finalizados = chamados.Where(c => !c.EmAndamento).ToList();
        var notas = chamados.Where(c => c.Nota is not null).Select(c => c.Nota!.Value).ToList();

        return new ResumoGeral(
            Total: chamados.Count,
            EmAndamento: chamados.Count(c => c.EmAndamento),
            TempoMedioHoras: finalizados.Average(c => c.TempoResolucaoHoras!.Value),
            PctNoSla: Pct(finalizados, c => c.TempoResolucaoHoras <= slaHoras),
            PctRespondeuPesquisa: 100.0 * notas.Count / chamados.Count,
            Csat: notas.Count == 0 ? 0 : 100.0 * notas.Count(n => n >= 4) / notas.Count,
            NotaMedia: notas.Count == 0 ? 0 : notas.Average(),
            PctReabertura: Pct(chamados, c => c.Status == "Reaberto"));
    }

    /// <summary>Agrupa os chamados finalizados por categoria, canal, agente...</summary>
    public static List<LinhaGrupo> PorGrupo(
        IEnumerable<Chamado> chamados, Func<Chamado, string> chave, double slaHoras = SlaPadraoHoras)
    {
        return chamados
            .Where(c => !c.EmAndamento)
            .GroupBy(chave)
            .Select(g =>
            {
                var notas = g.Where(c => c.Nota is not null).Select(c => c.Nota!.Value).ToList();
                return new LinhaGrupo(
                    Grupo: g.Key,
                    Chamados: g.Count(),
                    TempoMedioHoras: g.Average(c => c.TempoResolucaoHoras!.Value),
                    PctNoSla: Pct(g.ToList(), c => c.TempoResolucaoHoras <= slaHoras),
                    NotaMedia: notas.Count == 0 ? 0 : notas.Average(),
                    Csat: notas.Count == 0 ? 0 : 100.0 * notas.Count(n => n >= 4) / notas.Count);
            })
            .OrderByDescending(l => l.Chamados)
            .ToList();
    }

    public static List<LinhaMes> PorMes(IEnumerable<Chamado> chamados, double slaHoras = SlaPadraoHoras)
    {
        return chamados
            .GroupBy(c => new DateTime(c.DataAbertura.Year, c.DataAbertura.Month, 1))
            .OrderBy(g => g.Key)
            .Select(g => new LinhaMes(
                Mes: g.Key.ToString("MM/yyyy"),
                Chamados: g.Count(),
                PctNoSla: Pct(g.Where(c => !c.EmAndamento).ToList(), c => c.TempoResolucaoHoras <= slaHoras)))
            .ToList();
    }

    /// <summary>Categorias com menos da metade dos chamados resolvidos no SLA.</summary>
    public static List<LinhaGrupo> Ofensores(IEnumerable<Chamado> chamados, double slaHoras = SlaPadraoHoras) =>
        PorGrupo(chamados, c => c.Categoria, slaHoras)
            .Where(l => l.PctNoSla < 50)
            .OrderBy(l => l.PctNoSla)
            .ToList();

    private static double Pct(IReadOnlyCollection<Chamado> lista, Func<Chamado, bool> condicao) =>
        lista.Count == 0 ? 0 : 100.0 * lista.Count(condicao) / lista.Count;
}
