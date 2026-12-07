using System;
using UnityEngine;

public class SelectableItem : MonoBehaviour {
    public event Action<bool> OnSelectionChanged;

    private bool _isSelected;
    public bool IsSelected => _isSelected;

    public void Select() {
        if (_isSelected) return;
        _isSelected = true;
        OnSelectionChanged?.Invoke(true);
    }

    public void Deselect() {
        if (!_isSelected) return;
        _isSelected = false;
        OnSelectionChanged?.Invoke(false);
    }
}
