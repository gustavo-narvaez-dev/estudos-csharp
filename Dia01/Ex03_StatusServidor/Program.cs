float usoCPU = -1.17f; //simula o uso da CPU em porcentagem

if (usoCPU < 0 || usoCPU > 100)
{
    Console.WriteLine($"ERRO!!! O valor de uso da CPU deve estar obrigatoriamente entre 0% e 100%\nValor atual incorreto: {usoCPU}%");
}
else if (usoCPU < 50)
{
    Console.WriteLine($"Servidor normal.\nSua CPU está com {usoCPU}% de uso.");
}
else if (usoCPU <= 80)
{
    Console.WriteLine($"Alerta: uso moderado!\nSua CPU está com {usoCPU}% de uso.");
}
else
{
    Console.WriteLine($"ALERTA MÁXIMO DE SOBRECARGA!!!\nSua CPU está com {usoCPU}% de uso!");
}
