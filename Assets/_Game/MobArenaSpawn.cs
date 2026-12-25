using System;
using System.Collections;
using UnityEngine;

public sealed class MobArenaSpawn : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Player>())
            return;

        if (Stats.Instance.Data[6] == 1)
            return;
        
        StartCoroutine(AwaitSelect());
    }

    private IEnumerator AwaitSelect()
    {
        Player.Instance.enabled = false;

        yield return SelectWindow.StartSelect("Войти на Моб-арену?\n(Начнётся бой)", "Да", "Нет");

        if (!SelectWindow.IsRight)
        {
            StartBattleScreen.Transition("Mob Arena");
            Stats.Instance.Position = Stats.Instance.Position.AddY(-0.5f);
        }
        else
        {
            Player.Instance.enabled = true;
        }
    }
}
