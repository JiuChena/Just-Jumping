using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class BinaryDataManager 
{
    private static BinaryDataManager _instance = new BinaryDataManager();
    public static BinaryDataManager Instance => _instance;
    
    private BinaryDataManager(){ }
    
    
    /// <summary>
    /// 存储读取二进制数据文件位置
    /// </summary>
    private static readonly string DATA_PATH = Application.persistentDataPath;
    
    /// <summary>
    /// 数据存储至文件
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="data">预存入数据</param>
    public void SaveDataToFile(string path, string fileName, object data)
    {
        string directoryPath = GetDirectoryPath(path);
        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);

        using (FileStream fs = new FileStream(GetFilePath(path, fileName), FileMode.Create, FileAccess.Write)) 
        {
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, data);
            
            fs.Close();
        }
    }

    /// <summary>
    /// 从文件读取数据
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <typeparam name="T">存入数据类型</typeparam>
    /// <returns></returns>
    public T LoadDataFromFile<T>(string path, string fileName)
    {
        string filePath = GetFilePath(path, fileName);
        if (!File.Exists(filePath)) return default(T);

        T data;
        using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            BinaryFormatter bf = new BinaryFormatter();
            data = ((T)bf.Deserialize(fs));
            fs.Close();
        }
        
        return data;
    }

    /// <summary>
    /// 获取文件是否存在
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public bool GetFileExit(string fileName)
    {
        return File.Exists(GetFilePath(string.Empty, fileName));
    }

    private static string GetDirectoryPath(string path)
    {
        string normalizedPath = NormalizeRelativePath(path);
        if (string.IsNullOrEmpty(normalizedPath))
            return DATA_PATH;

        return Path.Combine(DATA_PATH, normalizedPath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static string GetFilePath(string path, string fileName)
    {
        return Path.Combine(GetDirectoryPath(path), fileName + ".BD");
    }

    private static string NormalizeRelativePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        return path.Replace('\\', '/').Trim('/');
    }
}
