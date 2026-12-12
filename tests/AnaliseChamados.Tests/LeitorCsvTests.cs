using AnaliseChamados;
using Xunit;

namespace AnaliseChamados.Tests;

public class LeitorCsvTests
{
    private const string Cabecalho =
        "id_chamado,data_abertura,canal,categoria,agente,status,tempo_resolucao_horas,nota_satisfacao";

    [Fact]
    public void Le_campos_vazios_como_nulos()
    {
        var chamados = LeitorCsv.LerLinhas(
        [
            Cabecalho,
            "1001,2026-06-01 10:22,Chat do site,Pagamento/Estorno,Juliana Alves,Resolvido,18.0,",
            "1002,2026-06-01 14:11,WhatsApp,Entrega atrasada,Beatriz Lima,Em andamento,,",
        ]);

        Assert.Equal(2, chamados.Count);
        Assert.Equal(18.0, chamados[0].TempoResolucaoHoras);
        Assert.Null(chamados[0].Nota);
        Assert.Null(chamados[1].TempoResolucaoHoras);
        Assert.True(chamados[1].EmAndamento);
        Assert.Equal(new DateTime(2026, 6, 1, 14, 11, 0), chamados[1].DataAbertura);
    }

    [Fact]
    public void Recusa_arquivo_com_cabecalho_diferente()
    {
        Assert.Throws<FormatException>(() => LeitorCsv.LerLinhas(["id;categoria;agente"]));
    }

    [Fact]
    public void Recusa_linha_com_colunas_faltando()
    {
        var ex = Assert.Throws<FormatException>(() => LeitorCsv.LerLinhas([Cabecalho, "1001,2026-06-01 10:22,Chat"]));
        Assert.Contains("Linha 2", ex.Message);
    }

    [Fact]
    public void Base_completa_bate_com_a_analise_em_python()
    {
        // mesmos números do projeto analise-sac-varejo (Python + Pandas)
        var caminho = Path.Combine(AppContext.BaseDirectory, "dados", "chamados_pos_venda.csv");
        var g = Indicadores.Gerais(LeitorCsv.Ler(caminho));

        Assert.Equal(1368, g.Total);
        Assert.Equal(17.9, Math.Round(g.TempoMedioHoras, 1));
        Assert.Equal(70.9, Math.Round(g.PctNoSla, 1));
        Assert.Equal(55.2, Math.Round(g.Csat, 1));
        Assert.Equal(5.0, Math.Round(g.PctReabertura, 1));
    }
}
