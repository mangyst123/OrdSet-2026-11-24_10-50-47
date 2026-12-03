using System;
using System.Collections.Generic;
using UnityEngine;

public class GraphStorage : MonoBehaviour {
    public event Action OnGraphChanged;

    [SerializeField] private GameObject _nodePrefab;
    [SerializeField] private Vector2 _startPosition;
    [SerializeField] private Parser _data;

    private OrderSetInMatrix _ordSet;
    private readonly Dictionary<string, GameObject> _nodeObjects = new();
    private readonly List<KeyValuePair<GameObject, GameObject>> _connections = new();

    public IReadOnlyDictionary<string, GameObject> NodeObjects => _nodeObjects;
    public IReadOnlyList<KeyValuePair<GameObject, GameObject>> Connections => _connections;

    private void Start() =>
        _ordSet = _data.GetMatrixOrderSetByFile();
    

    public GameObject CreateNode(string name, Vector2 position) {
        if (_nodeObjects.ContainsKey(name)) 
            return _nodeObjects[name];

        // 1. Добавляем элемент в математическую матрицу
        _ordSet.AddElement(name); 

        // 2. Создаем визуальный объект на сцене
        GameObject newNode = Instantiate(_nodePrefab, position, Quaternion.identity, transform);
        newNode.name = name;
        _nodeObjects.Add(name, newNode);

        OnGraphChanged?.Invoke();
        return newNode;
    }

    public void RemoveNode(string name) {
        /// Удаляем узел
        if (!_nodeObjects.TryGetValue(name, out GameObject nodeToRemove)) 
            return;

        // 1. Удаляем все связи, в которых участвовал этот объект
        _connections.RemoveAll(pair => pair.Key == nodeToRemove || pair.Value == nodeToRemove);

        // 2. Удаляем из матрицы и словаря
        _ordSet.RemoveElement(name);
        _nodeObjects.Remove(name);
        Destroy(nodeToRemove);

        OnGraphChanged?.Invoke();
    }

    public void AddConnection(string fromName, string toName, float weight = 1f) {
        if (!_nodeObjects.TryGetValue(fromName, out GameObject fromNode) ||
            !_nodeObjects.TryGetValue(toName, out GameObject toNode)) 
            return;
        
        var newPair = new KeyValuePair<GameObject, GameObject>(fromNode, toNode);
        if (_connections.Contains(newPair)) 
            return;

        _ordSet.SetRelation(fromName, toName, weight);
        _connections.Add(newPair);

        OnGraphChanged?.Invoke();
    }
}
