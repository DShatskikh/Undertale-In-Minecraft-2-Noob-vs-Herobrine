using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class Grox : Enemy
{
    private static readonly Vector2 DialoguePosition = new(3.82f, 2.71f);

    [SerializeField] private GroxAttacks _attacks;
    [SerializeField] private SpriteRenderer _view;
    [SerializeField] private TextMeshPro _nickname;

    private float _hitFlash;

    private IEnumerator Start()
    {
        var battle = BattleManager.Instance;
        Actions = new List<string> { "Оценить" };
        Answers = new List<string> { "Грокс АТК 4 ЗЩ 5.*Ненавидит Дрима." };
        battle.Enemies.Add(this);
        battle.IsRun = true;

        var replies = 0;
        var wave = 0;

        while (true)
        {
            battle.Message = "Грокс мешает вам спидранить.";

            yield return battle.AwaitStartTurn();
            yield return new WaitUntil(() => battle.IsEnemyTurn);
            Heart.Instance.gameObject.SetActive(false);

            if (Health <= 0 || (battle.SelectScreenIndex == 3 && battle.MercyIndex == 0 && Relationship > 0))
            {
                yield return AwaitFinish(Health > 0);
                yield return battle.AwaitExit();
                yield break;
            }

            if (Relationship > 0)
                continue;

            yield return _attacks.AwaitWave(wave);
            wave++;
        }
    }

    private IEnumerator AwaitFinish(bool spared)
    {
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition,
            "Я еще вернусь!");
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
    
    public override IEnumerator AwaitRun()
    {
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition,
            "Не убегай от меня!");
    }
}
