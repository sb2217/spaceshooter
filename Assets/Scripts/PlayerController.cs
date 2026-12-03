using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;

    private Camera mainCamera;
    private Rigidbody2D rb;
    private Vector2 mousePosition;

    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        float x = Mathf.Clamp(worldPosition.x, minX, maxX);
        float y = Mathf.Clamp(worldPosition.y, minY, maxY);

        mousePosition = new Vector2(x, y);
    }

    void FixedUpdate()
    {
        rb.MovePosition(mousePosition);
    }
}
