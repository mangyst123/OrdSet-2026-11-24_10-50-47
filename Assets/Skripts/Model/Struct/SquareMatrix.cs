using System.Collections.Generic;

public class SquareMatrix {
    private readonly List<List<float>> _data = new();

    public int Size => _data.Count;
    public IReadOnlyList<IReadOnlyList<float>> GetData => _data;

    /// <summary>
    /// Читает или записывает числовое значение в ячейку по индексам строки и столбца.
    /// </summary>
    public float this[int row, int col] {
        get => _data[row][col];
        set => _data[row][col] = value;
    }

    /// <summary>
    /// Увеличивает размер матрицы на 1 строку и 1 столбец, заполняя новые ячейки нулями.
    /// </summary>
    public void Expand() {
        foreach (var row in _data)
            row.Add(0f);

        int newSize = _data.Count + 1;
        var newRow = new List<float>(newSize);
        for (int i = 0; i < newSize; i++)
            newRow.Add(0f);

        _data.Add(newRow);
    }

    /// <summary>
    /// Удаляет строку и столбец по указанному индексу со сдвигом остальных элементов.
    /// </summary>
    public void RemoveAt(int index) {
        _data.RemoveAt(index);
        foreach (var row in _data)
            row.RemoveAt(index);
    }

    /// <summary>
    /// Очищает текущую матрицу и создает новую квадратную нулевую матрицу заданного размера.
    /// </summary>
    public void ClearAndResize(int newSize) {
        _data.Clear();
        for (int i = 0; i < newSize; i++) {
            var row = new List<float>(newSize);
            for (int j = 0; j < newSize; j++)
                row.Add(0f);
            _data.Add(row);
        }
    }
}
