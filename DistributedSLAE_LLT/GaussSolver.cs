using System;

public static class GaussSolver
{
    public static double[] Solve(double[][] A, double[] b)
    {
        int n = b.Length;

        for (int col = 0; col < n; col++)
        {
            double diag = A[col][col];

            for (int j = col; j < n; j++)
                A[col][j] /= diag;

            b[col] /= diag;

            for (int i = col + 1; i < n; i++)
            {
                double factor = A[i][col];

                for (int j = col; j < n; j++)
                    A[i][j] -= factor * A[col][j];

                b[i] -= factor * b[col];
            }
        }

        double[] x = new double[n];

        for (int i = n - 1; i >= 0; i--)
        {
            double sum = b[i];
            for (int j = i + 1; j < n; j++)
                sum -= A[i][j] * x[j];

            x[i] = sum;
        }

        return x;
    }
}