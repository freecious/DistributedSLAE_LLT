using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Loading matrix...");
        var (A, b) = MatrixLoader.Load("matrix.json");

        Console.WriteLine("Starting LLT distributed decomposition...");

        MasterNode master = new MasterNode(A, workerCount: 4);

        Stopwatch sw = Stopwatch.StartNew();
        double[][] L = await master.ComputeLLT();
        double[] xLLT = LLTSolver.Solve(L, b);
        sw.Stop();

        Console.WriteLine($"LLT Distributed Time: {sw.ElapsedMilliseconds} ms");

        double[][] copyA = Clone(A);
        double[] copyB = (double[])b.Clone();

        sw.Restart();
        double[] xGauss = GaussSolver.Solve(copyA, copyB);
        sw.Stop();

        Console.WriteLine($"Gauss Time: {sw.ElapsedMilliseconds} ms");

        Console.WriteLine("\nComparing results...");
        for (int i = 0; i < Math.Min(5, xLLT.Length); i++)
            Console.WriteLine($"xLLT[{i}] = {xLLT[i]},  xGauss[{i}] = {xGauss[i]}");

        Console.WriteLine("\nDone!");
    }

    static double[][] Clone(double[][] A)
    {
        int n = A.Length;
        double[][] result = new double[n][];
        for (int i = 0; i < n; i++)
            result[i] = (double[])A[i].Clone();

        return result;
    }
}