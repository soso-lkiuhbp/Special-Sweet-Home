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
    private Canvas overrideCanvas;       // 用于强制最高渲染层级

    void Awake()
    {
        // 1. CanvasGroup（控制显隐）
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        // 2. 添加 Canvas 覆盖层，强制结算面板渲染在最上层（盖住 SpriteRenderer 甜品）
        overrideCanvas = GetComponent<Canvas>();
        if (overrideCanvas == null)
            overrideCanvas = gameObject.AddComponent<Canvas>();
        overrideCanvas.renderMode = RenderMode.ScreenSpaceOverlay; // 强制覆盖模式，确保在最上层
        overrideCanvas.overrideSorting = true;
        overrideCanvas.sortingOrder = 100;   // 远高于默认 UI 的 0
        overrideCanvas.overridePixelPerfect = true;

        rectTransform = GetComponent<RectTransform>();

        // 3. 初始隐藏
        SetVisible(false);
        BindButtons();
    }

    /// <summary>显示结算面板（由 SubmitManager 调用）</summary>
    public void Show()
    {
        // 确保对象激活
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        // 1. 移到 Canvas 最上层（同级最后子节点），确保在所有 UI 之上
        BringToFront();

        // 2. 自动铺满父容器（Canvas）
        StretchToFull(rectTransform);

        // 3. 显示
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        // 4. 强制刷新布局
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);

        BindButtons(); // 再次绑定确保事件就绪
    }

    /// <summary>将 SettlementPanel 移到 Canvas 同级子节点的最后一位</summary>
    void BringToFront()
    {
        if (transform.parent != null)
            transform.SetAsLastSibling();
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

    /// <summary>将 RectTransform 铺满父容器</summary>
    private static void StretchToFull(RectTransform rt)
    {
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;   // 锚点拉伸时 sizeDelta 为零表示填满
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void BindButtons()
    {
        if (replayButton != null)
        {
            replayButton.onClick.RemoveAllListeners();
            replayButton.onClick.AddListener(OnReplay);
        }
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(OnExit);
        }
    }

    void OnReplay()
    {
        // 重玩：固定返回第一关 SampleScene
        StartCoroutine(LoadSceneCoroutine("SampleScene"));
    }

    void OnExit()
    {
        StartCoroutine(LoadSceneCoroutine("Start"));
    }

    System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(sceneName);
    }
}
