using System.Globalization;

namespace AnaliseChamados;

/// <summary>Lê o arquivo de chamados no formato do projeto analise-sac-varejo.</summary>
public static class LeitorCsv
{
    private static readonly string[] ColunasEsperadas =
    [
        "id_chamado", "data_abertura", "canal", "categoria",
        "agente", "status", "tempo_resolucao_horas", "nota_satisfacao"
    ];

    public static List<Chamado> Ler(string caminho) => LerLinhas(File.ReadLines(caminho));

    public static List<Chamado> LerLinhas(IEnumerable<string> linhas)
    {
        using var e = linhas.GetEnumerator();
        if (!e.MoveNext())
            throw new FormatException("Arquivo vazio.");

        var cabecalho = e.Current.Trim().TrimStart('﻿').Split(',');
        if (!cabecalho.SequenceEqual(ColunasEsperadas))
            throw new FormatException($"Cabeçalho inesperado: {e.Current}");

        var chamados = new List<Chamado>();
        var numeroLinha = 1;
        while (e.MoveNext())
        {
            numeroLinha++;
            if (string.IsNullOrWhiteSpace(e.Current)) continue;

            var c = e.Current.Split(',');
            if (c.Length != ColunasEsperadas.Length)
                throw new FormatException($"Linha {numeroLinha}: esperava {ColunasEsperadas.Length} colunas, veio {c.Length}.");

            chamados.Add(new Chamado(
                Id: int.Parse(c[0], CultureInfo.InvariantCulture),
                DataAbertura: DateTime.ParseExact(c[1], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                Canal: c[2],
                Categoria: c[3],
                Agente: c[4],
                Status: c[5],
                TempoResolucaoHoras: c[6] == "" ? null : double.Parse(c[6], CultureInfo.InvariantCulture),
                Nota: c[7] == "" ? null : int.Parse(c[7], CultureInfo.InvariantCulture)));
        }
        return chamados;
    }
}
