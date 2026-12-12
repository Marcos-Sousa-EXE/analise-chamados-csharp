namespace AnaliseChamados;

/// <summary>Um chamado de SAC / pós-venda.</summary>
/// <param name="TempoResolucaoHoras">Vazio enquanto o chamado está em andamento.</param>
/// <param name="Nota">De 1 a 5. Vazio quando o cliente não respondeu a pesquisa.</param>
public record Chamado(
    int Id,
    DateTime DataAbertura,
    string Canal,
    string Categoria,
    string Agente,
    string Status,
    double? TempoResolucaoHoras,
    int? Nota)
{
    public bool EmAndamento => Status == "Em andamento";
}
