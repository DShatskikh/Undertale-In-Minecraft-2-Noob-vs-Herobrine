using System;
using System.Collections.Generic;
using YG;

[Serializable]
public sealed class Meta
{
    public static Meta Instance
    {
        get => YG2.saves.Meta;
        set => YG2.saves.Meta = value;
    }

    public float Volume = 15f;
    public bool IsCompleteTutorial;
    public bool IsFoundCastle;
    public bool IsFoundDungeous;
    public float Version = 1.0f;
    public bool IsCompleteAdminTutorial;
    public int RecordMoney;
    public float Time;
    
    public bool IsEndOldSpawn;
    public bool IsEndGenocide;
    public bool IsEndPacifist;
    public bool IsEndEvil;
    public bool IsEndTheatre;
    public bool HasSeenDeveloperRoomGreeting;
    
    public bool IsBuyDreamMask;
    public bool IsAdRemovalPurchased;
    public AnalyticsData Analytics;
    
    public List<Message> Messages = new();

    public static Meta GetDefault()
    {
        return new Meta
        {
           Analytics = new AnalyticsData()
           {
               WinEnemies = new List<string>(),
           }
        };
    }
    
    [Serializable]
    public struct Message
    {
        public int Index;
        public bool IsRead;
    }

    [Serializable]
    public struct AnalyticsData
    {
        public int EndingCount;
        public List<string> WinEnemies;
    }
    
    public void AddMessage(int index)
    {
        foreach (var message in Messages)
        {
            if (message.Index == index)
            {
                return;
            }
        }
        
        Messages.Add(new Message()
        {
            Index = index,
            IsRead = false
        });
    }

    public bool IsMessage(int index)
    {
        foreach (var message in Messages)
        {
            if (message.Index == index)
                return true;
        }

        return false;
    }

    public void ResetAnalytics()
    { 
        Analytics.WinEnemies = new List<string>();
    }
}
