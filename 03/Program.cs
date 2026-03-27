int[] vetor = new int[8];

for (int i = 0; i < 8; i++)
{
    vetor[i] = int.Parse(Console.ReadLine());
}

Console.Write("Digite valor: ");
int valor = int.Parse(Console.ReadLine());
bool encontrou = false;

for (int i = 0; i < 8; i++)
{
    if (vetor[i] == valor)
    {
        Console.WriteLine("Posição: " + i);
        encontrou = true;
    }
}

if (!encontrou)
    Console.WriteLine("O número não se encontra no vetor");