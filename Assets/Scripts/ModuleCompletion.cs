using UnityEngine;

public static class ModuleCompletion
{
    const string KeyPrefix = "NLP_Module";
    const string KeySuffix = "_Complete";

    public static string Key(int moduleIndex) => KeyPrefix + moduleIndex + KeySuffix;

    public static bool IsComplete(int moduleIndex)
    {
        return PlayerPrefs.GetInt(Key(moduleIndex), 0) == 1;
    }

    public static bool IsUnlocked(int moduleIndex)
    {
        if (moduleIndex <= 1) return true;
        return IsComplete(moduleIndex - 1);
    }

    public static void MarkComplete(int moduleIndex)
    {
        PlayerPrefs.SetInt(Key(moduleIndex), 1);
        PlayerPrefs.Save();
    }

    public static void ResetAll()
    {
        for (int i = 1; i <= 4; i++) PlayerPrefs.DeleteKey(Key(i));
        PlayerPrefs.Save();
    }
}
