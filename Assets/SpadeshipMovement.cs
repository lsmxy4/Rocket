using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class SpadeshipMovement : MonoBehaviour
{
    public float followSpeed = 8f;

    public float leftLimit = -16f;
    public float rightLimit = 16f;
    public float bottomLimit = -4f;
    public float topLimit = 4f;
    private Rigidbody2D rb;
    private Camera mainCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    void FixedUpdate()
    {
        if (Mouse.current == null || mainCam == null)
            return;
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(
        new Vector3(mouseScreenPos.x, mouseScreenPos.y, -mainCam.transform.position.z)
        );
        float targetX = Mathf.Clamp(mouseWorldPos.x, leftLimit, rightLimit);
        float targetY = Mathf.Clamp(mouseWorldPos.y, bottomLimit, topLimit);
        Vector2 targetPosition = new Vector2(targetX, targetY);
        Vector2 newPosition = Vector2.Lerp(rb.position, targetPosition, followSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
