using UnityEngine;

public class FarmCameraController : MonoBehaviour
{
    [Header("Drag")]
    public float dragSpeed = 0.01f;

    [Header("Zoom")]
    public Camera cam;
    public float zoomSpeed = 5f;
    public float minZoom = 4f;
    public float maxZoom = 10f;

    [Header("Map Limit")]
    public Vector2 minLimit;
    public Vector2 maxLimit;

    private Vector3 lastMousePos;

    void Update()
    {
        HandleDrag();
        HandleZoom();
    }

    void HandleDrag()
    {
        if (Input.GetMouseButtonDown(1))
            lastMousePos = Input.mousePosition;

        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;

            Transform camTf = cam.transform;
            Vector3 right = camTf.right;
            Vector3 forward = Vector3.ProjectOnPlane(camTf.forward, Vector3.up).normalized;

            Vector3 move =
                (-right * delta.x + -forward * delta.y) * dragSpeed;

            transform.position += move;
            ClampPosition();

            lastMousePos = Input.mousePosition;
        }
    }

    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll == 0) return;

        cam.orthographicSize -= scroll * zoomSpeed;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minLimit.x, maxLimit.x);
        pos.z = Mathf.Clamp(pos.z, minLimit.y, maxLimit.y);
        transform.position = pos;
    }
}
