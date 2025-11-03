using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject rulesPanel; // Kéo RulesPanel vào đây trong Inspector

    public void LoadGame()
    {
        PlayerPrefs.SetInt("HighScore", 0);
        PlayerPrefs.Save(); // Nên thêm dòng này để đảm bảo lưu ngay lập tức
        SceneManager.LoadScene("Game");
    }

    public void ExitGame()
    {
        Debug.Log("Exit button pressed!"); // Thêm log để kiểm tra trong Editor
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }

    /// <summary>
    /// Hàm này được gọi từ nút "Rules" để mở bảng luật chơi.
    /// </summary>
    public void OpenRulesPanel()
    {
        if (rulesPanel != null)
        {
            rulesPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Hàm này được gọi từ nút "X" trên bảng luật chơi để đóng nó lại.
    /// </summary>
    public void CloseRulesPanel()
    {
        if (rulesPanel != null)
        {
            rulesPanel.SetActive(false);
        }
    }
}