using UnityEngine;
using UnityEngine.UIElements;

public sealed class Speedrun : MonoBehaviour
{
    [SerializeField]
    private UIDocument _uiDocument;
    
    private Label _label;
    
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        _uiDocument.gameObject.SetActive(Stats.Instance.Data[99] == 1);

        if (Stats.Instance.Data[99] == 1)
        {
            _label = _uiDocument.rootVisualElement.Q<Label>("Timer");
            _label.text = RealTimeClock.Instance.GetFormatSpeedrunTime;
        }
    }
}
