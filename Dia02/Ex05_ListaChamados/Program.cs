List<string> chamados = new List<string>();

chamados.Add("Impressora");
chamados.Add("Rede");
chamados.Add("Monitor");
chamados.Add("Teclado");


Console.WriteLine("Total de chamados na fila para suporte técnico: " + chamados.Count());
Console.WriteLine("Sendo eles:\n");
foreach (string chamado in chamados)
{
    Console.WriteLine($"- {chamado}");
}


// simulando que o chamado da impressora foi resolvido
chamados.Remove("Impressora");
Console.WriteLine("\nChamado da impressora resolvido!\n");


Console.WriteLine("Novo total de chamados na fila para suporte técnico: " + chamados.Count());
Console.WriteLine("Nova lista de chamados:\n");
foreach (string chamado in chamados)
{
    Console.WriteLine($"- {chamado}");
} 