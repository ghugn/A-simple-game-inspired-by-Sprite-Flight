using UnityEngine;

[RequireComponent(typeof(Camera))] // Đảm bảo script này chỉ gắn vào đối tượng có Camera
public class CameraFitter : MonoBehaviour
{
    [Tooltip("Chiều rộng của thế giới game mà bạn muốn luôn nhìn thấy")]
    public float targetWidth = 18f; // Ví dụ: 18 đơn vị Unity

    private Camera mainCamera;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        AdjustCameraSize();
    }

    void AdjustCameraSize()
    {
        // Tính toán tỉ lệ màn hình hiện tại (rộng / cao)
        float screenAspectRatio = (float)Screen.width / (float)Screen.height;

        // Tính toán lại kích thước của camera (orthographicSize)
        // orthographicSize thực chất là NỬA CHIỀU CAO của camera
        // Công thức này đảm bảo chiều rộng luôn được giữ cố định
        float newSize = targetWidth / screenAspectRatio / 2f;

        mainCamera.orthographicSize = newSize;
    }
}