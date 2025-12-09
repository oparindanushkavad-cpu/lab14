using System;

Console.WriteLine("Введите размеры матрицы n x m (через пробел):");
string[] sizes = Console.ReadLine().Split(' ');
int n = int.Parse(sizes[0]);
int m = int.Parse(sizes[1]);

double[,] matrix = new double[n, m];

Console.WriteLine("Введите элементы матрицы построчно (через пробел):");
for (int i = 0; i < n; i++)
{
    string[] rowInput = Console.ReadLine().Split(' ');
    for (int j = 0; j < m; j++)
    {
        matrix[i, j] = double.Parse(rowInput[j]);
    }
}
double[] rowSums = new double[n];
for (int i = 0; i < n; i++)
{
    double sum = 0;
    for (int j = 0; j < m; j++)
    {
        sum += Math.Abs(matrix[i, j]);
    }
    rowSums[i] = sum;
}
double normM = rowSums[0];
for (int i = 1; i < n; i++)
{
    if (rowSums[i] > normM)
        normM = rowSums[i];
}
double[] colSums = new double[m];
for (int j = 0; j < m; j++)
{
    double sum = 0;
    for (int i = 0; i < n; i++)
    {
        sum += Math.Abs(matrix[i, j]);
    }
    colSums[j] = sum;
}
double normL = colSums[0];
for (int j = 1; j < m; j++)
{
    if (colSums[j] > normL)
        normL = colSums[j];
}

Console.WriteLine($"\nНорма ||A||_m (максимум сумм по строкам): {normM}");
Console.WriteLine($"Норма ||A||_l (максимум сумм по столбцам): {normL}");