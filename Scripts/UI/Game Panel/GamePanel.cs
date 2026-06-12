using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GamePanel : PanelBase
{
    public Button pauseBtn;
    public Image jumpEnhanceImage;

    private UnityAction<float> jumpHoldListener;

    protected override void LoadInit()
    {

    }

    protected override void CompomentInit()
    {
        jumpHoldListener = OnJumpHoldChanged;

        pauseBtn.onClick.AddListener(() =>
        {
            PanelManager.Instance.PanelHide("Game Panel");
            PanelManager.Instance.PanelDisplay<GamingMenuPanel>("Gaming/", "Gaming Menu Panel", UILayer.Top);
        });

        EventCenter.Instance.AddEventListener("JumpHold", jumpHoldListener);
    }

    protected override void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PanelManager.Instance.PanelHide("Game Panel");
            PanelManager.Instance.PanelDisplay<GamingMenuPanel>("Gaming/", "Gaming Menu Panel", UILayer.Top);
        }
    }

    private void OnDestroy()
    {
        if (jumpHoldListener != null)
            EventCenter.Instance.RemoveEventListener("JumpHold", jumpHoldListener);
    }

    private void OnJumpHoldChanged(float holdTime)
    {
        if (jumpEnhanceImage == null) return;
        jumpEnhanceImage.fillAmount = holdTime;
    }
}
