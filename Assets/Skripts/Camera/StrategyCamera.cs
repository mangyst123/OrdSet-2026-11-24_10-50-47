using UnityEngine;
using UnityEngine.InputSystem;

public class StrategyCamera : MonoBehaviour {
    [Header("Настройки движения (WASD)")]
    public float moveSpeed = 20f;
    public Vector2 mapBounds = new Vector2(50f, 50f);

    [Header("Настройки перетаскивания (ПКМ)")]
    public float dragSpeed = 0.05f; // Скорость перетаскивания (обычно маленькая, т.к. дельта в пикселях)

    [Header("Настройки зума")]
    public float zoomSpeed = 5f;
    public float minZoom = 2f;
    public float maxZoom = 20f;

    private CameraControls controls;
    private Vector2 moveInput;
    private float zoomInput;
    private Vector2 dragDelta;
    private bool isDragging;

    void Awake() {
        controls = new CameraControls();
    }

    void OnEnable() {
        controls.Camera.Enable();
    }

    void OnDisable() {
        controls.Camera.Disable();
    }

    void FixedUpdate() {
        // 1. Считываем все значения
        moveInput = controls.Camera.Move.ReadValue<Vector2>();
        zoomInput = controls.Camera.Zoom.ReadValue<float>();
        dragDelta = controls.Camera.DragDelta.ReadValue<Vector2>();

        // Проверяем, зажата ли правая кнопка мыши
        isDragging = controls.Camera.RightClick.IsPressed();

        if (controls.Camera.Move.IsPressed()) 
            MoveCamera();
        if (controls.Camera.Zoom.IsPressed())
            HandleZoom();
        if (isDragging) 
            HandleDrag();
        
    }

    void MoveCamera() {
        Vector3 direction = new Vector3(moveInput.x, moveInput.y, 0);
        transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
        //ClampPosition();
    }

    void HandleDrag() {
        if (isDragging) {
            // Важный момент: чтобы карта двигалась "за мышкой", 
            // камеру нужно двигать в ПРОТИВОПОЛОЖНУЮ сторону от движения мыши.
            // Поэтому ставим минус перед dragDelta.
            Vector3 dragDirection = new Vector3(-dragDelta.x, -dragDelta.y, 0);

            // Здесь Time.deltaTime обычно не нужен, так как Delta уже зависит от частоты кадров,
            // но dragSpeed помогает настроить чувствительность.
            transform.Translate(dragDirection * dragSpeed, Space.World);

            //ClampPosition();
        }
    }

    void HandleZoom() {
        if (zoomInput != 0) {
            Camera cam = GetComponent<Camera>();

            if (cam.orthographic) {
                // Для 2D Ортографической камеры
                cam.orthographicSize -= zoomInput * zoomSpeed * Time.deltaTime;
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
            }
            else {
                // Для Перспективной камеры (движение по Z)
                Vector3 pos = transform.position;
                pos.z += zoomInput * zoomSpeed * Time.deltaTime;
                pos.z = Mathf.Clamp(pos.z, minZoom, maxZoom);
                transform.position = pos;
            }
        }
    }
}
