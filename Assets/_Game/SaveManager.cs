using UnityEngine;
using YG;

public static class SaveManager
{
    public static Stats GetStats => YG2.saves.Stats;
    public static Meta GetMeta => YG2.saves.Meta == null ? Meta.GetDefault() : YG2.saves.Meta;

    public static void Save()
    {
        Debug.Log("Save");
        YG2.SaveProgress();
    }

    public static bool IsSave()
    {
        return YG2.saves.Stats != null && YG2.saves.Stats.Data[0] == 1;
    }
}
