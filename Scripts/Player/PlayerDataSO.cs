using UnityEngine;

/// <summary>
/// 玩家数据配置表
/// </summary>
[CreateAssetMenu(fileName = "Assets/Resources/Config/PlayerData", menuName = "Config/PlayerData")]
public class PlayerDataSO : ScriptableObject
{
    [Header("跳跃")]
    [Tooltip("最小跳跃力度（点按）")] public float minJumpForce = 10;
    [Tooltip("最大跳跃力度（蓄满）")] public float maxJumpForce = 20;
    [Tooltip("蓄力到最大跳跃所需时间（秒）")] public float chargeTime = 1f;
    [Tooltip("起跳瞬间的速度倍率，越大越干脆")] public float jumpLaunchMultiplier = 1.2f;
    [Tooltip("轻跳时 Slow Scale 的最大值")] public float maxSlowScale = 1f;
    [Tooltip("重跳时 Slow Scale 的最小值")] public float minSlowScale = 0f;

    [Header("速度")]
    [Tooltip("正常移动速度")] public float normalSpeed = 5f;
    [Tooltip("Rush移动速度")] public float rushSpeed = 10f;

    [Header("Rush")]
    [Tooltip("进入Rush状态所需蓄力时间")] public float rushTransitionTime = 0.3f;

    [Header("重力手感")]
    [Tooltip("上升时额外重力倍率，1表示只使用默认重力")] public float riseGravityMultiplier = 2.2f;
    [Tooltip("下落时额外重力倍率，1表示只使用默认重力")] public float fallGravityMultiplier = 2.5f;
    [Tooltip("最大下落速度")] public float maxFallSpeed = 20f;

    [Header("其他")]
    [Tooltip("落地检测距离")] public float groundCheckDistance = 0.1f;
    [Tooltip("地面图层")] public LayerMask groundLayer;
}
