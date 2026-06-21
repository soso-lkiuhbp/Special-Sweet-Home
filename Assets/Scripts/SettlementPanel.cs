using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 结算面板 — 最后一关通关后显示。
/// 使用 CanvasGroup 控制显隐，显示时自动铺满全屏。
///
/// 挂载位置：SettlementPanel（面板根 GameObject）
/// </summary>
public class SettlementPanel : MonoBehaviour
{
    [Header("按钮")]
    public Button replayButton;
    public Button exitButton;

    [Header("可选")]
    public float delayBeforeLoad = 0.3f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rectTransform = GetComponent<RectTransform>();
        SetVisible(false);
        BindButtons();
    }

    public void Show()
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        BindButtons();
    }

    public void Hide()
    {
        SetVisible(false);
    }

    private void SetVisible(bool visible)
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.blocksRaycasts = visible;
        canvasGroup.interactable = visible;
    }

    void BindButtons()
    {
        if (replayButton != null)
        {
            replayButton.onClick.RemoveAllListeners();
            replayButton.onClick.AddListener(OnReplay);
        }
        else
        {
            Debug.LogWarning("[SettlementPanel] replayButton 为空！");
        }
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(OnExit);
        }
        else
        {
            Debug.LogWarning("[SettlementPanel] exitButton 为空！");
        }
    }

    void OnReplay()
    {
        Debug.Log("[SettlementPanel] 重玩：跳转到 Start 场景");
        StartCoroutine(LoadSceneCoroutine("Start"));
    }

    void OnExit()
    {
        Debug.Log("[SettlementPanel] 退出游戏");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(sceneName);
    }
}