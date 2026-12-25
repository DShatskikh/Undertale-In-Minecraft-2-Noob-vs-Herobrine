using UnityEngine;

public sealed class EmptyEnemyTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() == null)
            return;
            
        if (Stats.Instance.Data[7] == 0)
            return;
        
        if (Stats.Instance.Data[22] == 1)
            return;

        Stats.Instance.Data[22] = 1;
        StartBattleScreen.Transition("Empty Enemy");
    }
}
