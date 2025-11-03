// FILE: Obstacle.cs (ĐÃ SỬA LỖI CS0120)
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Appearance")]
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    
    [Header("Movement")]
    public float baseSpeed = 5f; 

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Thiết lập kích thước ngẫu nhiên
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);

        // Đẩy ban đầu chỉ với tốc độ gốc
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        rb.linearVelocity = randomDirection * baseSpeed;
    }

    void FixedUpdate()
    {
        // SỬA LỖI Ở ĐÂY: Thêm ".instance"
        float targetSpeed = baseSpeed * GameManager.instance.speedMultiplier;

        // Điều chỉnh lại vận tốc để khớp với tốc độ mục tiêu
        rb.linearVelocity = rb.linearVelocity.normalized * targetSpeed;
    }
}