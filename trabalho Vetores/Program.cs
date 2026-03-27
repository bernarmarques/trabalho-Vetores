int[] vetor = new int[10];
int soma = 0;

for (int i = 0; i < 10; i++)
{
    vetor[i] = int.Parse(Console.ReadLine());
    soma += vetor[i];
}

Console.WriteLine("Soma: " + soma);