using System;

public static class LLTSolver
{
    public static double[] Solve(double[][] L, double[] b)
    {
        int n = b.Length;

        double[] y = new double[n];
        double[] x = new double[n];

        for (int i = 0; i < n; i++)
        {
            double sum = b[i];
            for (int k = 0; k < i; k++)
                sum -= L[i][k] * y[k];

            y[i] = sum / L[i][i];
        }

        for (int i = n - 1; i >= 0; i--)
        {
            double sum = y[i];
            for (int k = i + 1; k < n; k++)
                sum -= L[k][i] * x[k];

            x[i] = sum / L[i][i];
        }

        return x;
    }
}