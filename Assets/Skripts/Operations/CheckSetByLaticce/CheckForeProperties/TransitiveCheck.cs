using System;
using System.Collections.Generic;

public static class TransitiveCheck {
    private static List<List<float>> CreateResultMatrix(
        IReadOnlyList<IReadOnlyList<float>> matrixA,
        IReadOnlyList<IReadOnlyList<float>> matrixB) {
        int size = matrixA.Count;

        if (matrixB.Count != size) 
            throw new ArgumentException("Обе матрицы должны быть квадратными одинакового порядка.");
        

        List<List<float>> result = new (size);
        for (int i = 0; i < size; i++) {
            if (matrixA[i].Count != size || matrixB[i].Count != size) 
                throw new ArgumentException("Обе матрицы должны быть квадратными порядка n.");

            List<float> row = new (size);
            for (int j = 0; j < size; j++) 
                row.Add(0f);
            
            result.Add(row);
        }

        return result;
    }

    private static List<List<float>> MultiplySquareMatrices(
        IReadOnlyList<IReadOnlyList<float>> matrixA,
        IReadOnlyList<IReadOnlyList<float>> matrixB) {
        int size = matrixA.Count;
        List<List<float>> result = CreateResultMatrix(matrixA, matrixB);

        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                float sum = 0f;
                for (int k = 0; k < size; k++) 
                    sum += matrixA[i][k] * matrixB[k][j];
                
                result[i][j] = sum;
            }
        }

        return result;
    }

    private static bool HaveSamePositivePositions(
        IReadOnlyList<IReadOnlyList<float>> squaredMatrix,
        IReadOnlyList<IReadOnlyList<float>> originMatrix) {
        int size = squaredMatrix.Count;

        for (int i = 0; i < size; i++) 
            for (int j = 0; j < size; j++) 
                if ((squaredMatrix[i][j] > 0f) && (originMatrix[i][j] < 0f)) 
                    return false;

        return true;
    }

    public static bool IsTransitiveMatrix(IReadOnlyList<IReadOnlyList<float>> orderMatrix) {
        if (orderMatrix == null) 
            throw new ArgumentNullException(nameof(orderMatrix));
        

        List<List<float>> squaredMatrix = MultiplySquareMatrices(orderMatrix, orderMatrix);
        return HaveSamePositivePositions(squaredMatrix, orderMatrix);
    }
}
