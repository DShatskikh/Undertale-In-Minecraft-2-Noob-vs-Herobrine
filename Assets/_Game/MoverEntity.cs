using UnityEngine;
using Random = UnityEngine.Random;

public sealed class MoverEntity : MonoBehaviour
{
    [SerializeField]
    private float _maxX = 1, _maxY = 1, _minX = -1, _minY = -1;

    private float _stayDelay;
    private bool _isMove;
    private Vector2 _target;
    private Animator _animator;
    private SpriteRenderer _view;
    private float _speed = 1;
    
    private void Start()
    {
        _animator = GetComponent<Animator>();
        _view = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _animator.SetBool("IsMove", _isMove);
        
        if (_stayDelay > 0)
        {
            _stayDelay -= Time.deltaTime;
            return;
        }

        if (_isMove)
        {
            transform.position = Vector2.MoveTowards(transform.position, _target, Time.deltaTime * _speed);

            if (transform.position == (Vector3)_target)
            {
                _isMove = false;
                _stayDelay = Random.Range(2, 4);
            }
        }
        else
        {
            _isMove = true;

            _speed = Random.Range(1f, 2f);
            var direction = Random.Range(0, 4);

            if (direction == 0) // Up
            {
                _target = transform.position + new Vector3(0, 1);
            }
            else if (direction == 1) // Down
            {
                _target = transform.position + new Vector3(0, -1);
            }
            else if (direction == 2) // Right
            {
                _view.flipX = false;
                _target = transform.position + new Vector3(1, 0);
            }
            else // Left
            {
                _view.flipX = true;
                _target = transform.position + new Vector3(-1, 0);
            }

            if (_target.x > _maxX)
            {
                _target.x = _maxX;
            }
            
            if (_target.x < _minX)
            {
                _target.x = _minX;
            }
            
            if (_target.y > _maxY)
            {
                _target.y = _maxY;
            }
            
            if (_target.y < _minY)
            {
                _target.y = _minY;
            }
        }
    }

    public void StartMove()
    {
        enabled = true;
        _stayDelay = 3f;
        _isMove = false;
    }

    public void StopMove()
    {
        enabled = false;
        _animator.SetBool("IsMove", false);
    }
}
