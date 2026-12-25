using UnityEngine;

public sealed class RealTimeClock : MonoBehaviour
{
    public static RealTimeClock Instance;
    
    public string GetFormatTime => $"{Meta.Instance.Time / 3600:00}:{Meta.Instance.Time / 60 % 60:00}:{Meta.Instance.Time % 60:00}";
    public string GetFormatSpeedrunTime =>
        $"{(int)Stats.Instance.SpeedrunTime / 60:00}:{(int)Stats.Instance.SpeedrunTime % 60:00}:{(int)((Stats.Instance.SpeedrunTime % 1) * 1000):000}";

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Update()
    {
        Meta.Instance.Time += Time.unscaledDeltaTime;

        if (Stats.Instance.Data[99] == 1)
            Stats.Instance.SpeedrunTime += Time.deltaTime;
    }
}
