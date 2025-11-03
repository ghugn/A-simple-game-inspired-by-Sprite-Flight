using UnityEngine;
using UnityEngine.UI; // Cần có để làm việc với Button

[RequireComponent(typeof(Button))] // Tự động yêu cầu phải có component Button
public class UIButtonSound : MonoBehaviour
{
    private Button button;

    void Start()
    {
        // Lấy component Button trên cùng một GameObject
        button = GetComponent<Button>();

        // Thêm một "hành động" (listener) vào sự kiện OnClick của nút
        // Khi nút được bấm, nó sẽ tự động gọi đến hàm PlaySound
        button.onClick.AddListener(PlaySound);
    }

    void PlaySound()
    {
        // Gọi đến AudioManager để phát âm thanh click
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClickSound();
        }
    }
}