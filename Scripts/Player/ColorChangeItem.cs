using UnityEngine;
using UnityEngine.UI;

public class ColorChangeItem : PlayerColorTriggerItemBase
{
    [Header("拾取后销毁")] public bool destroyOnPickup = true;
    public Image img;

    private bool collected;

    protected override void OnTriggerItemAwake()
    {
        base.OnTriggerItemAwake();

        if (img != null && TryGetPreviewColor(out Color previewColor)) img.color = previewColor;
    }

    protected override void OnPlayerTriggerEnter(PlayerController player, Collider other)
    {
        if (collected) return;
        if (!player.CollectColorItem(targetColorRenderer)) return;

        collected = true;
        ConsumeTrigger(destroyOnPickup);
    }

    private bool TryGetPreviewColor(out Color previewColor)
    {
        previewColor = default;
        if (targetColorRenderer == null) return false;

        Material previewMaterial = targetColorRenderer.sharedMaterial;
        if (previewMaterial == null) return false;

        if (previewMaterial.HasProperty("_BaseColor"))
        {
            previewColor = previewMaterial.GetColor("_BaseColor");
            return true;
        }

        if (previewMaterial.HasProperty("_Color"))
        {
            previewColor = previewMaterial.GetColor("_Color");
            return true;
        }

        return false;
    }
}
