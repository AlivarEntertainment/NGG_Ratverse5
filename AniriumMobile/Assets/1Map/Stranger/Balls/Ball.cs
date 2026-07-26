using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Ball : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float directionChangeInterval = 1.5f; // реже меняем направление

    private Rigidbody2D rb;
    private CircleCollider2D col;
    private SpriteRenderer spriteRenderer;

    private bool isCaptured = false;
    private int touchId = -1;

    private Color normalColor = Color.white;
    private Color capturedColor = Color.green;

    private float directionTimer;

    public float Radius => col.radius * transform.lossyScale.x;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init()
    {
        Vector2 direction = Random.insideUnitCircle.normalized;
        rb.velocity = direction * speed;
        isCaptured = false;
        touchId = -1;
        spriteRenderer.color = normalColor;
        directionTimer = Random.Range(0f, directionChangeInterval);
    }

    public void UpdateMovement()
    {
        // Не меняем направление, пока шарик захвачен
        if (isCaptured) return;

        directionTimer -= Time.deltaTime;
        if (directionTimer <= 0f)
        {
            Vector2 newDir = Random.insideUnitCircle.normalized;
            rb.velocity = newDir * speed;
            directionTimer = directionChangeInterval;
        }
    }

    public void PushFrom(Vector2 otherPos, float otherRadius, float pushForce)
    {
        Vector2 direction = (transform.position - (Vector3)otherPos).normalized;
        float distance = Vector2.Distance(transform.position, otherPos);
        float overlap = (Radius + otherRadius) - distance;
        if (overlap > 0)
        {
            Vector2 push = direction * (overlap * 0.5f + 0.01f);
            rb.MovePosition((Vector2)transform.position + push);
            rb.velocity += direction * pushForce * Time.deltaTime;
        }
    }

    public bool IsCaptured => isCaptured;

    public void Capture(int id)
    {
        isCaptured = true;
        touchId = id;
        spriteRenderer.color = capturedColor;
    }

    public void Release()
    {
        isCaptured = false;
        touchId = -1;
        spriteRenderer.color = normalColor;
    }

    // Проверка с допуском (1.3 радиуса)
    public bool IsPointInside(Vector3 worldPoint)
    {
        Vector2 localPoint = transform.InverseTransformPoint(worldPoint);
        float radius = col.radius * transform.lossyScale.x;
        return localPoint.magnitude < radius * 1.3f;
    }

    public int TouchId => touchId;
}