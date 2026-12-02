int progresso = 0;

while (progresso <= 100)
{
    Console.WriteLine($"Baixando: {progresso}%");
    progresso += 20;
}

Console.WriteLine("\nDownload concluído!");