using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab; // Khuôn mẫu Coin để tạo ra
    public float spawnRate = 4f; // Thời gian giữa mỗi lần tạo (giây)

    private Camera mainCamera;
    private float screenWidth;
    private float screenHeight;

    void Start()
    {
        mainCamera = Camera.main;
        
        // Tính toán kích thước màn hình theo đơn vị của game
        screenHeight = mainCamera.orthographicSize;
        screenWidth = screenHeight * mainCamera.aspect;

        // Bắt đầu vòng lặp tạo coin
        InvokeRepeating("SpawnCoin", 2f, spawnRate);
    }

    void SpawnCoin()
    {
        // Tạo một vị trí ngẫu nhiên bên trong màn hình
        float randomX = Random.Range(-screenWidth * 0.7f, screenWidth * 0.7f);
        float randomY = Random.Range(-screenHeight * 0.7f, screenHeight * 0.7f);
        Vector2 spawnPosition = new Vector2(randomX, randomY);

        // Tạo ra một bản sao của coinPrefab tại vị trí đó
        Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
    }
}