using System.Collections;
using UnityEngine;

public static class EffectHelper
{
    public static void StartDialogueEffect(Transform transform)
    {
        CoroutineRunner.Instance.StartCoroutine(AwaitStartDialogueEffect(transform));
    }

    private static IEnumerator AwaitStartDialogueEffect(Transform transform)
    {
        var y = 1f;
        
        while (y > 0.9f)
        {
            y -= Time.deltaTime / 2;
            
            if (transform == null)
                yield break;
            
            transform.localScale = transform.localScale.SetY(y);
            yield return null;
        }
        
        while (y < 1f)
        {
            y += Time.deltaTime / 2;
            transform.localScale = transform.localScale.SetY(y);
            
            if (transform == null)
                yield break;
            
            yield return null;
        }
        
        if (transform == null)
            yield break;
        
        transform.localScale = transform.localScale.SetY(1);
    }
}
