using System.Collections;
using UnityEngine;

public sealed class Palisos : BannedUsable
{
    private MoverEntity _mover;
    
    protected override int _id => 20;
    protected override string _message => "/p0Чувак...";
    
    protected override void Start()
    {
        base.Start();
        _mover = GetComponent<MoverEntity>();
        _mover.StartMove();
    }

    public override IEnumerator AwaitUse()
    {
        _mover.StopMove();
        
        if (Stats.Instance.Data[6] == 1)
        {
            yield return AwaitBan();
        }
        else
        {
            Player.Instance.enabled = false;

            EffectHelper.StartDialogueEffect(transform);
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/p0Я хожу по этому лабиринту уже несколько часов!",
                "/p0Не обращай внимания.",
                "/p0Я просто очень не хочу на работу.",
            }, false);
            
            Player.Instance.enabled = true;
        }
        
        _mover.StartMove();
    }
}
