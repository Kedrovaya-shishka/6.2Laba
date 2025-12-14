//Библиотека , Базовый уровень
//19
double[,] myMas = new double[7, 7];
Random rand = new Random();
for (int i = 0; i < myMas.GetLength(0); i++)
{
    for (int j = 0; j < myMas.GetLength(1); j++)
    {
        myMas[i, j] = rand.Next(-5, 10);
        Console.Write(myMas[i, j] + " ");
    }
    Console.WriteLine();
}
double res = ClassLibrary1.Class1.prodPosUnder(myMas);
Console.WriteLine();
Console.WriteLine($"Произведение: {res:F2}");