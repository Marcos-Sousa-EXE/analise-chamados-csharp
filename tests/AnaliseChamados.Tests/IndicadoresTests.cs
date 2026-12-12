using AnaliseChamados;
using Xunit;

namespace AnaliseChamados.Tests;

public class IndicadoresTests
{
    private static readonly DateTime Jun = new(2026, 6, 10, 9, 0, 0);
    private static readonly DateTime Jul = new(2026, 7, 10, 9, 0, 0);

    // 5 chamados pensados para que cada indicador tenha um resultado fácil de conferir à mão
    private static readonly List<Chamado> Amostra =
    [
        new(1, Jun, "WhatsApp", "Entrega atrasada", "Ana",   "Resolvido",    30,   2),
        new(2, Jun, "Telefone", "Elogio",           "Ana",   "Resolvido",    2,    5),
        new(3, Jul, "WhatsApp", "Entrega atrasada", "Bruno", "Reaberto",     40,   1),
        new(4, Jul, "E-mail",   "Elogio",           "Bruno", "Resolvido",    6,    null), // não respondeu
        new(5, Jul, "WhatsApp", "Entrega atrasada", "Bruno", "Em andamento", null, null),
    ];

    [Fact]
    public void Gerais_calcula_indicadores_da_amostra()
    {
        var g = Indicadores.Gerais(Amostra);

        Assert.Equal(5, g.Total);
        Assert.Equal(1, g.EmAndamento);
        Assert.Equal(19.5, g.TempoMedioHoras, 3);      // (30 + 2 + 40 + 6) / 4
        Assert.Equal(50, g.PctNoSla, 3);               // 2 de 4 finalizados em até 24h
        Assert.Equal(60, g.PctRespondeuPesquisa, 3);   // 3 de 5 deram nota
        Assert.Equal(100.0 / 3, g.Csat, 3);            // 1 nota >= 4 entre 3 notas
        Assert.Equal(20, g.PctReabertura, 3);          // 1 de 5
    }

    [Fact]
    public void Csat_ignora_quem_nao_respondeu_a_pesquisa()
    {
        var elogios = Indicadores.PorGrupo(Amostra, c => c.Categoria).Single(l => l.Grupo == "Elogio");

        // dois elogios finalizados, só um com nota (5): CSAT 100%, e não 50%
        Assert.Equal(2, elogios.Chamados);
        Assert.Equal(100, elogios.Csat, 3);
    }

    [Fact]
    public void PorGrupo_desconsidera_chamados_em_andamento()
    {
        var entregas = Indicadores.PorGrupo(Amostra, c => c.Categoria).Single(l => l.Grupo == "Entrega atrasada");

        Assert.Equal(2, entregas.Chamados);
        Assert.Equal(35, entregas.TempoMedioHoras, 3);
        Assert.Equal(0, entregas.PctNoSla, 3);
    }

    [Fact]
    public void Sla_maior_muda_o_resultado()
    {
        Assert.Equal(50, Indicadores.Gerais(Amostra, slaHoras: 24).PctNoSla, 3);
        Assert.Equal(100, Indicadores.Gerais(Amostra, slaHoras: 48).PctNoSla, 3);
    }

    [Fact]
    public void PorMes_agrupa_em_ordem_cronologica()
    {
        var meses = Indicadores.PorMes(Amostra);

        Assert.Equal(new[] { "06/2026", "07/2026" }, meses.Select(m => m.Mes));
        Assert.Equal(new[] { 2, 3 }, meses.Select(m => m.Chamados));
    }

    [Fact]
    public void Ofensores_traz_so_categorias_com_menos_da_metade_no_sla()
    {
        var ofensores = Indicadores.Ofensores(Amostra);

        Assert.Equal("Entrega atrasada", Assert.Single(ofensores).Grupo);
    }

    [Fact]
    public void Gerais_sem_chamados_lanca_erro()
    {
        Assert.Throws<ArgumentException>(() => Indicadores.Gerais([]));
    }
}
