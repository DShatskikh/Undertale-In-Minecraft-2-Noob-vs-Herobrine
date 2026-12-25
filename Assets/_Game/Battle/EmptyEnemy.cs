using System.Collections;
using Febucci.TextAnimatorForUnity;
using UnityEngine;

public sealed class EmptyEnemy : Enemy  
{
    [SerializeField]
    private AudioClip _theme;

    [SerializeField]
    private TypewriterComponent _label;
    
    private IEnumerator Start()
    {
        MusicManager.Instance.Play(_theme);
        BattleManager.Instance.HideButtons(true);

        _label.StartShowingText();
        _label.ShowText("");
        _label.ShowText("Но никто не пришел...");
        _label.StartShowingText();
        
        Heart.Instance.gameObject.SetActive(false);
        
        yield return new WaitForSeconds(1);
        yield return InputManager.Instance.AwaitSubmitDownOrClick();
        yield return BattleManager.Instance.AwaitExit();
    }
}
