using System.Collections;
using UnityEngine;

public sealed class Cat : Usable
{
    [SerializeField]
    private AudioSource _evilSFX;

    private bool _isShowCat => Meta.Instance.IsEndOldSpawn && (Meta.Instance.IsEndPacifist || Meta.Instance.IsEndGenocide);
    
    private IEnumerator Start()
    {
        if (Stats.Instance.Data[6] == 1 || !_isShowCat || Stats.Instance.Data[90] == 1 || Stats.Instance.Data[99] == 1)
        {
            gameObject.SetActive(false);
            yield break;
        }
        
        Player.Instance.enabled = false;
        Player.Instance.SetFlex(true);
        
        yield return null;

        Player.Instance.transform.position = new Vector3(0.540000021f, 0, 0);

        if (!Meta.Instance.IsEndEvil)
        {
            MusicManager.Instance.Stop();

            yield return null;

            yield return DialogueWindow.StartDialogue(new[]
            {
                "/c0<b>Мяу.",
                "/n0Котик?",
                "Этот котик пытается сказать что вы должны встать на <Color=\"red\">ПУТЬ ЗЛА</Color>.", // Ты прячешься от своего могущества
                "/n0Котик, что ты такое мяукаешь?",
                "Вы должны забанить Херобрина за то что он разрушил ваш дом.", // <Color="red">Палку Админа</Color>
                "И за одно всех игроков.", // <Color="red">Палку Админа</Color>
                "Ведь кого защищает эта система?",
                "Вы должны сломать её и показать им всем своё МОГУЩЕСТВО!",
                "/n0Котик это ты сказал?",
                "/c0<b>Мяу?",
            }, false);

            // Выбор
            yield return AwaitSelectEvil();
        }
        else
        {
            yield return null;
            
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/c0Я должен тебе признаться...",
                "/c0Это я направил тебя в Мета мир чтобы ты смог получить истинную концовку...",
                "/c0На самом деле я необычный кот.*У меня есть силы.",
                "/c0Силы, чтобы победить Херобрина и пройти за тебя игру.",
                "/n0Котик, что ты такое мяукаешь?",
                "/c0Но для этого ты должен победить меня.",
            }, false);

            yield return AwaitUse();
            yield break;
        }

        Player.Instance.enabled = true;
    }

    private IEnumerator AwaitSelectEvil()
    {
        yield return SelectWindow.StartSelect("Встать на путь <Color=\"red\">ПУТЬ ЗЛА</Color>?", "Да", "Нет");

        if (!SelectWindow.IsRight)
        {
            yield return AwaitEvil();
        }
        else
        {
            yield return DialogueWindow.StartDialogue(new[]
            {
                "(Вы сохранили свою доброту, <waitfor=1.0>но потеряли новый контент.)",
                "(Вы можете встать на путь зла в следующем прохождении.)",
                "(Или еще раз поговорив с котиком.)"
            }, false);
        }
    }
    
    public override IEnumerator AwaitUse()
    {
        if (Meta.Instance.IsEndEvil)
        {
            Player.Instance.enabled = false;
            
            yield return SelectWindow.StartSelect("Сразиться с Котиком?", "Сразиться", "Отойти");

            if (!SelectWindow.IsRight)
            {
                StartBattleScreen.Transition("Cat");
                yield break;
            }

            Player.Instance.enabled = true;
        }
        else
        {
            Player.Instance.enabled = false;
            yield return AwaitSelectEvil();
            Player.Instance.enabled = true;
        }
    }

    private IEnumerator AwaitEvil()
    {
        yield return DialogueWindow.StartDialogue(new[]
        {
            "<speed=0.15>(Вы встали на <Color=\"red\">ПУТЬ ЗЛА</Color>.)"
        }, false);

        _evilSFX.Play();

        var view = GetComponent<SpriteRenderer>();
        
        // Исчезновение
        while (view.color.a > 0)
        {
            view.color = view.color.AddA(-Time.deltaTime);

            yield return null;
        }

        Stats.Instance.Data[6] = 1;
        gameObject.SetActive(false);
        Player.Instance.enabled = true;
    }
}
