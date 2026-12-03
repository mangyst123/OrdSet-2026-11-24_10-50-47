using System;
using UnityEngine;

public readonly struct NodeConnection : IEquatable<NodeConnection> {
    public GameObject LowerNode { get; }
    public GameObject HigherNode { get; }
    public float Weight { get; }

    public NodeConnection(GameObject lowerNode, GameObject higherNode, float weight) {
        LowerNode = lowerNode;
        HigherNode = higherNode;
        Weight = weight;
    }

    public bool Equals(NodeConnection other) =>
        LowerNode == other.LowerNode && HigherNode == other.HigherNode;
    

    public override bool Equals(object obj) =>
        obj is NodeConnection other && Equals(other);
    

    public override int GetHashCode() =>
        HashCode.Combine(LowerNode, HigherNode);
    
}
