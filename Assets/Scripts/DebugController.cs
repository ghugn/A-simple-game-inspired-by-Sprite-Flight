// FILE: DebugController.cs (ĐÃ NÂNG CẤP)
using UnityEngine;
using TMPro;

public class DebugController : MonoBehaviour
{
    [Header("UI Input Fields")]
    public TMP_InputField difficultyRateInput;
    public TMP_InputField timePerPointInput;
    public TMP_InputField thrustForceInput; // <-- Ô mới cho lực đẩy

    private PlayerController player; // <-- Tham chiếu đến Player

    void OnEnable()
    {
        // Tìm Player thông qua GameManager
        player = GameManager.instance.playerController;

        Time.timeScale = 0f;
        UpdateUIFields();
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }

    private void UpdateUIFields()
    {
        if (GameManager.instance != null)
        {
            difficultyRateInput.text = GameManager.instance.difficultyIncreaseRate.ToString();
            timePerPointInput.text = GameManager.instance.timePerPoint.ToString();
        }
        if (player != null)
        {
            thrustForceInput.text = player.thrustForce.ToString();
        }
    }

    // --- CÁC HÀM ÁP DỤNG THAY ĐỔI ---

    public void ApplyDifficultyRate()
    {
        if (float.TryParse(difficultyRateInput.text, out float newValue))
        {
            GameManager.instance.difficultyIncreaseRate = newValue;
        }
    }

    public void ApplyTimePerPoint()
    {
        if (float.TryParse(timePerPointInput.text, out float newValue))
        {
            GameManager.instance.timePerPoint = newValue;
        }
    }

    // HÀM MỚI
    public void ApplyThrustForce()
    {
        if (player != null && float.TryParse(thrustForceInput.text, out float newValue))
        {
            player.thrustForce = newValue;
        }
    }
}