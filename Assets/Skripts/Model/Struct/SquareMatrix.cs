using System.Collections.Generic;

public class SquareMatrix {
    ///**********************************************************
    ///
    ///     Вспомогательный класс для манипуляций с матрицей
    /// 
    ///************************************************************
    ///
    ///             Реализован функционал:
    /// 
    /// ^ Хранение самой матрицы;
    /// 
    /// * this[int, int] (индексатор) -- Читает или записывает числовое значение 
    ///     в ячейку по индексам строки и столбца
    /// * Expand() -- Увеличивает размер матрицы на 1 строку и 1 столбец, 
    ///     заполняя новые ячейки нулями
    /// * RemoveAt(int) -- Удаляет строку и столбец по указанному индексу 
    ///     со сдвигом остальных элементов
    /// * ClearAndResize(int) -- Очищает текущую матрицу и создает новую 
    ///     квадратную нулевую матрицу заданного размера
    private readonly List<List<float>> _data = new();

    public int Size => _data.Count;
    public IReadOnlyList<IReadOnlyList<float>> GetData => _data;

    public float this[int row, int col] {
        /// Перегрузка оператора [] для списка списков чисел
        get => _data[row][col];
        set => _data[row][col] = value;
    }

    public void Expand() {
        /// Расширение  то есть добавление новой строки и столбца
        foreach (var row in _data)
            row.Add(0f);

        var newRow = new List<float>(_data.Count + 1);
        for (int i = 0; i <= _data.Count; i++)
            newRow.Add(0f);

        _data.Add(newRow);
    }

    public void RemoveAt(int index) {
        /// Удаление строки и столбца на index позиции
        /// т е удаление одного элемента
        _data.RemoveAt(index);
        foreach (var row in _data)
            row.RemoveAt(index);
    }

    public void ClearAndResize(int newSize) {
        /// Создание новой матрицы
        _data.Clear();
        for (int i = 0; i < newSize; i++) {
            var row = new List<float>(newSize);
            for (int j = 0; j < newSize; j++)
                row.Add(0f);
            _data.Add(row);
        }
    }
}
