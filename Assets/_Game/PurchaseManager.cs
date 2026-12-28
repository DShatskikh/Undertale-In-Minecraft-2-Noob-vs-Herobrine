using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public sealed class PurchaseManager : MonoBehaviour
{
    internal const string DreamMaskProductId = "Mask_Dream";
    internal const string AdRemovalProductId = "remove_ads";

    internal static bool IsAdRemovalPurchased => Meta.Instance.IsAdRemovalPurchased;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        YG2.onPurchaseSuccess += PurchaseSuccessEvent;
    }

    private void OnDestroy()
    {
        YG2.onPurchaseSuccess -= PurchaseSuccessEvent;
    }
    
    private void PurchaseSuccessEvent(string obj)
    {
        Debug.Log($"Buy: {obj}");

        switch (obj)
        {
            case DreamMaskProductId:
                Meta.Instance.IsBuyDreamMask = true;
                SaveManager.Save();
                StartCoroutine(AwaitBuy(obj));
                break;
            case AdRemovalProductId:
                Meta.Instance.IsAdRemovalPurchased = true;
                SaveManager.Save();
                break;
            default:
                break;
        }
    }

    private IEnumerator AwaitBuy(string obj)
    {
        Blackout.Show();
        yield return new WaitForSeconds(1);
        yield return SceneManager.LoadSceneAsync("Overworld", LoadSceneMode.Single);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName("Overworld"));
        SceneManager.LoadScene(Stats.Instance.LevelName, LoadSceneMode.Additive);
        Blackout.Hide();
        yield return null;
        Player.Instance.enabled = false;
        
        yield return DialogueWindow.StartDialogue(new[]
        {
            "Поздравляю с покупкой!",
            "Ваша покупка ждёт вас в первой локации.",
        }, false);
            
        yield return DialogueWindow.StartDialogue(new[]
        {
            "Это маска Дрима.*Она начинает спидран.",
            "В этом режиме вам нужно пройти игру на любую концовку.",
            "После этого ваше время появится в таблице лидеров.",
            "(Вы потеряете текущий прогресс.)",
        }, false);
        
        yield return SelectWindow.StartSelect("Начать спидран?", "Начать", "Не начинать");
            
        if (!SelectWindow.IsRight)
        {
            Blackout.Show();
            yield return new WaitForSeconds(1);
            Blackout.Hide();
            SpeedrunHelper.Start();
        }
        else
        {
            yield return DialogueWindow.StartDialogue(new[]
            {
                "Вы всегда можете начать спидран позже.",
            }, false);
        }
            
        Player.Instance.enabled = true;
    }
}
