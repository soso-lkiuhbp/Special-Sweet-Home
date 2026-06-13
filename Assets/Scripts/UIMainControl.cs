using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMainControl : MonoBehaviour
{
    public GameObject homeConfirmPanel;   // 拖入 Panel_HomeConfirm

    void Start()
    {
        // 初始隐藏面板
        if (homeConfirmPanel != null)
            homeConfirmPanel.SetActive(false);
    }

    // 主页按钮点击事件
    public void OnHomeButtonClick()
    {
        if (homeConfirmPanel != null)
        {
            homeConfirmPanel.SetActive(true);
            // 暂停游戏
            Time.timeScale = 0f;
        }
    }

    // 确认返回主页
    public void OnConfirmGoHome()
    {
        Time.timeScale = 1f; // 恢复时间，避免影响新场景
        SceneManager.LoadScene("Start"); // 开始场景名
    }

    // 取消/返回，关闭面板继续游戏
    public void OnCancelClosePanel()
    {
        if (homeConfirmPanel != null)
            homeConfirmPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}