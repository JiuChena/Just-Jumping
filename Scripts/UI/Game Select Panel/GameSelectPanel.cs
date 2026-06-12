using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 关卡选择面板
/// </summary>
public class GameSelectPanel : PanelBase
{
    //卡片容器
    public RectTransform cardContainer;
    //卡片Prefab
    public GameObject cardPrefab;
    //左右Index按键
    public Button leftIndexBtn;
    public Button rightIndexBtn;

    public Button exitBtn;
    //卡片间距
    public float cardSpacing = 400f;

    private LevelConfigSO levelConfig;
    private PlayerLevelData playerData;
    private int currentIndex;
    private int currentLevelIndex => playerData?.currentLevelIndex ?? -1;

    //当前显示的卡片
    private Dictionary<int, LevelCardItem> visibleCards = new Dictionary<int, LevelCardItem>();

    protected override void LoadInit()
    {
        levelConfig = Resources.Load<LevelConfigSO>("Config/LevelConfig");
        if (levelConfig == null)
        {
            Debug.LogError("关卡配置表未找到，请在 Resources/Config/ 下创建 LevelConfig.asset");
            return;
        }

        LoadProgress();
    }

    protected override void CompomentInit()
    {
        if (leftIndexBtn != null) leftIndexBtn.onClick.AddListener(() => IndexOffset(-1));
        if (rightIndexBtn != null) rightIndexBtn.onClick.AddListener(() => IndexOffset(1));
        if (exitBtn != null) exitBtn.onClick.AddListener(() => Application.Quit());

        RefreshCardDisplay();
    }

    protected override void OnUpdate() { }

    public override void DisplayPanel()
    {
        base.DisplayPanel();
        LoadProgress();
        RefreshCardDisplay();
    }

    public override void HidePanel()
    {
        DestroyPanel();
    }

    #region Index管理

    /// <summary>
    /// Index偏移
    /// </summary>
    public void IndexOffset(int delta)
    {
        if (levelConfig == null || levelConfig.LevelCount == 0) return;

        int newIndex = Mathf.Clamp(currentIndex + delta, 0, levelConfig.LevelCount - 1);

        if (newIndex != currentIndex)
        {
            currentIndex = newIndex;
            RefreshCardDisplay();
        }
    }

    #endregion

    #region 流动加载

    /// <summary>
    /// 刷新卡片显示
    /// </summary>
    private void RefreshCardDisplay()
    {
        if (levelConfig == null || levelConfig.LevelCount == 0) return;
        if (cardPrefab == null)
        {
            Debug.LogError("CardPrefab未赋值");
            return;
        }

        //可见范围
        int minVisible = Mathf.Max(0, currentIndex - 1);
        int maxVisible = Mathf.Min(levelConfig.LevelCount - 1, currentIndex + 1);

        //回收不可见卡片
        List<int> toRemove = new List<int>();
        foreach (var kvp in visibleCards)
        {
            if (kvp.Key < minVisible || kvp.Key > maxVisible)
                toRemove.Add(kvp.Key);
        }
        foreach (int idx in toRemove) ReturnCardToPool(idx);

        //生成新卡片
        for (int i = minVisible; i <= maxVisible; i++)
        {
            if (!visibleCards.ContainsKey(i))
            {
                LevelCardItem card = GetCardFromPool(i);
                if (card != null) visibleCards[i] = card;
            }
        }

        //更新卡片状态
        for (int i = minVisible; i <= maxVisible; i++)
        {
            if (visibleCards.TryGetValue(i, out LevelCardItem card))
            {
                UpdateCardPosition(card, i);
                card.SetSelected(i == currentIndex);

                LevelInfo info = levelConfig.GetLevelByIndex(i);
                if (info == null) continue;

                bool unlocked = playerData.IsLevelUnlocked(info.levelIndex);
                card.SetData(i, info.levelIndex, info.levelName, info.sceneName, unlocked, currentLevelIndex, OnCardTryClick, OnCardSelectClick);
            }
        }
    }

