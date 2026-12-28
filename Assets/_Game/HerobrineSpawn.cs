using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class HerobrineSpawn : BannedUsable
{
    [SerializeField]
    private GameObject _notch;

    [SerializeField]
    private GameObject _miss;
    
    protected override int _id => 11;
    protected override string _message => "/y0На спавне не работает ПВП.";

    private bool _isSpeak;
    private MoverEntity _mover;
    
    private IEnumerator Start()
    {
        base.Start();
        _mover = GetComponent<MoverEntity>();
        _mover.StartMove();
        
        if (Stats.Instance.IsHerobrineDefeated)
        {
            _mover.StopMove();
            Player.Instance.enabled = false;
            Player.Instance.SetFlex(true);
            // GetComponent<SpriteRenderer>().enabled = false;
            _notch.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/y0Ладно.*Я проиграл.",
                "/y0Я сломал твой дом просто потому что мог.",
                "/y0Извини.",
            }, false);
            
            yield return DialogueWindow.StartDialogue(new[]
            {
                "/t0Приходи вечером в кафе.*Отметим твою победу.",
                "/t0Кто за стойкой, ты уже знаешь."
            }, false);
            
            Blackout.Show();
            yield return new WaitForSeconds(1);
            SceneManager.LoadScene("Outro 1");
        }
    }

    public override IEnumerator AwaitUse()
    {
        _mover.StopMove();
        GetComponent<SpriteRenderer>().flipX = transform.position.x > Player.Instance.transform.position.x;
        
        if (Stats.Instance.Data[6] == 1)
        {
            yield return AwaitBan();
        }
        else if (Stats.Instance.Data[31] != 1 || Stats.Instance.Data[32] != 1 || Stats.Instance.Data[33] != 1)
        {
            if (Stats.Instance.Data[5] == 0)
            {
                Player.Instance.enabled = false;
                EffectHelper.StartDialogueEffect(transform);
                yield return DialogueWindow.StartDialogue(new[]
                {
                    "/n0Я всё утро строил этот дом.*Зачем ты его сломал?",
                    "/y0Всё утро?*На приват хватило бы минуты.",
                    "/n0Получай.",
                }, false);
             
                // (Бьёт)
                yield return AwaitFakeAttack();
                
                yield return DialogueWindow.StartDialogue(new[]
                {
                    "/y0Ха-ха.", 
                    "/y0На спавне не работает ПВП.",
                    "/y0Давай ещё раз, вдруг включится.",
                }, false);

                yield return AwaitFakeAttack();
                yield return AwaitFakeAttack();
                
                // (Подлетает Нотч)
                _notch.transform.localPosition = transform.position.x < Player.Instance.transform.position.x 
                    ? new Vector3(-1.01000023f,0,0) : new Vector3(1.01000023f,0,0);
                _notch.GetComponentInChildren<SpriteRenderer>().flipX = GetComponent<SpriteRenderer>().flipX;
                _notch.SetActive(true);

                yield return new WaitForSeconds(1.5f);
                GetComponent<SpriteRenderer>().flipX = !GetComponent<SpriteRenderer>().flipX;

                yield return new WaitForSeconds(1f);
            
                yield return DialogueWindow.StartDialogue(new[]
                {
                    "/t0Я тут вас случайно подслушал.",
                    "/t0Херобрин не обижай Нубика.",
                    "/y0Ага еще чего?",
                    "/t0Давай заключим пари.",
                    "/t0Если Нубик сегодня тебя победит, то ты извинишься перед ним.",
                    "/t0И даже не знаю.",
                    "/t0Может откроешь кафе и отработаешь там один день?",
                    "/y0Ну хорошо, тогда если выйграю я то ты.",
                    "/y0Добавишь в игру летающих свиней.",
                    "/y0Но только пусть сперва.",
                    "/y0Он победит игроков которые мне не нравятся.",
                    "/t0По рукам.",
                    "/t0Нубик, я верю в тебя.",
                }, false);
            
                // (Улетает)
                _notch.GetComponent<Animator>().Play("Notch Fly Up");
                yield return new WaitForSeconds(1f);
                _notch.SetActive(false);
                
                GetComponent<SpriteRenderer>().flipX = !GetComponent<SpriteRenderer>().flipX;
            
                yield return DialogueWindow.StartDialogue(new[]
                {
                    "/n0И что это было?",
                }, false);
                
                Stats.Instance.Data[5] = 1;
                Player.Instance.enabled = true;
            }
            else
            {
                Player.Instance.enabled = false;
                var message = "/y0Одолей ещё ";

                if (Stats.Instance.Data[2] == 1)
                {
                    message = "/y0<color=red>Ещё</color> ";
                }
                
                if (Stats.Instance.Data[33] == 0)
                {
                    message += "<sprite=0>";
                    message += "<sprite=1>";
                    message += "<sprite=2>";
                }
                
                if (Stats.Instance.Data[31] == 0)
                {
                    message += "<sprite=3>";
                }
                
                if (Stats.Instance.Data[32] == 0)
                {
                    message += "<sprite=4>";
                }
                
                message += ".";
                
                EffectHelper.StartDialogueEffect(transform);
                yield return DialogueWindow.StartDialogue(new[]
                {
                    message,
                }, false);
                
                Player.Instance.enabled = true;
            }
        }
        else
        {
            Player.Instance.enabled = false;

            if (Stats.Instance.Data[36] == 0)
            {
                if (!_isSpeak)
                {
                    EffectHelper.StartDialogueEffect(transform);
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/n0Я всех победил!",
                        "/y0Ха-ха.*Это лучший день в моей жизни!",
                        "/y0Хорошо, я сражусь с тобой.",
                    }, false);
                }
            
                _isSpeak = true;
            
                yield return SelectWindow.StartSelect("Сразиться?", "Да", "Нет");

                if (!SelectWindow.IsRight)
                {
                    StartBattleScreen.Transition("Herobrine");
                }
                else
                {
                    Player.Instance.enabled = true;
                }
            }
            else
            {
                if (Stats.Instance.Data[46] == 0)
                {
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/y0Ты пришел чтобы поплакаться?",
                        "/n0Нет! Я пришел взять реванш!",
                        "/n0Нотч не говорил про количество попыток!",
                        "/y0Черт.",
                    }, false);

                    Stats.Instance.Data[46] = 1;
                }
                else
                {
                    yield return DialogueWindow.StartDialogue(new string[]
                    {
                        "/y0Опять ты.",
                    }, false);
                }
                
                yield return SelectWindow.StartSelect("Сразиться?", "Да", "Нет");

                if (!SelectWindow.IsRight)
                {
                    StartBattleScreen.Transition("Herobrine");
                }
                else
                {
                    Player.Instance.enabled = true;
                }
            }
        }
        
        _mover.StartMove();
    }

    private IEnumerator AwaitFakeAttack()
    {
        yield return Player.Instance.WaitAttack();
        _miss.SetActive(true);
        yield return new WaitForSeconds(0.5f);

        var progress = 0f;

        while (progress < 1)
        {
            progress += Time.deltaTime * 2;
            _miss.transform.localScale = _miss.transform.localScale.SetY(1 + progress);
            _miss.GetComponent<TextMeshPro>().color = new Color(1, 1, 1, 1 - progress);
            yield return null;
        }
                
        _miss.SetActive(false);
        yield return new WaitForSeconds(0.5f);
    }
}
