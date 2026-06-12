using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 关卡信息
/// </summary>
[Serializable]
public class LevelInfo
{
    public int levelIndex;
    public string levelName;
    public string sceneName;
}

/// <summary>
/// 关卡配置表
/// </summary>
[CreateAssetMenu(fileName = "Assets/Resources/Config/LevelConfig", menuName = "Config/LevelConfig")]
public class LevelConfigSO : ScriptableObject
{
    public List<LevelInfo> levels = new List<LevelInfo>();

    /// <summary>
    /// 根据索引获取关卡信息
    /// </summary>
    public LevelInfo GetLevelByIndex(int index)
    {
        if (index < 0 || index >= levels.Count) return null;
        return levels[index];
    }

    public int LevelCount => levels.Count;
}
