using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelLoadPanel : PanelBase
{
    private const string LevelLoadCompleteEventName = "LevelLoadComplete";

    [Header("切换场景延迟")] public float delay = 0.5f;

    [HideInInspector] public string targetSceneName;

    protected override void LoadInit()
    {

    }

    protected override void CompomentInit()
    {
        if (animator != null) animator.SetTrigger("Load");

        StartCoroutine(LoadSequence());
    }

    protected override void OnUpdate() { }

    private IEnumerator LoadSequence()
    {
        //等delay秒后加载场景
        yield return new WaitForSeconds(delay);

        if (!string.IsNullOrEmpty(targetSceneName)) LoadSceneManager.Instance.LoadScene(targetSceneName);
    }

    public void HidePanelForAniamtionEvent()
    {
        PanelManager.Instance.PanelHide("Level Load Panel");
    }

    public override void HidePanel()
    {
        EventCenter.Instance.SetEventTrigger(LevelLoadCompleteEventName);

        //调出倒计时面板
        PanelManager.Instance.PanelDisplay<TimerPanel>("Gaming/", "Timer Panel", UILayer.Top);

        DestroyPanel(0.5f);
    }
}
