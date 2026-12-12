# Análise de Chamados de SAC em C#

![Testes](https://github.com/Marcos-Sousa-EXE/analise-chamados-csharp/actions/workflows/testes.yml/badge.svg)

Aplicação de console em **C# / .NET 8** que lê seis meses de chamados de **SAC / pós-venda de varejo** e calcula os indicadores que a liderança de atendimento acompanha: tempo médio de resolução, % dentro do SLA, CSAT, reabertura e evolução mês a mês.

É a mesma base e a mesma análise do projeto [analise-sac-varejo](https://github.com/Marcos-Sousa-EXE/analise-sac-varejo), feito em Python com Pandas. Aqui a lógica foi reescrita em C#, e um teste automatizado garante que os dois chegam aos mesmos números.

## O que demonstra

- Leitura e validação de CSV, com tratamento de campos vazios e mensagens de erro com o número da linha
- Modelagem com `record` e tipos anuláveis (`double?`, `int?`) para chamados em andamento ou sem avaliação
- Consultas com **LINQ** (`GroupBy`, `Where`, `Average`, `OrderBy`)
- Separação em camadas: leitura (`LeitorCsv`), regras de negócio (`Indicadores`) e apresentação (`Relatorio`)
- **Testes automatizados com xUnit**, rodando a cada envio pelo **GitHub Actions**
- Formatação em português com `CultureInfo("pt-BR")` e exportação de CSV que abre direto no Excel

## Como rodar

Requer o [.NET SDK](https://dotnet.microsoft.com/download) 8 ou superior.

```bash
dotnet run --project src/AnaliseChamados            # SLA padrão de 24h
dotnet run --project src/AnaliseChamados -- --sla 48
dotnet test                                         # roda os testes
```

## Exemplo de saída

```
=== INDICADORES GERAIS ===
Total de chamados....................... 1368
Em andamento............................ 33
Tempo médio de resolução (h)............ 17,9
Resolvidos dentro do SLA de 24h......... 70,9%
Responderam a pesquisa.................. 78,9%
CSAT (notas 4 e 5)...................... 55,2%
Nota média.............................. 3,58
Taxa de reabertura...................... 5,0%

=== POR AGENTE (chamados finalizados) ===
Agente                   Qtd   TMR (h)    % SLA   Nota   CSAT %
Ana Silva                278      14,4     81,3   3,82     64,7
Juliana Alves            247      16,6     73,7   3,66     58,3
Diego Rocha              265      17,5     71,3   3,66     58,5
Carlos Souza             265      23,4     56,6   3,39     47,1
Beatriz Lima             280      17,6     71,4   3,37     47,5

>> Ponto de atenção: 'Entrega atrasada' resolve só 40,1% no SLA (CSAT de 18,0%).
>> Ponto de atenção: 'Pagamento/Estorno' resolve só 40,1% no SLA (CSAT de 14,2%).
```

O resumo por agente também é salvo em `resumo_por_agente.csv`.

## Estrutura

```
├── dados/chamados_pos_venda.csv          # 1368 chamados fictícios (jun–nov/2026)
├── src/AnaliseChamados/
│   ├── Program.cs                        # ponto de entrada e argumentos
│   ├── Chamado.cs                        # modelo de dados
│   ├── LeitorCsv.cs                      # leitura e validação do CSV
│   ├── Indicadores.cs                    # TMR, SLA, CSAT, reabertura, rankings
│   └── Relatorio.cs                      # saída no console e exportação
├── tests/AnaliseChamados.Tests/          # testes com xUnit
└── .github/workflows/testes.yml          # roda os testes no GitHub Actions
```

> Os dados e nomes deste repositório são fictícios e servem apenas para demonstração.

## Autor

Marcos André Sousa Cardoso — [LinkedIn](https://www.linkedin.com/in/marcsou777) · [GitHub](https://github.com/Marcos-Sousa-EXE)
