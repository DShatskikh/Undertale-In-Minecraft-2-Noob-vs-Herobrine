using System.Collections;
using UnityEngine;

public sealed class Fir : BannedUsable
{
    protected override int _id => 14;
    protected override string _message => "/f0Наконец-то я нашёл укромное местечко.";

    private bool _isSpeak;
    
    public override IEnumerator AwaitUse()
    {
        if (Stats.Instance.Data[6] == 1)
        {
            yield return AwaitBan();
        }
        else
        {
            var flip = GetComponent<SpriteRenderer>().flipX;
            GetComponent<SpriteRenderer>().flipX = transform.position.x > Player.Instance.transform.position.x;
            Player.Instance.enabled = false;

            if (Stats.Instance.Data[99] == 1)
            {
                EffectHelper.StartDialogueEffect(transform);
                    
                yield return DialogueWindow.StartDialogue(new string[]
                {
                    "/n0Прости, мне некогда с тобой говорить.<waitfor=0.5>*Я спидраню!",
                    "/f0Но ты ведь сам подошёл.",
                }, false); 
            }
            else if (Stats.Instance.Data[5] == 0)
            {
                if (!_isSpeak)
                {
                    EffectHelper.StartDialogueEffect(transform);
                    
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/f0Наконец-то я нашёл укромное местечко.",
                        "/f0И теперь могу послушать любимую музыку.",
                    }, false);

                    _isSpeak = true;
                }
                else
                {
                    EffectHelper.StartDialogueEffect(transform);
                    
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/f0Я люблю хип-хоп.",
                    }, false);
                }
            }
            else
            {
                yield return DialogueWindow.StartDialogue(new string[]
                {
                    "/f0Удачи тебе с Херобрином."
                }, false);
            }

            Player.Instance.enabled = true;
            GetComponent<SpriteRenderer>().flipX = flip;
        }
    }
}
