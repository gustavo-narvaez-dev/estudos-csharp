int soma = 0;

for (int i = 1; i <= 10; i++) 
{
    Console.Write($"index: {i} | ");
    soma += i;
    Console.WriteLine($"Valor atual somatorio: {soma}");
}

Console.WriteLine("Total soma: " + soma); 