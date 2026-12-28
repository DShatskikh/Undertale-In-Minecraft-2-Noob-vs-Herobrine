using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class TrioSpawn : BannedUsable
{
    [SerializeField]
    private GameObject _fivfiv, _nastya, _sheep;
    
    protected override int _id => 17;
    protected override string _message => "/i0А я ему купи арбуз из-за тебя крах экономики сервера!";
    
    private bool _isSpeak;
    
    protected override void Start()
    {
        base.Start();
        if (!gameObject.activeSelf)
            return;

        var data = Stats.Instance.Data;
        if (data[33] == 2)
            _fivfiv.SetActive(false);
        if (data[34] == 2)
            _nastya.SetActive(false);
        if (data[35] == 2)
            _sheep.SetActive(false);

        if (data[33] == 2 && data[34] == 2 && data[35] == 2)
        {
            gameObject.SetActive(false);
            return;
        }

        if (HasPeacefulDialogue(data))
            StartCoroutine(AwaitUse());
    }

    private static bool HasPeacefulDialogue(int[] data) =>
        data[8] == 1 && data[33] == 1 && data[34] == 1 && data[35] == 1;

    public override IEnumerator AwaitUse()
    {
        var data = Stats.Instance.Data;
        if (HasPeacefulDialogue(data))
        {
            Player.Instance.enabled = false;
            
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/j0А я думала, ты пришёл просто выполнить условие Херобрина.",
                "/n0Сначала так и было.",
                "/o0В следующий раз подходи просто так.",
                "/i0А Херобрину передай, что мы сдались.",
                "/i0Подробности ему знать необязательно.",
            }, false);
            
            Player.Instance.enabled = true;
            
            data[8] = 0;
            yield break;
        }
        
        if (data[33] == 2 || data[34] == 2 || data[35] == 2)
        {
            var dialogue = new List<string> { "/n0Я перегнул." };
            if (_fivfiv.activeInHierarchy)
                dialogue.Add("/i0Я сам полез в этот бой.*Дай мне минуту.");
            if (_nastya.activeInHierarchy)
                dialogue.Add("/j0Я думала, мы просто подерёмся.*Мне нужно немного тишины.");
            if (_sheep.activeInHierarchy)
                dialogue.Add("/o0Я пока здесь подожду.");

            if (dialogue.Count == 1)
                yield break;

            Player.Instance.enabled = false;
            yield return DialogueWindow.StartDialogue(dialogue.ToArray(), false);
            Player.Instance.enabled = true;
        }
        else if (data[33] == 1)
        {
            Player.Instance.enabled = false;
            
            EffectHelper.StartDialogueEffect(transform);
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/j0Нубик, присоединяйся.*Сегодня просто болтаем.",
                "/n0Вот это мне нравится.",
            }, false);
            
            Player.Instance.enabled = true;
        }
        else if (data[33] == 3)
        {
            Player.Instance.enabled = false;
            EffectHelper.StartDialogueEffect(transform);
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/j0Готов продолжить?*Мы подождём, если нужно.",
            }, false);

            yield return AwaitBattleChoice("Продолжить бой?");
        }
        else if (data[6] == 1)
        {
            yield return AwaitBan();
        }
        else if (data[5] == 1)
        {
            Player.Instance.enabled = false;
            EffectHelper.StartDialogueEffect(transform);

            if (!_isSpeak)
            {
                yield return DialogueWindow.StartDialogue(new[]
                {
                    "/n0Херобрин сказал, что мне надо вас одолеть.",
                    "/i0А, он всё ещё злится.*Как-то позвал меня на дуэль.",
                    "/j0И мы с Овечкой тоже пришли.",
                    "/n0Так это же трое на одного.",
                    "/o0Ну да.*Мы своих одних не оставляем.",
                }, false);
            }
            else
            {
                yield return DialogueWindow.StartDialogue(new[]
                {
                    "/i0Передумал?*Мы всё ещё втроём.",
                }, false);
            }

            _isSpeak = true;
            yield return AwaitBattleChoice("Выйти против троицы?");
        }
        else
        {
            Player.Instance.enabled = false;
            EffectHelper.StartDialogueEffect(transform);
            yield return DialogueWindow.StartDialogue(new string[] { 
                "/n0Что делаете?",
                "/i0Да так, зависаем.",
            }, false);
            Player.Instance.enabled = true;
        }
    }

    private static IEnumerator AwaitBattleChoice(string prompt)
    {
        yield return SelectWindow.StartSelect(prompt, "Да", "Нет");
        if (SelectWindow.IsRight)
            Player.Instance.enabled = true;
        else
            StartBattleScreen.Transition("Nastya", "Fivfiv", "Sheep");
    }
}
