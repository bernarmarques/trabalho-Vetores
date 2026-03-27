double[] salarios = new double[10];

for (int i = 0; i < 10; i++)
{
    salarios[i] = double.Parse(Console.ReadLine());
    salarios[i] *= 1.05;
}

for (int i = 0; i < 10; i++)
{
    Console.WriteLine(salarios[i]);
}