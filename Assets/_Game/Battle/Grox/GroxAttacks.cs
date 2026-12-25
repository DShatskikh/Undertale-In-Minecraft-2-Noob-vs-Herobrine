using System;
using System.Collections;
using UnityEngine;

public sealed class GroxAttacks : MonoBehaviour
{
    private static readonly Vector2 ArenaSize = new(3.35f, 1.75f);
    private static readonly int[] EmeraldOpenPairs = { 1, 3, 2, 0 };
    private static readonly int[] SpotlightSafeLanes = { 2, 3, 1, 2 };
    private const int LaneCount = 5;
    private const float EmeraldWarning = 0.72f;
    private const float EmeraldFall = 0.78f;
    private const int SoundPairs = 3;
    private const float SoundWarning = 0.62f;
    private const float SoundTravel = 1.44f;
    private const float SoundInterval = 0.68f;
    private const float SpotlightWarning = 0.9f;
    private const float SpotlightHold = 0.31f;
    private const float Recovery = 0.22f;

    [SerializeField] private Shell _emerald;
    [SerializeField] private Shell _soundWave;
    [SerializeField] private Shell _spotlight;

    public string GetHint(int wave) => (wave % 3) switch
    {
        0 => "Грокс готовит изумрудный дождь.\nИщите проход между изумрудами.",
        1 => "Грокс прибавляет звук.\nПерепрыгивайте через низкие волны.",
        _ => "Грокс включает софиты.\nУкройтесь в тёмной полосе."
    };

    public IEnumerator AwaitWave(int round)
    {
        var battle = BattleManager.Instance;
        var heart = Heart.Instance;
        yield return battle.AwaitSetFrame(ArenaSize);
        var arena = battle.GetFrame.GetComponent<SpriteRenderer>().bounds;

        heart.GravityDirection = Vector2.down;
        heart.transform.position = new Vector3(arena.center.x, arena.min.y + 0.38f, 0);
        heart.enabled = true;
        heart.gameObject.SetActive(true);

        var hazards = new GameObject("Grox hazards").transform;
        hazards.SetParent(transform, true);

        battle.Progress = 0;
        switch (round % 3)
        {
            case 0:
                battle.ProgressMultiply = 100f / (EmeraldOpenPairs.Length * (EmeraldWarning + EmeraldFall + Recovery));
                foreach (var openPair in EmeraldOpenPairs)
                    yield return AwaitEmeralds(arena, openPair, hazards);
                break;
            case 1:
                battle.ProgressMultiply = 100f / (SoundPairs * (SoundWarning + SoundTravel + SoundInterval + Recovery));
                for (int pair = 0; pair < SoundPairs; pair++)
                    yield return AwaitSoundPair(arena, pair % 2 == 0, hazards);
                break;
            default:
                battle.ProgressMultiply = 100f / (SpotlightSafeLanes.Length * (SpotlightWarning + SpotlightHold + Recovery));
                foreach (var safeLane in SpotlightSafeLanes)
                    yield return AwaitSpotlights(arena, safeLane, hazards);
                break;
        }

        Destroy(hazards.gameObject);
        battle.Progress = 100;
    }

    private IEnumerator AwaitEmeralds(Bounds arena, int openPair, Transform hazards)
    {
        var gems = new Shell[LaneCount - 2];
        var gemIndex = 0;
        var top = arena.max.y - 0.29f;
        var bottom = arena.min.y + 0.18f;
        for (int lane = 0; lane < LaneCount; lane++)
        {
            if (lane == openPair || lane == openPair + 1)
                continue;

            gems[gemIndex++] = Spawn(_emerald, new Vector3(LaneX(arena, lane), top, 0), hazards);
        }

        yield return AwaitWarning(gems, EmeraldWarning);

        foreach (var gem in gems)
            gem.GetComponent<Collider2D>().enabled = true;

        for (float elapsed = 0; elapsed < EmeraldFall; elapsed += Time.deltaTime)
        {
            var y = Mathf.Lerp(top, bottom, elapsed / EmeraldFall);
            foreach (var gem in gems)
            {
                var position = gem.transform.position;
                gem.transform.position = new Vector3(position.x, y, position.z);
            }

            yield return null;
        }

        Despawn(gems);
        yield return new WaitForSeconds(Recovery);
    }

