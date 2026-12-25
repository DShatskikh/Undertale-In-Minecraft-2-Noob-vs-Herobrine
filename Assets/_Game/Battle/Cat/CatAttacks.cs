using System.Collections;
using UnityEngine;

public sealed class CatAttacks : MonoBehaviour
{
    private enum Attack
    {
        Pounce,
        YarnFromLeft,
        YarnFromRight
    }

    private static readonly Attack[][] Waves =
    {
        new[] { Attack.Pounce, Attack.Pounce, Attack.Pounce, Attack.Pounce, Attack.Pounce },
        new[] { Attack.YarnFromLeft, Attack.YarnFromRight, Attack.YarnFromLeft },
        new[] { Attack.Pounce, Attack.YarnFromRight, Attack.Pounce, Attack.YarnFromLeft, Attack.Pounce }
    };

    private static readonly Vector2 ArenaSize = new(3.3f, 1.75f);
    private const int PawsPerPounce = 3;
    private const float PawSpacing = 1.68f;
    private const float PounceWarningTime = 0.85f;
    private const float PounceHitTime = 0.26f;
    private const int YarnPerVolley = 6;
    private const float YarnWarningTime = 0.45f;
    private const float YarnRollTime = 1.55f;
    private const float YarnInterval = 0.18f;
    private const float YarnMidVolleyGap = 0.3f;
    private const float YarnVolleyTime = YarnRollTime + (YarnPerVolley - 1) * YarnInterval + YarnMidVolleyGap;
    private const float RecoveryTime = 0.35f;

    [SerializeField] private Transform _view;
    [SerializeField] private Shell _paw;
    [SerializeField] private Shell _yarn;

    public IEnumerator AwaitWave(int waveIndex)
    {
        var battle = BattleManager.Instance;
        var heart = Heart.Instance;
        var frame = battle.GetFrame;
        var attacks = Waves[waveIndex % Waves.Length];
        var restPosition = _view.localPosition;

        yield return battle.AwaitSetFrame(ArenaSize);
        var arena = frame.GetComponent<SpriteRenderer>().bounds;

        heart.GravityDirection = Vector2.down;
        heart.transform.position = new Vector3(arena.center.x, arena.min.y + 0.38f, 0);
        heart.enabled = true;
        heart.gameObject.SetActive(true);

        float duration = 0;
        foreach (var attack in attacks)
        {
            duration += attack == Attack.Pounce
                ? PounceWarningTime + PounceHitTime + RecoveryTime
                : YarnWarningTime + YarnVolleyTime + RecoveryTime;
        }

        battle.Progress = 0;
        battle.ProgressMultiply = 100f / duration;

        var hazards = new GameObject("Cat hazards").transform;
        hazards.SetParent(transform, true);

        foreach (var attack in attacks)
        {
            if (attack == Attack.Pounce)
                yield return AwaitPounce(arena, restPosition, hazards);
            else
                yield return AwaitYarnRoll(arena, attack == Attack.YarnFromLeft, hazards);
        }

        Destroy(hazards.gameObject);
        battle.Progress = 100;
    }

    private IEnumerator AwaitPounce(Bounds arena, Vector3 restPosition, Transform hazards)
    {
        var halfSpan = (PawsPerPounce - 1) * PawSpacing * 0.5f;
        var edgePadding = halfSpan + 0.6f;
        var target = Mathf.Clamp(Heart.Instance.transform.position.x, arena.min.x + edgePadding, arena.max.x - edgePadding);
        var paws = new Shell[PawsPerPounce];
        var markers = new SpriteRenderer[PawsPerPounce];
        for (int i = 0; i < paws.Length; i++)
        {
            var x = target - halfSpan + i * PawSpacing;
            paws[i] = Instantiate(_paw, new Vector3(x, arena.min.y + 0.56f, 0), Quaternion.identity, hazards);
            paws[i].GetComponent<Collider2D>().enabled = false;
            markers[i] = paws[i].GetComponent<SpriteRenderer>();
        }

        _view.localPosition = restPosition + Vector3.down * 0.09f;
        yield return AwaitWarning(PounceWarningTime, markers);

        var reach = Mathf.Clamp((target - _view.position.x) * 0.13f, -0.27f, 0.27f);
        _view.localPosition = restPosition + new Vector3(reach, -0.28f, 0);
        foreach (var paw in paws)
            paw.GetComponent<Collider2D>().enabled = true;

        yield return new WaitForSeconds(PounceHitTime);

        foreach (var paw in paws)
            Despawn(paw);

        _view.localPosition = restPosition;
        yield return new WaitForSeconds(RecoveryTime);
    }

    private IEnumerator AwaitYarnRoll(Bounds arena, bool fromLeft, Transform hazards)
    {
        const float edgePadding = 0.35f;
        var y = arena.min.y + edgePadding;
        var left = new Vector3(arena.min.x + edgePadding, y, 0);
        var right = new Vector3(arena.max.x - edgePadding, y, 0);
        var start = fromLeft ? left : right;
        var end = fromLeft ? right : left;
        var yarns = new Shell[YarnPerVolley];
        yarns[0] = Instantiate(_yarn, start, Quaternion.identity, hazards);
        yarns[0].GetComponent<Collider2D>().enabled = false;
        yield return AwaitWarning(YarnWarningTime, yarns[0].GetComponent<SpriteRenderer>());

        yarns[0].GetComponent<Collider2D>().enabled = true;
        var spin = Mathf.Sign(start.x - end.x) * Vector3.Distance(start, end) / edgePadding * Mathf.Rad2Deg;
        for (float elapsed = 0; elapsed < YarnVolleyTime; elapsed += Time.deltaTime)
        {
            for (int i = 0; i < yarns.Length; i++)
            {
                var age = elapsed - i * YarnInterval - (i >= YarnPerVolley / 2 ? YarnMidVolleyGap : 0f);
                if (age < 0)
                    break;

                if (age >= YarnRollTime)
                {
                    if (yarns[i])
                    {
                        Despawn(yarns[i]);
                        yarns[i] = null;
                    }

                    continue;
                }

                if (!yarns[i])
                {
                    yarns[i] = Instantiate(_yarn, start, Quaternion.identity, hazards);
                    yarns[i].GetComponent<Collider2D>().enabled = true;
                }

                var fraction = age / YarnRollTime;
                yarns[i].transform.SetPositionAndRotation(
                    Vector3.Lerp(start, end, fraction),
                    Quaternion.Euler(0, 0, spin * fraction));
            }

            yield return null;
        }

        foreach (var yarn in yarns)
        {
            if (yarn)
                Despawn(yarn);
        }

        yield return new WaitForSeconds(RecoveryTime);
    }

    private static void Despawn(Shell shell)
    {
        shell.gameObject.SetActive(false);
        Destroy(shell.gameObject);
    }

    private static IEnumerator AwaitWarning(float duration, params SpriteRenderer[] sprites)
    {
        var solid = sprites[0].color;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            var pulse = Mathf.PingPong(elapsed * 5, 1);
            var color = new Color(solid.r, solid.g, solid.b, solid.a * Mathf.Lerp(0.35f, 0.7f, pulse));
            foreach (var sprite in sprites)
                sprite.color = color;

            yield return null;
        }

        foreach (var sprite in sprites)
            sprite.color = solid;
    }
}
