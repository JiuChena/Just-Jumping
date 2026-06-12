using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 关卡卡片组件，挂载在卡片Prefab上
/// </summary>
public class LevelCardItem : MonoBehaviour
{
    public TMP_Text levelNameText;
    public TMP_Text statusText;
    public Image cardBackground;
    public Image lockMaskImage;
    public Button tryButton;
    public Button selectButton;
    [HideInInspector] public RectTransform cardRect;

    //动画
    public float selectedScale = 1.1f;
    public float normalScale = 1.0f;
    public float scaleLerpSpeed = 8f;

    [HideInInspector] public int displayIndex;
    [HideInInspector] public int levelIndex;
    [HideInInspector] public string levelName;
    [HideInInspector] public string sceneName;
    [HideInInspector] public bool isUnlocked;

    private Action<LevelCardItem> onTryClickCallback;
    private Action<LevelCardItem> onSelectClickCallback;
    private Coroutine scaleCoroutine;

    /// <summary>
    /// 设置卡片数据
    /// </summary>
    public void SetData(
        int cardDisplayIndex,
        int logicalLevelIndex,
        string name,
        string scene,
        bool unlocked,
        int currentLevelIndex,
        Action<LevelCardItem> tryCallback,
        Action<LevelCardItem> selectCallback)
    {
        displayIndex = cardDisplayIndex;
        levelIndex = logicalLevelIndex;
        levelName = name;
        sceneName = scene;
        isUnlocked = unlocked;
        onTryClickCallback = tryCallback;
        onSelectClickCallback = selectCallback;

        //关卡名称
        if (levelNameText != null) levelNameText.text = name;

        //Mask遮罩：解锁失活，未解锁激活
        if (lockMaskImage != null) lockMaskImage.gameObject.SetActive(!unlocked);

        //按钮：解锁可点
        if (tryButton != null) tryButton.interactable = unlocked;

        //关卡状态文字
        if (statusText != null)
        {
            if (logicalLevelIndex <= currentLevelIndex)
                statusText.text = "已通关";
            else if (unlocked)
                statusText.text = "可挑战";
            else
                statusText.text = "未解锁";
        }

        //卡片背景：未解锁降暗
        if (cardBackground != null) cardBackground.color = unlocked ? Color.white : new Color(0.35f, 0.35f, 0.35f, 1f);
    }

    /// <summary>
    /// 设置选中缩放动画
    /// </summary>
    public void SetSelected(bool selected)
    {
        if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleTo(selected ? selectedScale : normalScale));
    }

    private IEnumerator ScaleTo(float targetScale)
    {
        Vector3 startScale = cardRect.localScale;
        Vector3 target = Vector3.one * targetScale;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * scaleLerpSpeed;
            cardRect.localScale = Vector3.Lerp(startScale, target, t);
            yield return null;
        }

        cardRect.localScale = target;
    }

    /// <summary>
    /// 对象池取出时重置状态
    /// </summary>
    public void ResetCard()
    {
        displayIndex = -1;
        levelIndex = -1;
        levelName = string.Empty;
        sceneName = string.Empty;
        isUnlocked = false;
        onTryClickCallback = null;
        onSelectClickCallback = null;

        if (levelNameText != null) levelNameText.text = string.Empty;
        if (statusText != null) statusText.text = string.Empty;
        if (lockMaskImage != null) lockMaskImage.gameObject.SetActive(false);
        if (tryButton != null) tryButton.interactable = true;
        if (cardBackground != null) cardBackground.color = Color.white;
        if (cardRect != null) cardRect.localScale = Vector3.one * normalScale;

        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
            scaleCoroutine = null;
        }
    }

    /// <summary>
    /// Try按钮点击
    /// </summary>
    public void OnTryButtonClick()
    {
        if (!isUnlocked) return;
        onTryClickCallback?.Invoke(this);
    }

    /// <summary>
    /// 卡片选择按钮点击
    /// </summary>
    public void OnSelectButtonClick()
    {
        onSelectClickCallback?.Invoke(this);
    }

    private void Awake()
    {
        if (cardRect == null) cardRect = GetComponent<RectTransform>();
        if (tryButton != null) tryButton.onClick.AddListener(OnTryButtonClick);
        if (selectButton != null) selectButton.onClick.AddListener(OnSelectButtonClick);
    }
}
