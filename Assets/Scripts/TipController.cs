using UnityEngine;
using TMPro; // BẮT BUỘC: Thêm thư viện này để dùng TextMeshPro
using System.Collections.Generic;

public class TipController : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("Kéo đối tượng TextMeshPro từ Hierarchy vào đây")]
    public TextMeshProUGUI tipTextDisplay;

    [Header("Timing Settings")]
    [Tooltip("Thời gian (giây) giữa mỗi lần đổi tip")]
    public float tipInterval = 5f;

    // Danh sách các mẹo bạn muốn hiển thị
    private List<string> tips = new List<string>
    {
        "Tip: About to collide? Press X!",
        "Tip: Be careful when collecting coins!. It can be tricky!",
        "Tip: The meteorites will get faster over time!",
        "Tip: The game doesn't have an end. Try your best!",
        "Tip: Practice makes perfect. But can you make it to 10k?",
        "Tip: You cannot outrun the meteorites. Try to dodge them!",
        "Tip: It takes time to use the boost properly. Don't give up!"
    };

    // Hàm Start được gọi một lần khi game bắt đầu
    void Start()
    {
        if (tipTextDisplay == null)
        {
            Debug.LogError("Chưa gán TextMeshPro vào TipController!");
            return;
        }

        // Bắt đầu chu trình lặp lại việc hiển thị tip
        // "ShowRandomTip" là tên hàm, 0f là bắt đầu ngay, tipInterval là chu kỳ lặp lại
        InvokeRepeating("ShowRandomTip", 0f, tipInterval);
    }

    void ShowRandomTip()
    {
        if (tips.Count == 0) return;

        // Chọn một chỉ số ngẫu nhiên trong danh sách
        int randomIndex = Random.Range(0, tips.Count);

        // Cập nhật nội dung của đối tượng Text
        tipTextDisplay.text = tips[randomIndex];
    }
}