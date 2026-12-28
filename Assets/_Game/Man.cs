using System.Collections;

public sealed class Man : Usable
{
    private static readonly string[][] Conversations =
    {
        new[]
        {
            "Ты попал в Мета-мир.*Это каркас игры.*Его не видит игрок.",
        },
        new[]
        {
            "Я NPC который хранит скрипты, как кролики из WoW.",
        },
        new[]
        {
            "Почему ты еще тут?",
        },
    };

    private int _conversationIndex;

    public override IEnumerator AwaitUse()
    {
        var player = Player.Instance;
        if (!player || !player.isActiveAndEnabled || DialogueWindow.Instance)
            yield break;

        player.enabled = false;
        try
        {
            yield return DialogueWindow.StartDialogue(Conversations[_conversationIndex], false);

            if (_conversationIndex < Conversations.Length - 1)
                _conversationIndex++;
        }
        finally
        {
            if (player)
                player.enabled = true;
        }
    }
}
