using UnityEngine;

[RequireComponent(typeof(SelectableItem))]
[RequireComponent(typeof(SpriteRenderer))]
public class SelectionVisuals : MonoBehaviour {
    [SerializeField] private Color _selectedColor = Color.yellow;
    [SerializeField] private GameObject _selectionOutline; // Опционально: рамка выделения

    private SelectableItem _selectableItem;
    private SpriteRenderer _spriteRenderer;
    private Color _defaultColor;

    private void Awake() {
        _selectableItem = GetComponent<SelectableItem>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _defaultColor = _spriteRenderer.color;
    }

    private void OnEnable() {
        _selectableItem.OnSelectionChanged += UpdateVisuals;
    }

    private void OnDisable() {
        _selectableItem.OnSelectionChanged -= UpdateVisuals;
    }

    private void Start() {
        UpdateVisuals(_selectableItem.IsSelected);
    }

    private void UpdateVisuals(bool isSelected) {
        _spriteRenderer.color = isSelected ? _selectedColor : _defaultColor;

        if (_selectionOutline != null) {
            _selectionOutline.SetActive(isSelected);
        }
    }
}