    private IEnumerator AwaitSoundPair(Bounds arena, bool fromLeft, Transform hazards)
    {
        var startX = fromLeft ? arena.min.x + 0.32f : arena.max.x - 0.32f;
        var endX = fromLeft ? arena.max.x - 0.32f : arena.min.x + 0.32f;
        var floor = arena.min.y;
        var low = Spawn(_soundWave, new Vector3(startX, floor + 0.34f, 0), hazards);
        var high = Spawn(_soundWave, new Vector3(startX, floor + 1.63f, 0), hazards);
        low.GetComponent<SpriteRenderer>().flipX = fromLeft;
        high.GetComponent<SpriteRenderer>().flipX = fromLeft;
        var pair = new[] { low, high };

        yield return AwaitWarning(pair, SoundWarning);
        var highSprite = high.GetComponent<SpriteRenderer>();
        var solid = highSprite.color;
        highSprite.color = new Color(solid.r, solid.g, solid.b, 0.42f);
        var lowHitbox = low.GetComponent<Collider2D>();
        var highHitbox = high.GetComponent<Collider2D>();
        lowHitbox.enabled = true;

        for (float elapsed = 0; elapsed < SoundInterval + SoundTravel; elapsed += Time.deltaTime)
        {
            if (elapsed < SoundTravel)
                low.transform.position = new Vector3(Mathf.Lerp(startX, endX, elapsed / SoundTravel), floor + 0.34f, 0);
            else if (low.gameObject.activeSelf)
                low.gameObject.SetActive(false);

            if (elapsed >= SoundInterval)
            {
                if (!highHitbox.enabled)
                {
                    highHitbox.enabled = true;
                    highSprite.color = solid;
                }

                var progress = (elapsed - SoundInterval) / SoundTravel;
                high.transform.position = new Vector3(Mathf.Lerp(startX, endX, progress), floor + 1.63f, 0);
            }

            yield return null;
        }

        Despawn(pair);
        yield return new WaitForSeconds(Recovery);
    }

    private IEnumerator AwaitSpotlights(Bounds arena, int safeLane, Transform hazards)
    {
        var lights = new Shell[LaneCount - 1];
        var lightIndex = 0;
        for (int lane = 0; lane < LaneCount; lane++)
        {
            if (lane != safeLane)
                lights[lightIndex++] = Spawn(_spotlight, new Vector3(LaneX(arena, lane), arena.center.y, 0), hazards);
        }

        yield return AwaitWarning(lights, SpotlightWarning);
        foreach (var light in lights)
            light.GetComponent<Collider2D>().enabled = true;

        yield return new WaitForSeconds(SpotlightHold);
        Despawn(lights);
        yield return new WaitForSeconds(Recovery);
    }

    private static float LaneX(Bounds arena, int lane)
    {
        return arena.min.x + arena.size.x * (lane + 0.5f) / LaneCount;
    }

    private static Shell Spawn(Shell prefab, Vector3 position, Transform parent)
    {
        var shell = Instantiate(prefab, position, Quaternion.identity, parent);
        shell.GetComponent<Collider2D>().enabled = false;
        return shell;
    }

    private static IEnumerator AwaitWarning(Shell[] shells, float duration)
    {
        var sprites = Array.ConvertAll(shells, shell => shell.GetComponent<SpriteRenderer>());
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            var opacity = Mathf.Lerp(0.35f, 0.7f, Mathf.PingPong(elapsed * 5, 1));
            foreach (var sprite in sprites)
                sprite.color = new Color(1, 1, 1, opacity);

            yield return null;
        }

        foreach (var sprite in sprites)
            sprite.color = Color.white;
    }

    private static void Despawn(Shell[] shells)
    {
        foreach (var shell in shells)
        {
            shell.gameObject.SetActive(false);
            Destroy(shell.gameObject);
        }
    }
}
