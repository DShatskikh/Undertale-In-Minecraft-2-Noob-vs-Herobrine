using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AdminEnemy : Enemy
{
    [SerializeField]
    private AudioClip _theme;

    [SerializeField]
    private GameObject[] _attacks;

    [SerializeField]
    private Animator _view;

    [SerializeField]
    private TextMeshPro _nickname;

    [SerializeField]
    private Transform _lightLine;

    private float _lightLineTimer = 4;
    
    public bool IsJumpedPlatform;
    
    private IEnumerator Start()
    {
        Actions = new List<string>()
        {
            "Оценить",
            "Говорить"
        };

        Answers = new List<string>()
        {
            "<color=red>Админ</color> АТК ?? ЗЩ ??.*Ждёт вашего хода.",
            "Вы просите <color=red>Админа</color> <color=yellow>пощадить</color> вас.*(Это работает.)",
        };

        Relationship = -20;

        BattleManager.Instance.Enemies.Add(this);
        BattleManager.Instance.IsRun = Stats.Instance.Opening != Stats.OpeningStage.AdminTutorial;
        MusicManager.Instance.Play(_theme);
        
        BattleManager.Instance.IsEnemyTurn = true;
        BattleManager.Instance.MainText.gameObject.SetActive(false);
        BattleManager.Instance.HideButtons(true);
        BattleManager.Instance.SetFrame(new Vector2(4, 1.75f));
        Heart.Instance.enabled = true;
        Heart.Instance.transform.position = new Vector3(0, -3.393f);
        
        BattleManager.Instance.Progress = 0;

        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Привет, я Админ.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Я тепнул тебя на PVP арену чтобы показать как драться.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Посмотри на это синее сердечко это ты.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Для начала попробуй взять то яблоко.");
        
        _attacks[3].SetActive(true);
        yield return  new WaitUntil(() => IsJumpedPlatform);
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Не плохо.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Чтобы завершить ход противника нужно заполнить <color=#0056FF>Прогресс хода</color> на <color=#FFA600>100%</color>.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Это просто.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Стой близко к атаке или жди пока шкала не заполнится сама.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Попробуй.");
        
        _attacks[3].SetActive(false);
        
        // Медленно летит топор
        _attacks[0].SetActive(true);
        yield return new WaitUntil(() => BattleManager.Instance.Progress >= 100);
        _attacks[0].SetActive(false);
        yield return BattleManager.Instance.AwaitSetFrame(new Vector2(2, 1));
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Неплохо.");
        
        // стой средне гигантский топор
        BattleManager.Instance.Progress = 0;
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "А теперь я покажу <color=#FFA600>особые атаки</color>.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "<color=#00ECFF>Замри</color>.");
        _attacks[1].SetActive(true);
        yield return new WaitForSeconds(3);
        
        // двигайся
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "<color=#FF9800>Двигайся</color>.");
        _attacks[2].SetActive(true);
        yield return new WaitForSeconds(3);
        
        BattleManager.Instance.Progress = 100;

        if (Stats.Instance.HP > 17)
        {
            yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
                "У тебя не плохо получается.");
        }
        else
        {
            yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
                "Над этим тебе еще нужно поработать.");
        }
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Теперь твой ход.");
        
        yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Помни разговор может решить любой конфликт.");
        
        BattleManager.Instance.Message = "Выберите <color=yellow>ДЕЙСТВИЯ</color> чтобы расположить <color=red>Админа</color>.";
        
        while (true)
        {
            // Не плохо
            // Админ щадит вас
            // Когда ник противника становится желтым нажми пощада чтобы закончить бой
            // Молодец, я горжусь тобой
            
            yield return BattleManager.Instance.AwaitStartTurn();
            yield return new WaitUntil(() => BattleManager.Instance.IsEnemyTurn);
            Heart.Instance.gameObject.SetActive(false);

            if (BattleManager.Instance.SelectScreenIndex == 0)
            {
                yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
                    "Пхахпха я в креативе.");
            }
            else if (BattleManager.Instance.SelectScreenIndex == 3
                && BattleManager.Instance.MercyIndex == 0
                && Relationship > 0)
            {
                yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
                    "Ты готов.");
                
                Stats.Instance.Data[70] = 2;
                if (Stats.Instance.Opening == Stats.OpeningStage.AdminTutorial)
                    Stats.Instance.Opening = Stats.OpeningStage.Spawn;

                yield return BattleManager.Instance.AwaitExit();
            }
            else if (BattleManager.Instance.SelectScreenIndex == 1
                     && Relationship < 0)
            {
                yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
                    "Ты всё правильно понял.");

                Relationship = 10;
                Answers[1] = "В этом не было нужды";
                _nickname.color = Color.yellow;
                BattleManager.Instance.Message = "Выберите <color=yellow>ПОЩАДА</color> чтобы закончить бой.";
            }
            else
            {
                yield return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
                    "...");
            }
        }
    }

    private void Update()
    {
        if (_lightLineTimer > 0)
        {
            _lightLineTimer -= Time.deltaTime;

            if (_lightLineTimer < 0)
            {
                _lightLine.localPosition = _lightLine.localPosition.SetX(-0.984f);
            }
        }
        else
        {
            if (_lightLine.localPosition.x < 0.004f)
            {
                _lightLine.localPosition = _lightLine.localPosition.AddX(Time.deltaTime);
            }
            else
            {
                _lightLineTimer = 7;
            }
        }
    }

    public override IEnumerator AwaitRun()
    {
        Stats.Instance.Data[70] = 2;
        
        return EnemyMessageBox.AwaitWriting(new Vector2(3.82f, 2.71f), 
            "Куда же ты?.");
    }
}
