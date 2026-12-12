using System.Globalization;
using System.Text;

namespace AnaliseChamados;

/// <summary>Mostra os indicadores no console e exporta o resumo por agente.</summary>
public static class Relatorio
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    private static string N(double valor, int casas = 1) => valor.ToString($"F{casas}", PtBr);

    public static void Imprimir(List<Chamado> chamados, double slaHoras)
    {
        var g = Indicadores.Gerais(chamados, slaHoras);

        Console.WriteLine("=== INDICADORES GERAIS ===");
        Linha("Total de chamados", g.Total.ToString());
        Linha("Em andamento", g.EmAndamento.ToString());
        Linha("Tempo médio de resolução (h)", N(g.TempoMedioHoras));
        Linha($"Resolvidos dentro do SLA de {slaHoras:0.#}h", $"{N(g.PctNoSla)}%");
        Linha("Responderam a pesquisa", $"{N(g.PctRespondeuPesquisa)}%");
        Linha("CSAT (notas 4 e 5)", $"{N(g.Csat)}%");
        Linha("Nota média", N(g.NotaMedia, 2));
        Linha("Taxa de reabertura", $"{N(g.PctReabertura)}%");

        Tabela("POR CATEGORIA", "Categoria", Indicadores.PorGrupo(chamados, c => c.Categoria, slaHoras));
        Tabela("POR CANAL", "Canal", Indicadores.PorGrupo(chamados, c => c.Canal, slaHoras));
        Tabela("POR AGENTE", "Agente",
            Indicadores.PorGrupo(chamados, c => c.Agente, slaHoras).OrderByDescending(l => l.NotaMedia).ToList());

        Console.WriteLine("\n=== MÊS A MÊS ===");
        Console.WriteLine($"{"Mês",-10}{"Chamados",10}{"% SLA",9}");
        foreach (var m in Indicadores.PorMes(chamados, slaHoras))
            Console.WriteLine($"{m.Mes,-10}{m.Chamados,10}{N(m.PctNoSla),9}");

        Console.WriteLine();
        foreach (var o in Indicadores.Ofensores(chamados, slaHoras))
            Console.WriteLine($">> Ponto de atenção: '{o.Grupo}' resolve só {N(o.PctNoSla)}% no SLA (CSAT de {N(o.Csat)}%).");
    }

    public static void ExportarPorAgente(List<Chamado> chamados, double slaHoras, string caminho)
    {
        var sb = new StringBuilder();
        sb.AppendLine("agente;chamados;tempo_medio_horas;pct_sla;nota_media;csat");
        foreach (var l in Indicadores.PorGrupo(chamados, c => c.Agente, slaHoras))
            sb.AppendLine($"{l.Grupo};{l.Chamados};{N(l.TempoMedioHoras)};{N(l.PctNoSla)};{N(l.NotaMedia, 2)};{N(l.Csat)}");

        File.WriteAllText(caminho, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        Console.WriteLine($"\nResumo por agente salvo em: {Path.GetFullPath(caminho)} (abre direto no Excel)");
    }

    private static void Linha(string nome, string valor) =>
        Console.WriteLine($"{nome.PadRight(40, '.')} {valor}");

    private static void Tabela(string titulo, string coluna, List<LinhaGrupo> linhas)
    {
        Console.WriteLine($"\n=== {titulo} (chamados finalizados) ===");
        Console.WriteLine($"{coluna,-22}{"Qtd",6}{"TMR (h)",10}{"% SLA",9}{"Nota",7}{"CSAT %",9}");
        foreach (var l in linhas)
            Console.WriteLine($"{l.Grupo,-22}{l.Chamados,6}{N(l.TempoMedioHoras),10}{N(l.PctNoSla),9}{N(l.NotaMedia, 2),7}{N(l.Csat),9}");
    }
}
