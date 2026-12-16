using System;
using System.IO;
using UnityEngine;

[Serializable]
public class GameSettings
{
    public float spawnDelay = 1.5f;
    public float gameSpeed = 1f;
    public float shipSpeed = 100f;
    public float shotSpeed = 440f;
    public float playerSpeed = 480f;
    public int volleySize = 1;
    public int roundSeconds = 90;

    public static GameSettings Load()
    {
        GameSettings settings = new GameSettings();
        try
        {
            string path = Path.Combine(Application.persistentDataPath, "settings.json");
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(json))
                    JsonUtility.FromJsonOverwrite(json, settings);
            }
            settings.ClampValues();
            return settings;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Не удалось загрузить настройки: " + exception.Message);
            return new GameSettings();
        }
    }

    public bool Save()
    {
        try
        {
            ClampValues();
            string path = Path.Combine(Application.persistentDataPath, "settings.json");
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(path, JsonUtility.ToJson(this, true));
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Не удалось сохранить настройки: " + exception.Message);
            return false;
        }
    }

    private void ClampValues()
    {
        spawnDelay = ClampFloat(spawnDelay, 0.5f, 4f, 1.5f);
        gameSpeed = ClampFloat(gameSpeed, 0.5f, 2f, 1f);
        shipSpeed = ClampFloat(shipSpeed, 60f, 180f, 100f);
        shotSpeed = ClampFloat(shotSpeed, 280f, 680f, 440f);
        playerSpeed = ClampFloat(playerSpeed, 300f, 720f, 480f);
        volleySize = Mathf.Clamp(volleySize, 1, 3);
        roundSeconds = Mathf.Clamp(roundSeconds, 30, 180);
    }

    private static float ClampFloat(float value, float min, float max, float defaultValue)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            return defaultValue;
        return Mathf.Clamp(value, min, max);
    }
}
