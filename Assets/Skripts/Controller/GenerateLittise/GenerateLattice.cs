using System;
using System.Collections.Generic;
using System.Linq;

public static class GenerateLattise 
{
    static long LinqFactorial(int n) =>
        n == 0 ? 1 : Enumerable.Range(1, n).Aggregate(1L, (acc, x) => acc * x);
    private static float[][] CreateLatticeMatrix(int n) {
        if (n < 1)
            throw new ArgumentException("Число элементов должно быть не меньше 1.", nameof(n));

        // Частный случай: решётка из 1 элемента
        if (n == 1)
            return new float[1][] { new float[1] { 1 } };

        float[][] resultMatrix = new float[n][];
        for (int i = 0; i < n; i++) 
            resultMatrix[i] = new float[n];
        
        for (int i = 0; i < n; i++) {
            resultMatrix[i][i] = 1;
            for (int j = i+1; j < n; j++) {
                float ranValue = (float)(LinqFactorial(j-i)*2);
                resultMatrix[i][j] = ranValue;
                resultMatrix[j][i] = (float)-ranValue;
            }
        }

        return resultMatrix;
    }
    private static List<string> CreateNameLattice(int order) {
        List<string> names = new ();
        for (int i = 0; i < order; i++) 
            names.Add($"{i}");
        return names;
        
    }
    public static (List<string>, float[][]) GetRandomLattice(int order) {
        return (
            CreateNameLattice(order),
            //CreateRandomLatticeMatrix(order),
            CreateLatticeMatrix(order)
            );
    }

}
