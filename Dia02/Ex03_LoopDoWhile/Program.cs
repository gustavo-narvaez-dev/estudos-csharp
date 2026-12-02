int tentativas = 0;
bool conectado = false;

do // faça enquanto conectado for false, saia do loop quando concetado for true
{
    tentativas += 1;
    Console.WriteLine($"{tentativas}° tentativa");

    if (tentativas == 3) // regra de negocio: apos 3 tentativas deve ser conectado
    {
        conectado = true;
    }

} while (!conectado);
    
Console.WriteLine("Conectado com sucesso após 3 tentativas!");