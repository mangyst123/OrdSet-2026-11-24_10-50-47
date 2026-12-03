using System;
using System.Collections.Generic;

public class OrderSetInMatrix {
    private readonly List<string> _elementNames = new();
    private List<List<float>> _relationMatrix = new();

    public OrderSetInMatrix(List<string> elementNames, float[][] relationMatrix ) {
        _elementNames = elementNames;
        SetListRelations(relationMatrix);
    }
    public OrderSetInMatrix((List<string>, float[][]) item) {
        _elementNames = item.Item1;
        SetListRelations(item.Item2);
    }

    public IReadOnlyList<string> ElementNames => _elementNames;
    public IReadOnlyList<List<float>> RelationMatrix => _relationMatrix;
    public int Count => _elementNames.Count;


    public bool ContainsElement(string elementName) =>
        /// Есть ли данный элемент в списке
        _elementNames.Contains(elementName);

    public int GetElementIndex(string elementName) =>
        /// Вернет индекс элемента в списке
        _elementNames.IndexOf(elementName);

    public bool AddElement(string elementName) {
        /// Добавляет элемент в упорядоченное множество
        // Если пустое имя или уже задано, то ничего возвращаем false
        if (string.IsNullOrWhiteSpace(elementName) || _elementNames.Contains(elementName))
            return false;

        _elementNames.Add(elementName);
        int newSize = _elementNames.Count;

        for (int i = 0; i < _relationMatrix.Count; i++)
            _relationMatrix[i].Add(0f);


        List<float> newRow = new(newSize);
        for (int i = 0; i < newSize; i++)

            newRow.Add(0f);
        _relationMatrix.Add(newRow);

        return true;
    }

    public bool RemoveElement(string elementName) {
        /// Удаляем элемент
        int index = _elementNames.IndexOf(elementName);
        if (index < 0)
            return false;

        _elementNames.RemoveAt(index);
        _relationMatrix.RemoveAt(index);

        for (int i = 0; i < _relationMatrix.Count; i++)
            _relationMatrix[i].RemoveAt(index);

        return true;
    }

    public void RemoveElements(IEnumerable<string> elementNames) {
        /// Удаляем список элементов
        foreach (string name in elementNames)
            RemoveElement(name);
    }
    public void AddElements(IEnumerable<string> elementNames) {
        /// Добавляем список элементов
        foreach (string name in elementNames)
            AddElement(name);
    }

    /// <summary>
    /// Устанавливает отношение порядка между элементами.
    /// Если weight > 0, то firstElement меньше secondElement.
    /// Если weight < 0, то firstElement больше secondElement.
    /// </summary>
    public bool SetRelation(string firstElement, string secondElement, float weight = 1f) {
        /// Задает связь между 2 элементами
        if (Math.Abs(weight) < float.Epsilon)
            return RemoveRelation(firstElement, secondElement);


        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0 || firstIndex == secondIndex)
            return false;


        // Если связь уже существует, не перезаписываем через метод добавления
        if (Math.Abs(_relationMatrix[firstIndex][secondIndex]) > float.Epsilon)
            return false;


        _relationMatrix[firstIndex][secondIndex] = weight;
        _relationMatrix[secondIndex][firstIndex] = -weight;
        return true;
    }

    public bool UpdateRelationWeight(string firstElement, string secondElement, float newWeight) {
        /// Обновляет значение связи
        if (Math.Abs(newWeight) < float.Epsilon)
            return RemoveRelation(firstElement, secondElement);

        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0 || firstIndex == secondIndex)
            return false;

        _relationMatrix[firstIndex][secondIndex] = newWeight;
        _relationMatrix[secondIndex][firstIndex] = -newWeight;
        return true;
    }

    public bool RemoveRelation(string firstElement, string secondElement) {
        /// Удаляет связь между 2 элементами т е ставит 0
        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0)
            return false;

        if (Math.Abs(_relationMatrix[firstIndex][secondIndex]) < float.Epsilon)
            return false;

        _relationMatrix[firstIndex][secondIndex] = 0f;
        _relationMatrix[secondIndex][firstIndex] = 0f;
        return true;
    }

    public float GetRelationWeight(string firstElement, string secondElement) {
        /// Возвращает виличину связи между 2 точками
        int firstIndex = GetElementIndex(firstElement);
        int secondIndex = GetElementIndex(secondElement);

        if (firstIndex < 0 || secondIndex < 0)
            return 0f;

        return _relationMatrix[firstIndex][secondIndex];
    }

    public bool HasRelation(string firstElement, string secondElement) =>
        /// Есть есть ли связь между обьектами
        Math.Abs(GetRelationWeight(firstElement, secondElement)) > float.Epsilon;

    private void ZeroRelationsMatrix(int sizeNxN) {
        for (int i = 0; i < sizeNxN; i++) {
            _relationMatrix.Add(new());
            for (int j = 0; j < sizeNxN; j++)
                _relationMatrix[i].Add(0f);
        }
    }
    public void SetListRelations(float[][] matrix) {

        ZeroRelationsMatrix(matrix.Length);

        for (int i = 0; i < matrix.Length; i++) {
            for (int j = i+1; j < matrix.Length; j++) {
                _relationMatrix[i][j] = matrix[i][j];
                _relationMatrix[j][i] = -matrix[j][i]; 
            }
        }
    }


    /// <summary>
    /// Возвращает все направленные пары от меньшего элемента к большему (где вес > 0).
    /// </summary>
    public List<(string Lower, string Higher, float Weight)> GetAllPositiveRelations() {
        List<(string Lower, string Higher, float Weight)> relations =
            new();

        for (int row = 0; row < _relationMatrix.Count; row++) {
            for (int col = 0; col < _relationMatrix[row].Count; col++) {
                float weight = _relationMatrix[row][col];
                if (weight > float.Epsilon)
                    relations.Add((_elementNames[row], _elementNames[col], weight));

            }
        }

        return relations;
    }
}
