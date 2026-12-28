using System.Collections;
using UnityEngine;

public sealed class EvilSnowy : MonoBehaviour
{
    [SerializeField]
    private Sprite _good;

    [SerializeField]
    private AudioSource _sfx;
    
    private SpriteRenderer _view;

    private bool _isActivateCutscene;
    
    private void Start()
    {
        if (Stats.Instance.Data[44] == 1)
            return;
        
        _view = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() == null)
            return;

        if (_isActivateCutscene)
            return;
        
        _isActivateCutscene = true;
        StartCoroutine(AwaitCutscene());
    }

    private IEnumerator AwaitCutscene()
    {
        Player.Instance.enabled = false;

        yield return DialogueWindow.StartDialogue(new []
        {
            "/n0Хоть бы не битва. Хоть бы не битва.",
        }, true);

        _view.flipX = transform.position.x > Player.Instance.transform.position.x;
        
        yield return DialogueWindow.StartDialogue(new []
        {
            "/l1Я злой снеговик. Сейчас я надеру тебе зад, глупый нуб.",
            "/n0Стой, нам не обязательно сражаться.",
            "/l1Обязательно.",
            "/n0Может, ты создан для чего-то большего?",
            "/n0Например, для любви?",
            "/l1<shake>Любви?",
        }, true);

        yield return new WaitForSeconds(1);
        _sfx.Play();
        _view.sprite = _good;
        yield return new WaitForSeconds(1);
        
        yield return DialogueWindow.StartDialogue(new []
        {
            "/l0Любовь... любовь.",
            "/l0Я создан для любви, а не для битв.",
        }, true);

        _view.flipX = false;
        yield return new WaitForSeconds(1);
        
        while (transform.position.x < 13f)
        {
            transform.position = transform.position.AddX(Time.deltaTime * 3);
            yield return null;
        }
        
        yield return DialogueWindow.StartDialogue(new []
        {
            "/n0Фух, пронесло.",
        }, true);

        Stats.Instance.Data[44] = 1;
        Player.Instance.enabled = true;
        Destroy(gameObject);
    }
}
