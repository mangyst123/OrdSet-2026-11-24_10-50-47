using System;
using System.Collections.Generic;

public class OrderSetInMatrix {
    private readonly List<string> _elementNames = new();
    private readonly SquareMatrix _matrix = new();

    public OrderSetInMatrix() { }

    public OrderSetInMatrix(IEnumerable<string> elementNames, float[][] relationMatrix) {
        _elementNames.AddRange(elementNames);
        SetListRelations(relationMatrix);
    }

    public OrderSetInMatrix((IEnumerable<string> Names, float[][] Matrix) item)
        : this(item.Names, item.Matrix) { }

    public IReadOnlyList<string> ElementNames => _elementNames;
    public IReadOnlyList<IReadOnlyList<float>> RelationMatrix => _matrix.GetData;
    public int Count => _elementNames.Count;

    /// <summary>
    /// Проверяет наличие элемента с указанным именем в множестве.
    /// </summary>
    public bool ContainsElement(string elementName) =>
        _elementNames.Contains(elementName);

    /// <summary>
    /// Возвращает числовой индекс элемента в списке или -1, если элемент не найден.
    /// </summary>
    public int GetElementIndex(string elementName) =>
        _elementNames.IndexOf(elementName);

    /// <summary>
    /// Добавляет новый уникальный элемент и расширяет матрицу связей нулями.
    /// </summary>
    public bool AddElement(string elementName) {
        if (string.IsNullOrWhiteSpace(elementName) || _elementNames.Contains(elementName))
            return false;

        _elementNames.Add(elementName);
        _matrix.Expand();
        return true;
    }

    /// <summary>
    /// Пакетно добавляет несколько элементов в множество.
    /// </summary>
    public void AddElements(IEnumerable<string> elementNames) {
        foreach (string name in elementNames)
            AddElement(name);
    }

    /// <summary>
    /// Удаляет элемент по имени и вырезает его строку и столбец из матрицы.
    /// </summary>
    public bool RemoveElement(string elementName) {
        int index = GetElementIndex(elementName);
        if (index < 0)
            return false;

        _elementNames.RemoveAt(index);
        _matrix.RemoveAt(index);
        return true;
    }

    /// <summary>
    /// Пакетно удаляет несколько элементов из множества.
    /// </summary>
    public void RemoveElements(IEnumerable<string> elementNames) {
        foreach (string name in elementNames)
            RemoveElement(name);
    }

    /// <summary>
    /// Создает направленную связь с заданным весом, если связи еще нет (при весе 0 удаляет её).
    /// Если weight > 0, то firstElement меньше secondElement.
    /// </summary>
    public bool SetRelation(string firstElement, string secondElement, float weight = 1f) {
        if (Math.Abs(weight) < float.Epsilon)
            return RemoveRelation(firstElement, secondElement);

        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0 || firstIndex == secondIndex)
            return false;

        if (Math.Abs(_matrix[firstIndex, secondIndex]) > float.Epsilon)
            return false;

        _matrix[firstIndex, secondIndex] = weight;
        _matrix[secondIndex, firstIndex] = -weight;
        return true;
    }

    /// <summary>
    /// Принудительно перезаписывает вес связи между элементами (при весе 0 удаляет связь).
    /// </summary>
    public bool UpdateRelationWeight(string firstElement, string secondElement, float newWeight) {
        if (Math.Abs(newWeight) < float.Epsilon)
            return RemoveRelation(firstElement, secondElement);

        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0 || firstIndex == secondIndex)
            return false;

        _matrix[firstIndex, secondIndex] = newWeight;
        _matrix[secondIndex, firstIndex] = -newWeight;
        return true;
    }

    /// <summary>
    /// Удаляет связь между двумя элементами, обнуляя соответствующие ячейки матрицы.
    /// </summary>
    public bool RemoveRelation(string firstElement, string secondElement) {
        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0)
            return false;

        if (Math.Abs(_matrix[firstIndex, secondIndex]) < float.Epsilon)
            return false;

        _matrix[firstIndex, secondIndex] = 0f;
        _matrix[secondIndex, firstIndex] = 0f;
        return true;
    }

    /// <summary>
    /// Возвращает текущий вес связи между двумя элементами или 0, если связи нет.
    /// </summary>
    public float GetRelationWeight(string firstElement, string secondElement) {
        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0)
            return 0f;

        return _matrix[firstIndex, secondIndex];
    }

    /// <summary>
    /// Проверяет, существует ли ненулевая связь между двумя элементами.
    /// </summary>
    public bool HasRelation(string firstElement, string secondElement) =>
        Math.Abs(GetRelationWeight(firstElement, secondElement)) > float.Epsilon;

    /// <summary>
    /// Заполняет матрицу связей из двумерного массива с сохранением симметрии знаков.
    /// </summary>
    public void SetListRelations(float[][] matrix) {
        if (matrix.Length != _elementNames.Count)
            throw new ArgumentException("Размер матрицы должен совпадать с количеством элементов.");

        _matrix.ClearAndResize(matrix.Length);

        for (int i = 0; i < matrix.Length; i++) {
            if (matrix[i].Length != matrix.Length)
                throw new ArgumentException("Входная матрица должна быть квадратной.");

            for (int j = i + 1; j < matrix.Length; j++) {
                float value = Math.Abs(matrix[i][j]) > float.Epsilon
                    ? matrix[i][j]
                    : -matrix[j][i];

                _matrix[i, j] = value;
                _matrix[j, i] = -value;
            }
        }
    }

    /// <summary>
    /// Возвращает список всех направленных пар от меньшего элемента к большему (где вес > 0).
    /// </summary>
    public List<(string Lower, string Higher, float Weight)> GetAllPositiveRelations() {
        var relations = new List<(string Lower, string Higher, float Weight)>();

        for (int row = 0; row < _matrix.Size; row++) {
            for (int col = 0; col < _matrix.Size; col++) {
                float weight = _matrix[row, col];
                if (weight > float.Epsilon)
                    relations.Add((_elementNames[row], _elementNames[col], weight));
            }
        }

        return relations;
    }
}
