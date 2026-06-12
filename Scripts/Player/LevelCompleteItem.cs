using UnityEngine;

public abstract class PlayerTriggerItemBase : MonoBehaviour
{
    protected Collider triggerCollider;

    protected virtual void Awake()
    {
        triggerCollider = GetComponent<Collider>();
        if (triggerCollider != null) triggerCollider.isTrigger = true;

        OnTriggerItemAwake();
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = GetPlayerController(other);
        if (player == null) return;

        OnPlayerTriggerEnter(player, other);
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController player = GetPlayerController(other);
        if (player == null) return;

        OnPlayerTriggerExit(player, other);
    }

    protected virtual void OnTriggerItemAwake()
    {
    }

    protected virtual void OnPlayerTriggerEnter(PlayerController player, Collider other)
    {
    }

    protected virtual void OnPlayerTriggerExit(PlayerController player, Collider other)
    {
    }

    protected virtual PlayerController GetPlayerController(Collider other)
    {
        if (other == null) return null;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null) return player;

        if (other.attachedRigidbody != null) return other.attachedRigidbody.GetComponent<PlayerController>();

        return other.GetComponentInParent<PlayerController>();
    }

    protected void ConsumeTrigger(bool destroyOnConsume)
    {
        if (destroyOnConsume) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
}

// 玩家颜色触发项基类
public abstract class PlayerColorTriggerItemBase : PlayerTriggerItemBase
{
    [Header("目标颜色来源")] public Renderer targetColorRenderer;

    protected override void OnTriggerItemAwake()
    {
        if (targetColorRenderer == null) targetColorRenderer = GetComponentInChildren<Renderer>();
    }
}

// 关卡完成触发物体基类
public class LevelCompleteItem : PlayerTriggerItemBase
{
    [Header("当前关卡索引")] public int currentLevelIndex;
    [Header("触发后销毁")] public bool destroyOnTrigger = true;

    private bool triggered;

    protected override void OnPlayerTriggerEnter(PlayerController player, Collider other)
    {
        if (triggered) return;
        if (player == null) return;

        triggered = true;
        Time.timeScale = 1f;
        player.CompleteLevel();
        SaveProgressIfNeeded();
        ShowGameAchievementPanel();

        ConsumeTrigger(destroyOnTrigger);
    }

    private void SaveProgressIfNeeded()
    {
        PlayerLevelData playerData = PlayerLevelDataStorage.Load();
        playerData.MarkLevelCompleted(currentLevelIndex);
        PlayerLevelDataStorage.Save(playerData);
    }

    private void ShowGameAchievementPanel()
    {
        PanelManager.Instance.HidePanels("Game Panel", "Gaming Menu Panel", "Timer Panel", "Level Load Panel");
        PanelManager.Instance.PanelDisplay<GameAchievementPanel>("Gaming/", "Game Achievement Panel", UILayer.Top);
    }
}
