using UnityEngine;

public class ValueLine : MonoBehaviour
{
    [SerializeField] private float _value;

    public void SetValue(float value) => _value = value;
    public float GetValue() => _value;
}
