using System.Collections;
using UnityEngine;

public sealed class Blackout : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    
    public static void Hide(float startA = 1f)
    {
        var blackout = Instantiate(Resources.Load<Blackout>("Blackout"));
        DontDestroyOnLoad(blackout);
        blackout._spriteRenderer = blackout.GetComponent<SpriteRenderer>();
        blackout._spriteRenderer.color = blackout._spriteRenderer.color.SetA(startA);

        CoroutineRunner.Instance.StartCoroutine(blackout.AwaitHide());
    }
    
    public static void Show()
    {
        var blackout = Instantiate(Resources.Load<Blackout>("Blackout"));
        blackout._spriteRenderer = blackout.GetComponent<SpriteRenderer>();
        blackout._spriteRenderer.color = blackout._spriteRenderer.color.SetA(0);

        CoroutineRunner.Instance.StartCoroutine(blackout.AwaitShow());
    }
    
    private IEnumerator AwaitHide()
    {
        while (_spriteRenderer.color.a > 0)
        {
            yield return null;
            var color = _spriteRenderer.color;
            color.a -= Time.deltaTime;
            _spriteRenderer.color = color;
        }
        
        Destroy(gameObject);
    }

    private IEnumerator AwaitShow()
    {
        while (_spriteRenderer.color.a < 1)
        {
            yield return null;
            var color = _spriteRenderer.color;
            color.a += Time.deltaTime;
            _spriteRenderer.color = color;
        }
    }
}
