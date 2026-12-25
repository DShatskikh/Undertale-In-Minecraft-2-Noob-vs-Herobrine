using UnityEngine.SceneManagement;

public static class SpeedrunHelper
{
    public static void Start()
    {
        Stats.Instance = Stats.GetDefault();
        Stats.Instance.Data[99] = 1;
        SceneManager.LoadScene("Intro");
        SaveManager.Save();
    }
}
