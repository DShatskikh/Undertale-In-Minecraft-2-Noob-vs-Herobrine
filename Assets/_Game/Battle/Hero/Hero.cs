using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class Hero : Enemy
{
    private const int ConversationActionIndex = 1;
    private const int AdminConversationIndex = 1;
    private static readonly Vector2 DialoguePosition = new(3.82f, 2.71f);
    private static readonly (string Action, string Answer, string[] Replies, bool SkipAttack)[] Conversation =
    {
        ("Спросить", "Вы спрашиваете Героя о сервере.",
            new[]
            {
                "Я пришёл сюда строить с друзьями.",
                "Когда наш дом пропал после сбоя, Админ помог его вернуть.",
                "С тех пор мы стали друзьями.",
            }, false),
        ("Спросить про Админа", "Вы спрашиваете про Админа.",
            new[]
            {
                "Мы тестировали плагины.",
                "Когда ломался портал, меня звали первым.",
                "Так меня и прозвали Героем.",
            }, false),
        ("Спросить про собачку", "Вы спрашиваете про собачку.",
            new[]
            {
                "Это Персик.",
                "Я приручил его в лесу, когда у меня ещё даже дома не было.",
            }, true),
        ("Спросить про Персика", "Вы спрашиваете про Персика.",
            new[]
            {
                "Я люблю его, но я устал играть.",
                "Я пришел сразится с монстром по прозьбе Админа.",
                "Чтобы проверить можно ли его победить.",
            }, false),
        ("Спросить про усталость", "Вы спрашиваете, что держит Героя на сервере.",
            new[]
            {
                "Стоит Админу позвать на помощь, я сразу захожу.",
                "Раньше мы с друзьями тут играли.",
                "Теперь каждый день похож на дежурство.",
            }, false),
        ("Выслушать", "Вы ждёте, пока Герой подберёт слова.",
            new[]
            {
                "Я так устал.",
                "Наверное, я могу выйти.",
                "Только попрощаюсь с Персиком.",
            }, true),
    };

    [SerializeField]
    private AudioClip _theme;

    [SerializeField]
    private GameObject _view;

    [SerializeField]
    private AttacksPool[] _attacks;

    [SerializeField]
    private GameObject _dog, _tear;
    
    [SerializeField]
    private TextMeshPro _nickname;
    
    private IEnumerator Start()
    {
        Actions = new List<string>()
        {
            "Оценить",
            Conversation[0].Action
        };

        Answers = new List<string>()
        {
            "Герой АТК ??? ЗЩ ???.*Крепко сжимает меч.",
            Conversation[0].Answer
        };
        
        Health = 20;
        MaxHealth = 20;
        Relationship = -20;
        
        var battle = BattleManager.Instance;
        battle.Enemies.Add(this);
        battle.IsRun = true;
        MusicManager.Instance.Stop();
        _view.SetActive(false);
        
        var conversationIndex = 0;
        
        // Первая атака героя
        // Черт я надеялся победить первой атакой
        
        battle.IsEnemyTurn = true;
        battle.HideButtons(true);
        battle.MainText.gameObject.SetActive(false);
        Heart.Instance.gameObject.SetActive(true);

        yield return null;
        Heart.Instance.enabled = true;

        yield return _attacks[0].AwaitProcess();
        
        _view.SetActive(true);
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition, "Чёрт, я надеялся победить первой атакой.");
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition, "Придётся выложиться на полную.");
        
        MusicManager.Instance.Play(_theme);
        var index = 1;
        var nextMessage = "Кажется, вас ждёт тяжёлый бой.";
        
        while (true)
        {
            battle.Message = Relationship > 0 ? "Герой опустил меч. Его можно пощадить." : nextMessage;
            nextMessage = "Продолжайте.";

            yield return battle.AwaitStartTurn();
            yield return new WaitUntil(() => battle.IsEnemyTurn);
            Heart.Instance.gameObject.SetActive(false);

            if (Health <= 1)
            {
                Health = 1;
                yield return AwaitExit(false);
                yield break;
            }

            if (Relationship > 0)
            {
                if (battle.SelectScreenIndex == 3 && battle.MercyIndex == 0)
                {
                    yield return AwaitExit(true);
                    yield break;
                }

                continue;
            }

            if (battle.SelectScreenIndex == 1 && battle.ActIndex == ConversationActionIndex)
            {
                var step = Conversation[conversationIndex];
                yield return AwaitDialogue(step.Replies);
                if (conversationIndex == AdminConversationIndex)
                    Answers[0] = "Герой АТК ??? ЗЩ ???.*Защищает игроков от багов.";

                conversationIndex++;

                if (conversationIndex == Conversation.Length)
                {
                    Relationship = 20;
                    _nickname.color = Color.yellow;
                    Actions.RemoveAt(ConversationActionIndex);
                    Answers.RemoveAt(ConversationActionIndex);
                    Answers[0] = "Герой АТК ??? ЗЩ ???.*Он смотрит на Персика и ждёт, когда бой закончится.";
                }
                else
                {
                    Actions[ConversationActionIndex] = Conversation[conversationIndex].Action;
                    Answers[ConversationActionIndex] = Conversation[conversationIndex].Answer;
                }

                if (step.SkipAttack)
                {
                    nextMessage = "Герой задумался о Персике.";
                    continue;
                }
            }
            else
            {
                var reply = battle.SelectScreenIndex switch
                {
                    0 => "Защищайся!",
                    3 => "Ты не сможешь меня пощадить, пока я не захочу.",
                    _ => "...",
                };
                yield return EnemyMessageBox.AwaitWriting(DialoguePosition, reply);
            }

            if (index >= _attacks.Length)
                index = 1;

            yield return battle.AwaitSetFrame(_attacks[0].GetSize);
            yield return _attacks[index].AwaitProcess();
            index++;
        }
    }

    private static IEnumerator AwaitDialogue(params string[] replies)
    {
        foreach (var reply in replies)
        {
            yield return EnemyMessageBox.AwaitWriting(DialoguePosition, reply);
            yield return null;
        }
    }

    private IEnumerator AwaitExit(bool spared)
    {
        MusicManager.Instance.Stop();
        
        _view.GetComponent<Animator>().Play("New State");
        if (!spared)
        {
            yield return AwaitDialogue(
                "Я хотел, чтобы здесь всё работало.",
                "Так и не заметил, что почти перестал играть.",
                "Админ справится.",
                "А мне пора выйти.");
        }

        yield return EnemyMessageBox.AwaitWriting(DialoguePosition,
            "Прощай, Персик.");
        
        _dog.SetActive(true);
        _view.GetComponent<SpriteRenderer>().enabled = false;
        _nickname.gameObject.SetActive(false);

        while (_dog.transform.localPosition.x < 0)
        {
            _dog.transform.localPosition = _dog.transform.localPosition.AddX(Time.deltaTime * 1);
            yield return null;
        }

        yield return new WaitForSeconds(1);
        
        _tear.SetActive(true);
        
        yield return new WaitForSeconds(2);
        
        Stats.Instance.Data[37] = spared ? 1 : 2;

        yield return BattleManager.Instance.AwaitExit();
    }
    
    public override void Damage()
    {
        _view.GetComponent<Animator>().Play("Damage");
    }
}
