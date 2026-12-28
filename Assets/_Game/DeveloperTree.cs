using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class DeveloperTree : Usable
{
    [SerializeField]
    private Material _material;
    
    [SerializeField]
    private SpriteRenderer[] _spriteRenderers;

    [SerializeField]
    private AudioSource _drop;
    
    [SerializeField]
    private AudioSource _give;
    
    public override IEnumerator AwaitUse()
    {
        if (Stats.Instance.Data[7] == 1)
        {
            Player.Instance.enabled = false;

            if (Stats.Instance.Data[55] == 1)
            {
                yield return SelectWindow.StartSelect("Уже всё?", "Да", "Нет");

                if (!SelectWindow.IsRight)
                {
                    yield return DialogueWindow.StartDialogue(new []
                    {
                        "Хорошо.",
                        "Пожалуй, тут и правда нечего делать.",
                        "Тебе пора."
                    }, false);

                    Blackout.Show();
                    yield return new WaitForSeconds(1);
                    Blackout.Hide();
                    
                    Meta.Instance.IsEndEvil = true;
                    Stats.Instance.Reset();
                    SceneManager.LoadScene("Menu");
                }
                else
                {
                    yield return DialogueWindow.StartDialogue(new []
                    {
                        "Я тебя подожду."
                    }, false);

                    Player.Instance.enabled = true;
                }
                
                yield break;
            }
            
            yield return DialogueWindow.StartDialogue(new []
            {
                "Сейчас я верну тебя назад.",
                "Стоп.",
                "Откуда это у тебя?",
            }, false);

            _drop.Play();
            
            yield return DialogueWindow.StartDialogue(new []
            {
                "(Вы потеряли <Color=\"yellow\">6@лEt</Color>.)",
                "Хм...",
                "Наверное, это ошибка.",
                "Это тестовый предмет.",
                "Сейчас.",
                "...",
                "Вот.*Ты должен был получить его вместо <Color=\"yellow\">\"6@лE\"t</Color>.",
            }, false);
            
            _give.Play();
            
            yield return DialogueWindow.StartDialogue(new []
            {
                "(Вы получили <Color=\"yellow\">Билет</Color>.)",
                "Теперь в следующем прохождении ты увидишь <Color=\"yellow\">Истинную концовку</Color>.",
                "История в твоих руках.",
                "Если захочешь завершить игру, просто поговори со мной снова.",
            }, false);

            Stats.Instance.Data[55] = 1;
            Player.Instance.enabled = true;
        }
        else
        {
            Player.Instance.enabled = false;
            
            yield return DialogueWindow.StartDialogue(new []
            {
                "(Нет проблем.)",
            }, false);
            
            Player.Instance.enabled = true;
        }
    }
}
