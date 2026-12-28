using System;
using System.Collections;
using Febucci.TextAnimatorForUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Intro : MonoBehaviour
{
    // Курица рассказала о планах Херобрина
    // Отнесла торт в тюрьму
    // И устроила лучшую вечеринку в мире!
    // Некоторое время до этого...
    // А это Нубик. Он впервые зашёл на сервер.

    public static Intro Instance;

    [SerializeField]
    private TypewriterComponent _label;
    
    [SerializeField]
    private GameObject[] _slides;

    [SerializeField]
    private SpriteRenderer _blackout;

    [SerializeField]
    private AudioSource _selectSFX, _clickSFX;

    [SerializeField]
    private GameObject[] _masks;
    
    private int _slideIndex = -1;
    
    public int ButtonIndex;
    private bool _isSkip;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (var mask in _masks)
        {
            if (Stats.Instance.Data[99] == 1)
                mask.SetActive(true);
        }
        
        Heart.Instance.enabled = false;
        Next();
        
        YandexAnalytics.Instance.Send("Начали смотреть заставку");
    }

    private void Update()
    {
        if (_isSkip)
            return;
        
        if (InputManager.Instance.IsSubmitDown)
        {
            if (ButtonIndex == 0)
            {
                Next();
            }
            else
            {
                Skip();
            }
        }
        else if (InputManager.Instance.HorizontalDown)
        {
            if (InputManager.Instance.Horizontal > 0)
            {
                if (ButtonIndex == 1)
                {
                    ButtonIndex = 0;
                    _selectSFX.Play();
                }
            }
            else
            {
                if (ButtonIndex == 0)
                {
                    ButtonIndex = 1;
                    _selectSFX.Play();
                }
            }
        }

        Heart.Instance.transform.position = ButtonIndex switch
        {
            0 => new Vector3(4.94000006f, -5.37300014f, 0),
            1 => new Vector3(1.71f, -5.37300014f, 0),
        };
    }

    public void Next()
    {
        if (_isSkip)
            return;
        
        if (_slideIndex != -1)
            _slides[_slideIndex].SetActive(false);
        
        _slideIndex++;

        if (_slideIndex >= _slides.Length)
        {
            Skip();
            return;
        }
        
        if (_slideIndex != 0)
            _clickSFX.Play();
        
        _slides[_slideIndex].SetActive(true);

        var message = _slideIndex switch
        {
            0 => "Однажды Курица спасла сервер.",
            1 => "Завела новых друзей.",
            2 => "А затем устроила лучшую вечеринку в мире!",
            3 => "Некоторое время до этого...",
            4 => "А это Нубик. Он впервые зашёл на сервер.",
            5 => "Он построил свой первый дом.",
            6 => "И просто наслаждался жизнью.",
            7 => "Но счастье не могло длиться вечно...",
            8 => "Херобрин загриферил домик Нубика.",
            9 => "Потому что Нубик не умел приватить.",
            10 => "И теперь ему предстоит отомстить Херобрину.",
        };
        
        _label.ShowText(message);
        _label.StartShowingText();
    }

    public void Skip()
    {
        if (_isSkip)
            return;

        _isSkip = true;
        StartCoroutine(AwaitSkip());
    }

    private IEnumerator AwaitSkip()
    {
        Heart.Instance.gameObject.SetActive(false);
        _blackout.gameObject.SetActive(true);
        
        while (_blackout.color.a < 1)
        {
            _blackout.color = _blackout.color.AddA(Time.deltaTime);
            yield return null;
        }

        Stats.Instance.Data[0] = 1;
        Stats.Instance.Opening = Stats.OpeningStage.None;
        Stats.Instance.Position = new Vector3(0.419999838f, -0.839999557f, 0);
        Stats.Instance.LevelName = "Home";
        SaveManager.Save();
        
        YandexAnalytics.Instance.Send("Досмотрели заставку");
        SwitchingLevel.SwitchingNotWorld();
    }
}
