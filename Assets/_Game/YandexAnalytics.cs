using System.Collections.Generic;
using UnityEngine;
using YG;

public sealed class YandexAnalytics : MonoBehaviour
{
    public static YandexAnalytics Instance;

    private void Awake()
    {
        DontDestroyOnLoad(this);
        Instance = this;
    }
    
    public void Send(string id)
    {
        YG2.MetricaSend(id);
    }
    
    public void Send(string id, string arg)
    {
        if (id == "Концовка")
        {
            Meta.Instance.Analytics.EndingCount =+ 1;
            var endingCount = Meta.Instance.Analytics.EndingCount;

            id += $" {endingCount}";

            if (endingCount > 5)
            {
                id = "Концовка 5+";
            }
        }
        else if (id == "Победили")
        {
            if (arg == "Hacker" || arg == "Fivfiv" || arg == "Grum")
            {
                var winEnemiesCount = 0;
            
                for (int i = 31; i <= 33; i++)
                {
                    if (Stats.Instance.Data[i] != 0)
                        winEnemiesCount++;
                }

                id = $"Противник {winEnemiesCount}";
            }
            else if (arg == "Herobrine")
            {
                id = "Победили Херобрина";
            }
            else if (arg == "Admin")
            {
                id = "Прошли туториал";
            }
            else if (arg == "Cat")
            {
                id = "Победили Котика";
            }
            else
            {
                
            }
        }

        YG2.MetricaSend(id, new Dictionary<string, string>() { { id, arg } });
    }
}
