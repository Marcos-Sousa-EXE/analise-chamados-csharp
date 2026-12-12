using System.Globalization;
using AnaliseChamados;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Uso: dotnet run --project src/AnaliseChamados [caminho-do-csv] [--sla HORAS]
var caminho = Path.Combine("dados", "chamados_pos_venda.csv");
var sla = Indicadores.SlaPadraoHoras;

for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--sla" && i + 1 < args.Length)
        sla = double.Parse(args[++i], CultureInfo.InvariantCulture);
    else
        caminho = args[i];
}

if (!File.Exists(caminho))
{
    Console.Error.WriteLine($"Arquivo não encontrado: {caminho}");
    Console.Error.WriteLine("Rode a partir da pasta do projeto ou informe o caminho do CSV.");
    return 1;
}

var chamados = LeitorCsv.Ler(caminho);
Relatorio.Imprimir(chamados, sla);
Relatorio.ExportarPorAgente(chamados, sla, "resumo_por_agente.csv");
return 0;
