using TMPro;
using UnityEngine;

public sealed class MessageView : MonoBehaviour
{
    [SerializeField]
    private TextMeshPro _label;

    public void SetText(string message)
    {
        _label.text = message;
    }
}
