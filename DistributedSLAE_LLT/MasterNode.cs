using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MasterNode
{
    private double[][] A;
    private List<WorkerNode> workers;

    public MasterNode(double[][] matrix, int workerCount)
    {
        A = matrix;
        workers = new List<WorkerNode>();

        for (int i = 0; i < workerCount; i++)
            workers.Add(new WorkerNode(A));
    }

    public async Task<double[][]> ComputeLLT()
    {
        int n = A.Length;
        double[][] L = new double[n][];

        for (int i = 0; i < n; i++)
            L[i] = new double[n];

        for (int col = 0; col < n; col++)
        {
            var worker = workers[col % workers.Count];
            double[] partial = await worker.ComputeColumnAsync(col);

            for (int row = col; row < n; row++)
                L[row][col] = partial[row];
        }

        return L;
    }
}