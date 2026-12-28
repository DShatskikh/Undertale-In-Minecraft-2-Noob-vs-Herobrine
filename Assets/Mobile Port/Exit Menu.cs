using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ExitMenu : MonoBehaviour
{
    private void Start()
    {
        if (!Meta.Instance.IsEndOldSpawn)
        {
            Destroy(gameObject);
            return;
        }

        var button = GetComponent<UIDocument>().rootVisualElement.Q<Button>("Menu");
        button.focusable = false;
        
        button.clicked += () =>
        {
            var player = Player.Instance;
            if (player && player.isActiveAndEnabled && !Stats.Instance.IsInMenu)
                Stats.Instance.Position = player.transform.position;

            Stats.Instance.Data[99] = 0;
            SceneManager.LoadScene("Menu");
        };       
    }
}
