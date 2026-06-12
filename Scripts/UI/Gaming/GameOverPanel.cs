using UnityEngine;

public abstract class GameResultPanelBase : PanelBase
{
    [Header("输入保护")] public float inputDelay = 0.15f;

    private const string GameStartSceneName = "Game Start";
    private bool isReturning;
    private float allowInputTime;

    protected abstract string PanelName { get; }

    protected override void LoadInit()
    {
    }

    protected override void CompomentInit()
    {
    }

    protected override void OnUpdate()
    {
        if (isReturning) return;
        if (Time.unscaledTime < allowInputTime) return;
        if (!Input.anyKeyDown) return;

        isReturning = true;
        StartMain.RequestOpenGameSelect();

        PanelManager.Instance.HidePanels("Game Panel", "Gaming Menu Panel", "Timer Panel", "Level Load Panel");
        PanelManager.Instance.PanelHide(PanelName, () =>
        {
            LoadSceneManager.Instance.LoadScene(GameStartSceneName);
        });
    }

    public override void DisplayPanel()
    {
        isReturning = false;
        allowInputTime = Time.unscaledTime + Mathf.Max(0f, inputDelay);
    }

    public override void HidePanel()
    {
        DestroyPanel();
    }
}

public class GameOverPanel : GameResultPanelBase
{
    protected override string PanelName => "Game Over Panel";
}
