using System.Collections.Generic;

public static class AntisimmetrykCheck {
    /// Является ли матрица анти-симметричной
    /// Для этого смотрим противоположные позиции 
    /// если они противоположние то матрица Антисиметрична
    public static bool IsAntiSemmetrikMatrix(IReadOnlyList<IReadOnlyList<float>> orderMatrix) {
        for (int i = 0; i < orderMatrix.Count; i++)
            for (int j = i + 1; j < orderMatrix.Count; j++)
                if (orderMatrix[i][j] != -orderMatrix[j][i])
                    return false;
        return true;
    }
}

