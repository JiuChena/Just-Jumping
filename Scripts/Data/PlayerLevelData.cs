using System;

/// <summary>
/// 玩家关卡进度数据
/// </summary>
[Serializable]
public class PlayerLevelData
{
    /// <summary>
    /// 当前通关到的关卡索引（-1 = 未通关任何关卡）
    /// </summary>
    public int currentLevelIndex = -1;

    /// <summary>
    /// 判断关卡是否解锁（小于等于当前索引+1即为已解锁）
    /// </summary>
    public bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex <= currentLevelIndex + 1;
    }

    /// <summary>
    /// 更新通关进度
    /// </summary>
    public void MarkLevelCompleted(int levelIndex)
    {
        if (levelIndex > currentLevelIndex)
        {
            currentLevelIndex = levelIndex;
        }
    }
}

public static class SaveDataPaths
{
    public const string SaveRootDirectory = "SaveData";

    public const string PlayerDirectory = SaveRootDirectory + "/Player";
    public const string AudioDirectory = SaveRootDirectory + "/Audio";

    public const string PlayerProgressFile = "PlayerProgress";
    public const string GlobalAudioFile = "GlobalAudio";

    public const string LegacyPlayerDirectory = "Level";
    public const string LegacyAudioDirectory = "PlayerData/Setting";
}

public static class PlayerLevelDataStorage
{
    public static PlayerLevelData Load()
    {
        PlayerLevelData data = BinaryDataManager.Instance.LoadDataFromFile<PlayerLevelData>(SaveDataPaths.PlayerDirectory, SaveDataPaths.PlayerProgressFile);
        if (data != null) return data;

        PlayerLevelData legacyData = BinaryDataManager.Instance.LoadDataFromFile<PlayerLevelData>(SaveDataPaths.LegacyPlayerDirectory, SaveDataPaths.PlayerProgressFile);
        if (legacyData != null)
        {
            Save(legacyData);
            return legacyData;
        }

        return new PlayerLevelData();
    }

    public static void Save(PlayerLevelData data)
    {
        BinaryDataManager.Instance.SaveDataToFile(SaveDataPaths.PlayerDirectory, SaveDataPaths.PlayerProgressFile, data ?? new PlayerLevelData());
    }
}
