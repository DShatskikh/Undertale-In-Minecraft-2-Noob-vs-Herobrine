using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class Grox : Enemy
{
    private static readonly string[] Replies =
    {
        "Вы смеётесь над шуткой.*Грокс перестаёт сверлить вас взглядом.",
        "Вы подхватываете его шутку.*Грокс явно не ожидал, что это сработает.",
        "Вы спрашиваете, можно ли оставить изумруды.*Грокс смеётся первым.",
        "Вы предлагаете закончить номер вместе.*Грокс соглашается."
    };

    private static readonly Vector2 DialoguePosition = new(3.82f, 2.71f);

    [SerializeField] private GroxAttacks _attacks;
    [SerializeField] private SpriteRenderer _view;
    [SerializeField] private TextMeshPro _nickname;

    private float _hitFlash;

    private IEnumerator Start()
    {
        var battle = BattleManager.Instance;
        Actions = new List<string> { "Оценить", "Подыграть" };
        Answers = new List<string> { "Грокс АТК 4 ЗЩ 0.*Любит внимание зала.", Replies[0] };
        battle.Enemies.Add(this);
        battle.IsRun = false;

        var replies = 0;
        var wave = 0;

        while (true)
        {
            battle.Message = Relationship > 0
                ? "Грокс готов закончить номер.\nВыберите «Пощада»."
                : _attacks.GetHint(wave);
            Answers[1] = replies < Replies.Length ? Replies[replies] : "Грокс ждёт поклона.";

            yield return battle.AwaitStartTurn();
            yield return new WaitUntil(() => battle.IsEnemyTurn);
            Heart.Instance.gameObject.SetActive(false);

            if (Health <= 0 || (battle.SelectScreenIndex == 3 && battle.MercyIndex == 0 && Relationship > 0))
            {
                yield return AwaitFinish(Health > 0);
                yield return battle.AwaitExit();
                yield break;
            }

            if (battle.SelectScreenIndex == 1 && battle.ActIndex == 1 && Relationship <= 0)
            {
                replies++;
                if (replies == Replies.Length)
                {
                    Relationship = 20;
                    _nickname.color = Color.yellow;
                    yield return EnemyMessageBox.AwaitWriting(DialoguePosition, "Ладно. Пора на поклон.");
                }
            }

            if (Relationship > 0)
                continue;

            yield return _attacks.AwaitWave(wave);
            wave++;
        }
    }

    private IEnumerator AwaitFinish(bool spared)
    {
        var stats = Stats.Instance;
        var inTheatre = stats.LevelName == "Theatre";
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition, spared
            ? "Выступать с тобой оказалось веселее, чем в одиночку."
            : "Всё, сдаюсь. Вот это был разогрев.");
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition,
            inTheatre ? "Возвращайся на своё место. Шоу продолжается!" : "Ладно, беги. Секундомер не ждёт.");

        if (inTheatre)
        {
            stats.TheatreGrox = Stats.GroxShowStage.Show;
        }
        else if (stats.Data[99] == 1)
        {
            var cleared = stats.ClearedGroxLocations ??= new List<string>();
            if (!cleared.Contains(stats.LevelName))
                cleared.Add(stats.LevelName);
        }
    }

    public override void Damage()
    {
        _hitFlash = 0.18f;
        _view.color = new Color(1f, 0.55f, 0.55f);
    }

    private void Update()
    {
        if (_hitFlash <= 0)
            return;

        _hitFlash -= Time.deltaTime;
        if (_hitFlash <= 0)
            _view.color = Color.white;
    }
}
