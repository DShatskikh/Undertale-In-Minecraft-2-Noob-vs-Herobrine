using UnityEngine;

public sealed class GroxSpeedrun : MonoBehaviour
{
    [SerializeField]
    private GameObject _danger;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private int _state;

    private float _timer = 1;

    private void Start()
    {
        var stats = Stats.Instance;
        if (stats.Data[99] == 0 || stats.ClearedGroxLocations?.Contains(gameObject.scene.name) == true)
        {
            gameObject.SetActive(false);
            return;
        }

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (_state == 0)
        {
            _timer -= Time.deltaTime;

            if (_timer < 0)
            {
                _state = 1;
                _timer = 1;
            }
        }
        else if (_state == 1)
        {
            _danger.SetActive(true);
            _spriteRenderer.flipX = transform.position.x > Player.Instance.transform.position.x;

            _timer -= Time.deltaTime;

            if (_timer < 0)
            {
                _state = 2;
                _timer = 1;
                _danger.SetActive(false);
            }
        }
        else if (_state == 2)
        {
            _animator.Play("Run (Grox Speedrun)");
            _spriteRenderer.flipX = transform.position.x > Player.Instance.transform.position.x;

            transform.position =
                Vector2.MoveTowards(transform.position, Player.Instance.transform.position,
                    Time.deltaTime * 2);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_state != 2 || !other.TryGetComponent<Player>(out var player) || !player.enabled)
            return;

        _animator.Play("Stay (Grox Speedrun)");
        _state = 3;

        StartBattleScreen.Transition("Grox");
    }
}
