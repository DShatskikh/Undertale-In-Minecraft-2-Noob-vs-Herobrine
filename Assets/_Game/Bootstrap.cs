using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = (int)Screen.currentResolution.refreshRateRatio.value;

        var stats = SaveManager.GetStats;
        if (stats == null || (!SaveManager.IsSave() && stats.MaxHP <= 0))
            Stats.Instance = Stats.GetDefault();
        Meta.Instance = SaveManager.GetMeta;

        Player.IsLoad = true;
    }

    private void Start()
    {
#if UNITY_EDITOR
        // LoadTestGame();
        // return;
#endif
        
        if (Stats.Instance.IsInMenu)
        {
            SceneManager.LoadScene("Menu", LoadSceneMode.Single);
            return;
        }

        LoadGame();
    }

    public static void LoadGame()
    {
        var stats = Stats.Instance;
        var meta = Meta.Instance;
        var saveChanged = false;
        if (!meta.IsCompleteAdminTutorial && stats.HasAdminTutorialCompletion)
        {
            meta.IsCompleteAdminTutorial = true;
            saveChanged = true;
        }

        if (!SaveManager.IsSave())
        {
            stats.Data[0] = 1;
            stats.Opening = meta.IsCompleteAdminTutorial ? Stats.OpeningStage.Prologue : Stats.OpeningStage.AdminTutorial;
            stats.LevelName = "Spawn (0, 0)";
            stats.Position = new Vector2(0.4f, -4.26f);
            saveChanged = true;
        }

        if (stats.Opening == Stats.OpeningStage.AdminTutorial && meta.IsCompleteAdminTutorial)
        {
            stats.Opening = Stats.OpeningStage.Prologue;
            saveChanged = true;
        }

        if (saveChanged)
            SaveManager.Save();

        if (stats.IsCatOutroPending)
        {
            SceneManager.LoadScene("Outro 2", LoadSceneMode.Single);
            return;
        }

        switch (stats.Opening)
        {
            case Stats.OpeningStage.AdminTutorial:
                StartBattleScreen.StartAdminTutorial();
                break;
            case Stats.OpeningStage.Prologue:
                SceneManager.LoadScene("Intro", LoadSceneMode.Single);
                break;
            default:
                SwitchingLevel.SwitchingNotWorld();
                break;
        }
    }

    private void LoadTestGame()
    {
        // SceneManager.LoadScene("Battle", LoadSceneMode.Single);
        
        Stats.Instance = Stats.GetDefault();
        Meta.Instance = Meta.GetDefault();
        SceneManager.LoadScene("Overworld", LoadSceneMode.Single);
        SceneManager.LoadScene("Developer Room", LoadSceneMode.Additive);
    }
}