    /// <summary>
    /// 更新卡片位置
    /// </summary>
    private void UpdateCardPosition(LevelCardItem card, int levelIndex)
    {
        if (card.cardRect == null || cardContainer == null) return;

        int offset = levelIndex - currentIndex;
        card.cardRect.anchoredPosition = new Vector2(offset * cardSpacing, 0f);
    }

    /// <summary>
    /// 从对象池获取卡片
    /// </summary>
    private LevelCardItem GetCardFromPool(int levelIndex)
    {
        if (cardPrefab == null) return null;

        GameObject obj = ObjectsPool.Instance.GetObjectFromPool(cardPrefab, cardContainer, (go) =>
        {
            go.transform.SetParent(cardContainer, false);
        });

        if (obj == null) return null;

        LevelCardItem card = obj.GetComponent<LevelCardItem>();
        if (card == null) card = obj.AddComponent<LevelCardItem>();

        card.ResetCard();
        return card;
    }

    /// <summary>
    /// 返还卡片到对象池
    /// </summary>
    private void ReturnCardToPool(int levelIndex)
    {
        if (visibleCards.TryGetValue(levelIndex, out LevelCardItem card))
        {
            card.ResetCard();
            ObjectsPool.Instance.ReturnObjectToPool(card.gameObject);
            visibleCards.Remove(levelIndex);
        }
    }

    #endregion

    #region 关卡进入

    /// <summary>
    /// 卡片选择按钮回调
    /// </summary>
    private void OnCardSelectClick(LevelCardItem card)
    {
        if (card == null) return;
        if (levelConfig == null || levelConfig.LevelCount == 0) return;

        int targetIndex = Mathf.Clamp(card.displayIndex, 0, levelConfig.LevelCount - 1);
        if (targetIndex == currentIndex) return;

        currentIndex = targetIndex;
        RefreshCardDisplay();
    }

    /// <summary>
    /// 卡片Try按钮回调
    /// </summary>
    private void OnCardTryClick(LevelCardItem card)
    {
        if (card == null) return;

        if (!playerData.IsLevelUnlocked(card.levelIndex))
        {
            Debug.Log($"关卡 {card.levelName} 未解锁");
            return;
        }

        //隐藏自身
        PanelManager.Instance.PanelHide("Game Select Panel");

        //显示Load面板，回调中设置目标场景
        PanelManager.Instance.PanelDisplay<LevelLoadPanel>("LevelLoad/", "Level Load Panel", UILayer.Top, (panel) =>
        {
            panel.targetSceneName = card.sceneName;
        });
    }

    #endregion

    #region 数据持久化

    /// <summary>
    /// 读取玩家进度
    /// </summary>
    private void LoadProgress()
    {
        playerData = PlayerLevelDataStorage.Load();
        currentIndex = GetNextPlayableDisplayIndex();
    }

    /// <summary>
    /// 保存玩家进度
    /// </summary>
    public void SaveProgress()
    {
        PlayerLevelDataStorage.Save(playerData);
    }

    /// <summary>
    /// 关卡完成（外部调用）
    /// </summary>
    public void OnLevelCompleted(int completedIndex)
    {
        playerData.MarkLevelCompleted(completedIndex);
        SaveProgress();

        currentIndex = GetNextPlayableDisplayIndex();
        RefreshCardDisplay();
    }

    private int GetNextPlayableDisplayIndex()
    {
        if (levelConfig == null || levelConfig.LevelCount == 0)
            return 0;

        int targetLogicalLevelIndex = currentLevelIndex + 1;

        for (int i = 0; i < levelConfig.LevelCount; i++)
        {
            LevelInfo info = levelConfig.GetLevelByIndex(i);
            if (info != null && info.levelIndex == targetLogicalLevelIndex)
                return i;
        }

        return Mathf.Clamp(levelConfig.LevelCount - 1, 0, levelConfig.LevelCount - 1);
    }

    #endregion
}
