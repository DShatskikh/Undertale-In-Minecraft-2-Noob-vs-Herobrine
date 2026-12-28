using System;
using UnityEngine;

public sealed class Tree : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem _particle;

    private void Start()
    {
        if (Stats.Instance.Data[7] == 1)
            _particle.Stop();
    }
}
