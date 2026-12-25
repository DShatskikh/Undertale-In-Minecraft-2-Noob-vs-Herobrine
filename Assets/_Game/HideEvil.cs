using UnityEngine;

public sealed class HideEvil : MonoBehaviour
{
    private void Start()
    {
        if (Stats.Instance.Data[6] == 1)
        {
            gameObject.SetActive(false);
        }
    }
}
