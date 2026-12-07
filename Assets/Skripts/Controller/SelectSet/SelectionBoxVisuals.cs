using UnityEngine;

public class SelectionBoxVisuals : MonoBehaviour {
    [SerializeField] private RectTransform _selectionBoxRect;

    private void Awake() {
        Hide();
    }

    public void Show() {
        if (_selectionBoxRect != null) {
            _selectionBoxRect.gameObject.SetActive(true);
        }
    }

    public void Hide() {
        if (_selectionBoxRect != null) {
            _selectionBoxRect.gameObject.SetActive(false);
        }
    }

    public void UpdateBox(Vector2 startScreenPos, Vector2 currentScreenPos) {
        if (_selectionBoxRect == null) return;

        Vector2 lowerLeft = new(
            Mathf.Min(startScreenPos.x, currentScreenPos.x),
            Mathf.Min(startScreenPos.y, currentScreenPos.y)
        );

        Vector2 upperRight = new(
            Mathf.Max(startScreenPos.x, currentScreenPos.x),
            Mathf.Max(startScreenPos.y, currentScreenPos.y)
        );

        _selectionBoxRect.position = lowerLeft;
        _selectionBoxRect.sizeDelta = upperRight - lowerLeft;
    }
}
