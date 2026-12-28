using System.Collections;
using UnityEngine;

public sealed class DeveloperRoomGreeting : MonoBehaviour
{
    private static readonly string[] Greeting =
    {
        "Привет игрок.*Я разработчик.",
        "Наверное у тебя много вопросов.",
        "Например что это за место?",
        "Или почему вторая часть так долго не выходила?",
        "В общем это долгая история.",
        "И к сожалению эта комната почти пуста.",
        "Я так и не смог придумать что тут будет.",
        "Пояэтому я решил дать игрокам самим это решить.",
        "Напиши в отзыве если захочешь тут что-то поставить.",
        "Я обязательно это прочту.",
        "Удачи!",
    };

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.TryGetComponent<Player>(out var player) || !player.isActiveAndEnabled)
            return;

        var meta = Meta.Instance;
        if (meta == null || meta.HasSeenDeveloperRoomGreeting || DialogueWindow.Instance || SelectWindow.Instance)
            return;

        StartCoroutine(AwaitGreeting(player, meta));
    }

    private IEnumerator AwaitGreeting(Player player, Meta meta)
    {
        player.enabled = false;
        try
        {
            yield return DialogueWindow.StartDialogue(Greeting, false);

            meta.HasSeenDeveloperRoomGreeting = true;
            SaveManager.Save();
        }
        finally
        {
            if (player)
                player.enabled = true;
        }
    }
}
