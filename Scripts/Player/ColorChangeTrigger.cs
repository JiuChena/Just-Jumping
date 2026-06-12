using UnityEngine;

public class ColorChangeTrigger : PlayerColorTriggerItemBase
{
    [Header("缓速倍数")] public float timeScale = 1;

    protected override void OnPlayerTriggerEnter(PlayerController player, Collider other)
    {
        player.EnterColorChangeZone(targetColorRenderer);
        Time.timeScale = timeScale;
    }

    protected override void OnPlayerTriggerExit(PlayerController player, Collider other)
    {
        player.ExitColorChangeZone(targetColorRenderer);
    }
}
