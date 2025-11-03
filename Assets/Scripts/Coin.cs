using UnityEngine;

public class Coin : MonoBehaviour
{
    public int scoreValue = 20; // Số điểm được cộng
    public float lifeTime = 7f;   // Thời gian tồn tại (giây)

    void Start()
    {
        // Ra lệnh cho đối tượng này tự hủy sau một khoảng thời gian
        Destroy(gameObject, lifeTime);
    }

    
    // Hàm này được gọi khi có một đối tượng khác đi vào trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem đối tượng va phải có phải là Player không
        if (other.CompareTag("Player"))
        {
            // Tìm GameManager và gọi hàm cộng điểm
            GameManager.instance.AddScore(scoreValue);
            AudioManager.Instance.PlaySFX("CoinPickup");
            
            // Phá hủy chính đồng coin này ngay lập tức
            Destroy(gameObject);
        }
    }
}