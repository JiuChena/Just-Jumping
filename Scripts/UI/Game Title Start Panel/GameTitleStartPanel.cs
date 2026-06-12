using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameTitleStartPanel : PanelBase
{
    [Header("开屏动画开始时间")] public float startAnimationTime = 1;
    [Header("溶解度")] [Range(0, 1f)] public float dissolve = 0;
    [Header("Mask遮罩")] public Material maskImageMaterial;

    private float timer = 0;
    
    protected override void LoadInit()
    {
        
    }

    protected override void CompomentInit()
    {
        if(maskImageMaterial == null) Debug.LogError("Mask遮罩为空");
    }

    protected override void OnUpdate()
    {
        //一次性溶解效果
        if (maskImageMaterial.GetFloat("_Threshold") == 0)
        {
            timer += Time.deltaTime;
            if(timer >= startAnimationTime) animator.SetTrigger("Start");
        }
        
        maskImageMaterial.SetFloat("_Threshold", dissolve);
    }

    public override void DisplayPanel()
    {
        
    }

    public override void HidePanel()
    {
        PanelManager.Instance.PanelDisplay<GameSelectPanel>("GameSelect/", "Game Select Panel", UILayer.Bot);
        
        DestroyPanel(0.5f);
    }
}
