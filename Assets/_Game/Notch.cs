using System.Collections;
using UnityEngine;

public sealed class Notch : BannedUsable
{
    [SerializeField]
    private MoverEntity _mover;
    
    protected override int _id => 13;
    protected override string _message => "/t0Я так устал быть владельцем Майнкрафта.";

    private bool _isSpeak;
    protected override void Start()
    {
        base.Start();
        _mover.StartMove();
    }

    public override IEnumerator AwaitUse()
    {
        _mover.StopMove();
        var flip = GetComponent<SpriteRenderer>().flipX;
        GetComponent<SpriteRenderer>().flipX = transform.position.x > Player.Instance.transform.position.x;
        
        if (Stats.Instance.Data[6] == 1)
        {
            yield return AwaitBan();
        }
        else
        {
            Player.Instance.enabled = false;
            
            if (Stats.Instance.Data[5] == 0)
            {
                if (_isSpeak)
                {
                    EffectHelper.StartDialogueEffect(transform);
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/t0...",
                    }, false);
                }
                else
                {
                    EffectHelper.StartDialogueEffect(transform);
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/t0Я так устал быть владельцем Майнкрафта.",
                        "/t0Я готов отдать его кому угодно.*Даже курице!",
                        "/t0Хочешь, я отдам его тебе?",
                        "/n0Не.",
                        "/t0...",
                    }, false);

                    _isSpeak = true;
                }
            }
            else
            {
                EffectHelper.StartDialogueEffect(transform);
                yield return DialogueWindow.StartDialogue(new string[]
                {
                    "/t0Я верю в тебя."
                }, false);
            }
            
            GetComponent<SpriteRenderer>().flipX = flip;
            Player.Instance.enabled = true;
            _mover.StartMove();
        }
    }
}
