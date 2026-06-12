using TMPro;
using UnityEngine;

public class TimerPanel : PanelBase
{
    private const string ResumePlayerMovementEventName = "ResumePlayerMovement";

    public TMP_Text timerText;

    private float timer;
    private int currentCount;

    protected override void LoadInit()
    {

    }

    protected override void CompomentInit()
    {
        timer = 0;
        currentCount = 3;

        if (timerText != null) timerText.text = "3";
    }

    protected override void OnUpdate()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer -= 1f;
            currentCount--;

            if (timerText == null) return;

            if (currentCount > 0)
            {
                timerText.text = currentCount.ToString();
            }
            else if (currentCount == 0)
            {
                timerText.text = "Start!";
                EventCenter.Instance.SetEventTrigger(ResumePlayerMovementEventName);
                PanelManager.Instance.PanelDisplay<GamePanel>("Gaming/", "Game Panel", UILayer.Mid);
            }
            else
            {
                PanelManager.Instance.PanelHide("Timer Panel");
            }
        }
    }

    public override void HidePanel()
    {
        DestroyPanel();
    }
}
