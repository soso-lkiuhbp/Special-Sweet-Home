using UnityEngine;
using UnityEngine.UI;

public class SimpleHoverHighlight : MonoBehaviour
{
    [Header("甜品信息")]
    public string dessertName = "甜品名称";
    [TextArea] public string dessertDescription = "在这里填写介绍文字。";

    [Header("UI 引用")]
    public GameObject descriptionPanel;
    public Text nameText;
    public Text descText;

    [Header("高亮设置")]
    public Color hoverColor = Color.yellow;

    [Header("悬浮缩放")]
    public float hoverScaleMultiplier = 1.1f;   // 放大倍数，1.1=放大10%

    private SpriteRenderer sr;
    private Color originalColor;
    private Vector3 originalScale;              // 记录原始缩放
    private bool isHovering = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
        originalScale = transform.localScale;   // 记录初始缩放

        if (descriptionPanel == null)
            descriptionPanel = GameObject.Find("DessertDescriptionPanel");
        if (nameText == null)
            nameText = descriptionPanel?.GetComponentInChildren<Text>();
        if (descText == null)
            descText = descriptionPanel?.GetComponentsInChildren<Text>()[1];
    }

    void OnMouseEnter()
    {
        if (isHovering) return;
        isHovering = true;

        // 高亮颜色
        if (sr != null) sr.color = hoverColor;

        // 放大
        originalScale = transform.localScale;   // 记录当前缩放（可能已被滚轮修改）
        transform.localScale = originalScale * hoverScaleMultiplier;

        ShowDescription();
    }

    void OnMouseExit()
    {
        if (!isHovering) return;
        isHovering = false;

        // 恢复颜色
        if (sr != null) sr.color = originalColor;

        // 恢复缩放
        transform.localScale = originalScale;

        HideDescription();
    }

    void ShowDescription()
    {
        if (descriptionPanel != null)
            descriptionPanel.SetActive(true);
        if (nameText != null)
            nameText.text = dessertName;
        if (descText != null)
            descText.text = dessertDescription;
    }

    void HideDescription()
    {
        if (descriptionPanel != null)
            descriptionPanel.SetActive(false);
    }
}