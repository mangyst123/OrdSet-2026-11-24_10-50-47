using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SelectionManager))]
public class SelectionController : MonoBehaviour {
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _selectableLayer;
    [SerializeField] private SelectionBoxVisuals _boxVisuals;
    [SerializeField] private float _dragThreshold = 10f;

    private SelectionManager _selectionManager;
    private InputAction _clickAction;
    private InputAction _pointAction;
    private InputAction _shiftAction;

    private Vector2 _dragStartScreenPos;
    private bool _isDragging;

    private void Awake() {
        if (_mainCamera == null) {
            _mainCamera = Camera.main;
        }

        _selectionManager = GetComponent<SelectionManager>();

        _clickAction = new(type: InputActionType.Button, binding: "<Mouse>/leftButton");
        _pointAction = new(type: InputActionType.Value, binding: "<Mouse>/position");
        _shiftAction = new(type: InputActionType.Button, binding: "<Keyboard>/shift");
    }

    private void OnEnable() {
        _clickAction.Enable();
        _pointAction.Enable();
        _shiftAction.Enable();

        _clickAction.started += OnClickStarted;
        _clickAction.canceled += OnClickCanceled;
    }

    private void OnDisable() {
        _clickAction.started -= OnClickStarted;
        _clickAction.canceled -= OnClickCanceled;

        _clickAction.Disable();
        _pointAction.Disable();
        _shiftAction.Disable();
    }

    private void Update() {
        if (!_clickAction.IsPressed()) return;

        Vector2 currentScreenPos = _pointAction.ReadValue<Vector2>();

        if (!_isDragging && Vector2.Distance(_dragStartScreenPos, currentScreenPos) >= _dragThreshold) {
            _isDragging = true;
            _boxVisuals?.Show();
        }

        if (_isDragging) {
            _boxVisuals?.UpdateBox(_dragStartScreenPos, currentScreenPos);
        }
    }

    private void OnClickStarted(InputAction.CallbackContext context) {
        _dragStartScreenPos = _pointAction.ReadValue<Vector2>();
        _isDragging = false;
    }

    private void OnClickCanceled(InputAction.CallbackContext context) {
        Vector2 endScreenPos = _pointAction.ReadValue<Vector2>();
        bool isShiftPressed = _shiftAction.IsPressed();

        if (_isDragging) {
            _boxVisuals?.Hide();
            SelectObjectsInBox(_dragStartScreenPos, endScreenPos, isShiftPressed);
        }
        else {
            SelectSingleObjectAtPoint(endScreenPos, isShiftPressed);
        }

        _isDragging = false;
    }

    private void SelectSingleObjectAtPoint(Vector2 screenPos, bool isShiftPressed) {
        Vector2 worldPos = _mainCamera.ScreenToWorldPoint(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, Mathf.Infinity, _selectableLayer);

        if (hit.collider != null && hit.collider.TryGetComponent(out SelectableItem hitItem)) {
            if (isShiftPressed) {
                _selectionManager.ToggleSelection(hitItem);
            }
            else {
                _selectionManager.SelectSingle(hitItem);
            }
        }
        else if (!isShiftPressed) {
            _selectionManager.ClearSelection();
        }
    }

    private void SelectObjectsInBox(Vector2 startScreenPos, Vector2 endScreenPos, bool isShiftPressed) {
        if (!isShiftPressed) {
            _selectionManager.ClearSelection();
        }

        Vector2 startWorldPos = _mainCamera.ScreenToWorldPoint(startScreenPos);
        Vector2 endWorldPos = _mainCamera.ScreenToWorldPoint(endScreenPos);

        Collider2D[] colliders = Physics2D.OverlapAreaAll(startWorldPos, endWorldPos, _selectableLayer);

        foreach (Collider2D col in colliders) {
            if (col.TryGetComponent(out SelectableItem item)) {
                _selectionManager.AddToSelection(item);
            }
        }
    }
}
