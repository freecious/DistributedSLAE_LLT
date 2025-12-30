using System;
using System.IO;
using System.Text.Json;

public class MatrixData
{
    public double[][] A { get; set; }
    public double[] b { get; set; }
}

public static class MatrixLoader
{
    public static (double[][], double[]) Load(string path)
    {
        string json = File.ReadAllText(path);
        var data = JsonSerializer.Deserialize<MatrixData>(json);
        return (data.A, data.b);
    }
}