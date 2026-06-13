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
        // 1. CanvasGroup（控制显隐）
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rectTransform = GetComponent<RectTransform>();

        // 2. 初始隐藏
        SetVisible(false);
        BindButtons();
    }

    /// <summary>显示结算面板（由 SubmitManager 调用）</summary>
    public void Show()
    {
        // 确保对象激活
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        // 显示
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        BindButtons(); // 再次绑定确保事件就绪
    }

    /// <summary>隐藏面板</summary>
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
            Debug.LogWarning("[SettlementPanel] replayButton 为空！请检查是否已在 Inspector 中绑定");
        }
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(OnExit);
        }
        else
        {
            Debug.LogWarning("[SettlementPanel] exitButton 为空！请检查是否已在 Inspector 中绑定");
        }
    }

    void OnReplay()
    {
        Debug.Log("[SettlementPanel] Btn_Replay 被点击！");
        StartCoroutine(LoadSceneCoroutine("SampleScene"));
    }

    void OnExit()
    {
        Debug.Log("[SettlementPanel] Btn_Exit 被点击！");
        StartCoroutine(LoadSceneCoroutine("Start"));
    }

    System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(sceneName);
    }
}
