using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CatEnemy : Enemy
{
    private static readonly string[] PetReactions =
    {
        "Вы гладите Котика.*Ему это понравилось.",
        "Вы гладите Котика.*Он слегка мурчит.",
        "Вы гладите Котика.*Он мурчит.",
        "Вы гладите Котика.*Он больше не хочет драться."
    };

    private static readonly Vector2 DialoguePosition = new(4.8f, 1.49f);

    [SerializeField]
    private AudioClip _theme;
    
    [SerializeField]
    private CatAttacks _attacks;

    [SerializeField]
    private TextMeshPro _nickname;

    private IEnumerator Start()
    {
        var battle = BattleManager.Instance;
        battle.Enemies.Add(this);
        battle.IsRun = false;
        MusicManager.Instance.Play(_theme);

        var petCount = 0;
        var attackIndex = 0;

        while (true)
        {
            battle.Message = Relationship > 0
                ? "Котик готов закончить бой.\nВыберите «Пощада»."
                : "Эта битва будет легендарной!";
            Answers[1] = petCount < PetReactions.Length ? PetReactions[petCount] : PetReactions[^1];

            yield return battle.AwaitStartTurn();
            yield return new WaitUntil(() => battle.IsEnemyTurn);
            Heart.Instance.gameObject.SetActive(false);

            if (battle.SelectScreenIndex == 3 && battle.MercyIndex == 0 && Relationship > 0)
            {
                yield return AwaitWin();
                yield break;
            }

            if (battle.SelectScreenIndex == 1 && battle.ActIndex == 1 && Relationship <= 0)
            {
                petCount++;
                if (petCount == PetReactions.Length)
                {
                    Relationship = 20;
                    _nickname.color = Color.yellow;
                    yield return EnemyMessageBox.AwaitWriting(DialoguePosition, "Мр-р. Всё, сдаюсь.");
                }
            }

            if (Relationship > 0)
                continue;

            yield return _attacks.AwaitWave(attackIndex);
            attackIndex++;
        }
    }

    private IEnumerator AwaitWin()
    {
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition, "Ты победил!");
        yield return EnemyMessageBox.AwaitWriting(DialoguePosition, "Я пройду игру за тебя.");

        var stats = Stats.Instance;
        stats.Data[90] = 1;
        stats.Data[36] = 1;
        stats.IsCatOutroPending = true;
        SaveManager.Save();
        YandexAnalytics.Instance.Send("Победили", ID);
        SceneManager.LoadScene("Outro 2", LoadSceneMode.Single);
    }
}
