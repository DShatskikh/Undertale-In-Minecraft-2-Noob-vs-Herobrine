using System.Collections;
using UnityEngine;

public sealed class DreamMaskLay : Usable
{
    private void Start()
    {
        if (!Meta.Instance.IsBuyDreamMask)
            gameObject.SetActive(false);
        
        if (Stats.Instance.Data[99] == 1)
            gameObject.SetActive(false);
    }

    public override IEnumerator AwaitUse()
    {
        Player.Instance.enabled = false;
            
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
                
        }
            
        Player.Instance.enabled = true;
    }
}
