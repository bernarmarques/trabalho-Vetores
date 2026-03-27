int[] vetor = new int[10];

for (int i = 0; i < 10; i++)
{
    vetor[i] = int.Parse(Console.ReadLine());
}

// Troca
for (int i = 0; i < vetor.Length / 2; i++)
{
    int temp = vetor[i];
    vetor[i] = vetor[vetor.Length - 1 - i];
    vetor[vetor.Length - 1 - i] = temp;
}

for (int i = 0; i < 10; i++)
{
    Console.WriteLine(vetor[i]);
}