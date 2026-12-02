int[] temperaturas = {22, 31, 30, 28, 29, 15, 16, -4, 0, 35, 19};

foreach (int temperatua in temperaturas)
{
    if (temperatua >= 30) 
    {
        Console.WriteLine($"{temperatua}°C - Alerta de calor");
    }
    else if (temperatua <= 15) 
    {
        Console.WriteLine($"{temperatua}°C - Alerta de frio");
    }
    else
    {
        Console.WriteLine($"{temperatua}°C - Normal");
    }
}