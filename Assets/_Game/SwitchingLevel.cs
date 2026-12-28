using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public sealed class SwitchingLevel : MonoBehaviour
{
    [SerializeField]
    private string _sceneToLoad;

    [SerializeField]
    private Vector3 _position;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>())
        {
            Switching(_sceneToLoad, _position);
        }
    }

    public static void Switching(string sceneToLoad, Vector3 position)
    {
        CoroutineRunner.Instance.StartCoroutine(AwaitSwitching(sceneToLoad, position));
    }
    
    public static IEnumerator AwaitSwitching(string sceneToLoad, Vector3 position)
    {
        var stats = Stats.Instance;
        if (stats.Opening == Stats.OpeningStage.Prologue)
            yield break;

        var startPrologue = stats.Opening == Stats.OpeningStage.Spawn && sceneToLoad != stats.LevelName;
        if (startPrologue)
        {
            stats.Opening = Stats.OpeningStage.Prologue;
            SaveManager.Save();
        }

        Player.Instance.enabled = false;
        
        var blackout = Instantiate(Resources.Load<SpriteRenderer>("Blackout"));
        SceneManager.MoveGameObjectToScene(blackout.gameObject, SceneManager.GetSceneByName("Overworld"));
        blackout.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y);
        var color = blackout.color;
        color.a = 0;
        blackout.color = color;
        
        while (blackout.color.a < 1)
        {
            yield return null;
            color = blackout.color;
            color.a += Time.deltaTime * 2;
            blackout.color = color;
        }

        if (startPrologue)
        {
            SceneManager.LoadScene("Intro", LoadSceneMode.Single);
            yield break;
        }
        
        SceneManager.UnloadSceneAsync(Stats.Instance.LevelName);
        OverworldCamera.Instance.IsUpLimit = false;
        OverworldCamera.Instance.IsDownLimit = false;
        OverworldCamera.Instance.IsRightLimit = false;
        OverworldCamera.Instance.IsLeftLimit = false;
        
        if (Stats.Instance.Data[99] == 0)
            YG2.InterstitialAdvShow();
        
        SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Additive);
        blackout.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y);
        
        stats.LevelName = sceneToLoad;
        stats.Position = position;
        Player.Instance.transform.position = position;
        Player.Instance.enabled = true;
        
        SaveManager.Save();
        
        while (blackout.color.a > 0)
        {
            yield return null;
            color = blackout.color;
            color.a -= Time.deltaTime * 2;
            blackout.color = color;
            blackout.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y);
        }
        
        Destroy(blackout.gameObject);
    }

    public static void SwitchingNotWorld()
    {
        CoroutineRunner.Instance.StartCoroutine(AwaitSwitchingNotWorld(Stats.Instance.LevelName, Stats.Instance.Position));
    }
    
    public static void SwitchingNotWorld(string sceneToLoad, Vector3 position)
    {
        CoroutineRunner.Instance.StartCoroutine(AwaitSwitchingNotWorld(sceneToLoad, position));
    }
    
    public static IEnumerator AwaitSwitchingNotWorld(string sceneToLoad, Vector3 position)
    {
        // var blackout = Instantiate(Resources.Load<SpriteRenderer>("Blackout"));
        // DontDestroyOnLoad(blackout);
        // blackout.color = Color.black;
        // blackout.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y);
        yield return SceneManager.LoadSceneAsync("Overworld", LoadSceneMode.Single);
        
        Player.Instance.transform.position = position;
        SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Additive);
        
        Player.Instance.enabled = true;
        
        // while (blackout.color.a > 0)
        // {
        //     yield return null;
        //     var color = blackout.color;
        //     color.a -= Time.deltaTime * 2;
        //     blackout.color = color;
        //     blackout.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y);
        // }
        //
        // Destroy(blackout.gameObject);
    }
}
