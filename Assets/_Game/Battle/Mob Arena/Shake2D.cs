using UnityEngine;

public sealed class Shake2D : MonoBehaviour
{
    [SerializeField]
    private float _shakeAmount = 0.1f;
    
    [SerializeField]
    private float _shakeSpeed = 20f;

    private Vector3 _startPosition;
    private float _randomPattern;
    
    private void OnEnable()
    {
        _startPosition = transform.localPosition;
        _randomPattern = Random.Range(0f, 5f);
    }

    private void Update()
    {
        var x = Mathf.Sin((Time.time + _randomPattern) * _shakeSpeed) * _shakeAmount;
        var y = Mathf.Cos((Time.time + _randomPattern) * _shakeSpeed * 1.3f) * _shakeAmount;

        transform.localPosition = _startPosition + new Vector3(x, y, 0);
    }

    private void OnDisable()
    {
        transform.localPosition = _startPosition;
    }
}
