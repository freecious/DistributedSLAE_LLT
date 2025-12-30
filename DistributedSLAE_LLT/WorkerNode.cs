using System;
using System.Threading.Tasks;

public class WorkerNode
{
    private double[][] A;

    public WorkerNode(double[][] matrix)
    {
        A = matrix;
    }

    // Computes partial LLT column
    public Task<double[]> ComputeColumnAsync(int col)
    {
        return Task.Run(() =>
        {
            int n = A.Length;
            double[] result = new double[n];

            for (int i = col; i < n; i++)
            {
                double sum = A[i][col];
                for (int k = 0; k < col; k++)
                    sum -= A[i][k] * A[col][k];

                if (i == col)
                    result[i] = Math.Sqrt(sum);
                else
                    result[i] = sum / A[col][col];
            }

            return result;
        });
    }
}