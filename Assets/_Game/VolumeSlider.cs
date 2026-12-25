
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class VolumeSlider : MonoBehaviour
{
    private UIDocument _document;
    private Slider _slider;
    private bool _savePending;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        _document = GetComponent<UIDocument>();
        _document.enabled = false;
    }

    private void OnEnable() => SceneManager.activeSceneChanged += OnSceneChanged;

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
        SaveVolume();
    }

    private IEnumerator Start()
    {
        yield return null;
        _document.enabled = true;
        _slider = _document.rootVisualElement.Q<Slider>("VolumeSlider");
        SyncSlider();
        _slider.RegisterValueChangedCallback(evt =>
        {
            SetVolume(evt.newValue);
            DrawValue(evt.newValue);
            _savePending = true;
            CancelInvoke(nameof(SaveVolume));
            Invoke(nameof(SaveVolume), 0.4f);
        });
    }

    public static void SetVolume(float volume)
    {
        Meta.Instance.Volume = Mathf.Clamp(volume, 0f, 100f);
        AudioListener.volume = Meta.Instance.Volume / 100f;
    }

    private void OnSceneChanged(Scene previous, Scene next)
    {
        SaveVolume();
        if (_slider != null)
            SyncSlider();
    }

    private void SyncSlider()
    {
        SetVolume(Meta.Instance.Volume);
        _slider.SetValueWithoutNotify(Meta.Instance.Volume);
        DrawValue(Meta.Instance.Volume);
        var isMenu = SceneManager.GetActiveScene().name == "Menu";
        _document.rootVisualElement.style.display = isMenu ? DisplayStyle.None : DisplayStyle.Flex;
    }

    private void DrawValue(float value)
    {
        var label = _document.rootVisualElement.Q<Label>("VolumeLabel");
        var fill = _slider.Q("Fill");
        var percent = (value - _slider.lowValue) / (_slider.highValue - _slider.lowValue);
        fill.style.width = new Length(percent * 312f, LengthUnit.Pixel);
        label.text = $"{Mathf.RoundToInt(percent * 100f)}%";
    }

    private void SaveVolume()
    {
        if (!_savePending)
            return;

        _savePending = false;
        SaveManager.Save();
    }
}
