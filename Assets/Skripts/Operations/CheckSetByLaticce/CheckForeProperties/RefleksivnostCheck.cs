using System.Collections.Generic;

public static class RefleksivnostCheck{
    /// Рефлексивная, если на главной диагонали стоят 1
    public static bool IsRefleksivMatrix(IReadOnlyList<IReadOnlyList<float>> orderMatrix) {
        for (int i = 0; i < orderMatrix.Count; i++)
            if (orderMatrix[i][i] != 1)
                return false;
        return true;
    }
}
