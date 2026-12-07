using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour {
    /// <summary>
    ///  Отвечает исключительно за коллекцию выделенных объектов, добавление, удаление и очистку.
    /// </summary>
    private readonly HashSet<SelectableItem> _selectedItems = new();

    public IReadOnlyCollection<SelectableItem> SelectedItems => _selectedItems;

    public void SelectSingle(SelectableItem item) {
        ClearSelection();
        AddToSelection(item);
    }

    public void ToggleSelection(SelectableItem item) {
        if (_selectedItems.Contains(item)) {
            RemoveFromSelection(item);
        }
        else {
            AddToSelection(item);
        }
    }

    public void AddToSelection(SelectableItem item) {
        if (item == null || !_selectedItems.Add(item)) return;
        item.Select();
    }

    public void RemoveFromSelection(SelectableItem item) {
        if (item == null || !_selectedItems.Remove(item)) return;
        item.Deselect();
    }

    public void ClearSelection() {
        foreach (SelectableItem item in _selectedItems) {
            item.Deselect();
        }
        _selectedItems.Clear();
    }
}
