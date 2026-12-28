using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using YG;

public sealed class MainMenu : MonoBehaviour
{
    private enum Page
    {
        Home,
        Servers,
        ServerActions,
        Quests,
        Mail,
        ResetRun,
        ResetAll
    }

    [SerializeField] private GameObject _main, _server, _quest, _mail, _serverDelete, _serverAllDelete;
    [SerializeField] private GameObject _developerServerNotAvailable, _developerServerAvailable;
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform _heart, _background;
    [SerializeField] private GameObject[] _mainIcons, _serverFrames;
    [SerializeField] private GameObject _serverIcon;
    [SerializeField] private AudioSource _sfxSelect, _sfxClick;
    [SerializeField] private TextButton[] _mainButtons, _serverButtons, _serverSelectButtons;
    [SerializeField] private TextButton[] _serverDeleteButtons, _serverAllDeleteButtons;
    [SerializeField] private TextButton _mailButton, _mailBack, _mailPageButton, _questBack;
    [SerializeField] private TextMeshPro _mailTitle, _unreadBadge;
    [SerializeField] private TextMeshPro[] _mailLabels, _questStatuses;

    private readonly List<TextButton> _choices = new();
    private string[] _letters;
    private Page _page;
    private int _selected;
    private int _lastActionFrame = -1;
    private int _mailPage;
    private float _cameraSize;
    private bool _ready;
    private bool _launching;
    private bool _developerServer;
    private bool _backgroundRight = true;

    private bool CanInteract => _ready && !_launching && _lastActionFrame != Time.frameCount
        && !YG2.isPauseGame && !YG2.nowAdsShow;

    private int MailPageCount => (Meta.Instance.Messages.Count + _mailLabels.Length - 1) / _mailLabels.Length;

    private IEnumerator Start()
    {
        _cameraSize = _camera.orthographicSize;
        if (!YG2.isSDKEnabled)
            yield return new WaitUntil(() => YG2.isSDKEnabled);

        Stats.Instance ??= Stats.GetDefault();
        Meta.Instance ??= Meta.GetDefault();
        var wasInMenu = Stats.Instance.IsInMenu;
        Stats.Instance.IsInMenu = true;
        if (UpdateLetters() || !wasInMenu)
            SaveManager.Save();

        _letters = new[]
        {
            _mailLabels[0].text,
            _mailLabels[1].text,
            "Бан ещё не конец. Попробуй пройти игру другим путём и не забудь согласиться с котом.",
            _mailLabels[2].text,
            _mailLabels[3].text
        };

        Bind(_mainButtons[0], () => Show(Page.Servers, _serverButtons[0]));
        Bind(_mainButtons[1], () => Show(Page.Quests, _questBack));
        Bind(_mainButtons[2], () => Application.OpenURL("https://yandex.ru/games/developer/60379"));
        Bind(_mailButton, OpenMail);
        Bind(_serverButtons[0], () => SelectServer(false));
        Bind(_serverButtons[1], () => SelectServer(true));
        Bind(_serverButtons[2], GoBack);
        Bind(_serverSelectButtons[0], LaunchServer);
        Bind(_serverSelectButtons[1], () => Show(Page.ResetRun, _serverDeleteButtons[1]));
        Bind(_serverSelectButtons[2], () => Show(Page.ResetAll, _serverAllDeleteButtons[1]));
        Bind(_serverDeleteButtons[0], () => ResetProgress(false));
        Bind(_serverDeleteButtons[1], GoBack);
        Bind(_serverAllDeleteButtons[0], () => ResetProgress(true));
        Bind(_serverAllDeleteButtons[1], GoBack);
        Bind(_questBack, GoBack);
        Bind(_mailBack, GoBack);
        _mailPageButton.Click += () =>
        {
            if (CanInteract && _page == Page.Mail && MailPageCount > 1)
                ChangeMailPage(1);
        };

        Show(Page.Home, _mainButtons[0]);
        _ready = true;
        YG2.InterstitialAdvShow();
    }

    private void Update()
    {
        const float layoutAspect = 16f / 9f;
        // _camera.orthographicSize = _cameraSize * Mathf.Max(1f, layoutAspect / _camera.aspect);

        var backgroundPosition = _background.localPosition;
        backgroundPosition.x = Mathf.MoveTowards(backgroundPosition.x, _backgroundRight ? 8f : -8f, Time.deltaTime / 2f);
        _background.localPosition = backgroundPosition;
        if (Mathf.Abs(backgroundPosition.x) >= 8f)
            _backgroundRight = backgroundPosition.x < 0f;

        var input = InputManager.Instance;
        if (!input || !CanInteract)
            return;

        if (input.IsCancelDown && _page != Page.Home)
        {
            _lastActionFrame = Time.frameCount;
            _sfxClick.Play();
            GoBack();
            return;
        }

        var horizontal = _page is Page.ServerActions or Page.ResetRun or Page.ResetAll;
        if (_page == Page.Mail && MailPageCount > 1)
        {
            var scroll = Input.mouseScrollDelta.y;
            if (input.HorizontalDown && input.Horizontal != 0)
                ChangeMailPage(input.Horizontal > 0 ? 1 : -1);
            else if (scroll != 0)
                ChangeMailPage(scroll < 0 ? 1 : -1);
        }
        else if (horizontal ? input.HorizontalDown : input.VerticalDown)
        {
            var axis = horizontal ? input.Horizontal : -input.Vertical;
            if (axis != 0 && _choices.Count > 1)
            {
                Select((_selected + (axis > 0 ? 1 : -1) + _choices.Count) % _choices.Count);
                _sfxSelect.Play();
            }
        }

        if (input.IsSubmitDown)
            _choices[_selected].Click?.Invoke();
    }

    private void Bind(TextButton button, Action action)
    {
        button.Click += () =>
        {
            var index = _choices.IndexOf(button);
            if (!CanInteract || index < 0)
                return;

            _lastActionFrame = Time.frameCount;
            Select(index);
            _sfxClick.Play();
            action();
        };
    }

    private void Show(Page page, TextButton focus)
    {
        _page = page;
        _main.SetActive(page == Page.Home);
        _server.SetActive(page is Page.Servers or Page.ServerActions);
        _quest.SetActive(page == Page.Quests);
        _mail.SetActive(page == Page.Mail);
        _serverDelete.SetActive(page == Page.ResetRun);
        _serverAllDelete.SetActive(page == Page.ResetAll);

        var developerUnlocked = Meta.Instance.IsEndTheatre;
        _developerServerAvailable.SetActive(developerUnlocked);
        _developerServerNotAvailable.SetActive(!developerUnlocked);
        _serverFrames[0].SetActive(page == Page.ServerActions && !_developerServer);
        _serverFrames[1].SetActive(page == Page.ServerActions && _developerServer);
        _choices.Clear();

        switch (page)
        {
            case Page.Home:
                _choices.AddRange(_mainButtons);
                _choices.Add(_mailButton);
                var unreadCount = Meta.Instance.Messages.Count(message => !message.IsRead);
                _unreadBadge.gameObject.SetActive(unreadCount > 0);
                _unreadBadge.text = $"+{unreadCount}";
                break;
            case Page.Servers:
                _choices.Add(_serverButtons[0]);
                if (developerUnlocked)
                    _choices.Add(_serverButtons[1]);
                _choices.Add(_serverButtons[2]);
                break;
            case Page.ServerActions:
                _choices.Add(_serverSelectButtons[0]);
                if (!_developerServer && SaveManager.IsSave())
                    _choices.Add(_serverSelectButtons[1]);
                if (!_developerServer)
                    _choices.Add(_serverSelectButtons[2]);
                _choices.Add(_serverButtons[2]);
                break;
            case Page.Quests:
                var meta = Meta.Instance;
                _questStatuses[0].text = QuestStatus(meta.IsEndPacifist || meta.IsEndGenocide);
                _questStatuses[1].text = QuestStatus(meta.IsEndOldSpawn);
                _questStatuses[2].text = QuestStatus(meta.IsEndEvil);
                _questStatuses[3].text = QuestStatus(meta.IsEndTheatre);
                _choices.Add(_questBack);
                break;
            case Page.Mail:
                DrawMail();
                _choices.Add(_mailBack);
                break;
            case Page.ResetRun:
                _choices.AddRange(_serverDeleteButtons);
                break;
            case Page.ResetAll:
                _choices.AddRange(_serverAllDeleteButtons);
                break;
        }

        foreach (var button in _serverSelectButtons)
        {
            var available = _choices.Contains(button);
            button.GetComponent<SpriteRenderer>().color = available ? Color.white : Color.gray;
            var icon = button.transform.GetChild(0).GetComponent<SpriteRenderer>();
            var color = icon.color;
            color.a = available ? 1f : 0.5f;
            icon.color = color;
            button.GetComponentInChildren<TextMeshPro>(true).alpha = color.a;
        }

        Select(Mathf.Max(0, _choices.IndexOf(focus)));
    }

    private void Select(int index)
    {
        _selected = index;
        var button = _choices[index];
        for (var i = 0; i < _mainIcons.Length; i++)
            _mainIcons[i].SetActive(button != _mainButtons[i]);

        _serverIcon.SetActive(button != _serverButtons[2]);
        var position = button.transform.position;
        _heart.position = new Vector3(position.x + HeartOffset(button), position.y, _heart.position.z);
    }

    private float HeartOffset(TextButton button)
    {
        if (button == _mailButton)
            return 0;
        if (button == _serverButtons[0] || button == _serverButtons[1])
            return -5.33f;
        if (_serverSelectButtons.Contains(button) || _page is Page.ResetRun or Page.ResetAll)
            return -1.35f;
        return -2.22f;
    }

    private static string QuestStatus(bool complete) => complete ? "Пройдено" : "Пройдите игру";

    private void SelectServer(bool developer)
    {
        _developerServer = developer;
        Show(Page.ServerActions, _serverSelectButtons[0]);
    }

    private void GoBack()
    {
        switch (_page)
        {
            case Page.Servers:
                Show(Page.Home, _mainButtons[0]);
                break;
            case Page.ServerActions:
                Show(Page.Servers, _serverButtons[_developerServer ? 1 : 0]);
                break;
            case Page.Quests:
                Show(Page.Home, _mainButtons[1]);
                break;
            case Page.Mail:
                Show(Page.Home, _mailButton);
                break;
            case Page.ResetRun:
                Show(Page.ServerActions, _serverSelectButtons[1]);
                break;
            case Page.ResetAll:
                Show(Page.ServerActions, _serverSelectButtons[2]);
                break;
        }
    }

    private bool UpdateLetters()
    {
        var meta = Meta.Instance;
        meta.Messages ??= new List<Meta.Message>();
        var previousCount = meta.Messages.Count;
        var finishedMain = meta.IsEndPacifist || meta.IsEndGenocide;
        if (finishedMain && !meta.IsEndOldSpawn)
            meta.AddMessage(0);
        if (!finishedMain && meta.IsEndOldSpawn)
            meta.AddMessage(1);
        if (finishedMain && meta.IsEndOldSpawn && !meta.IsMessage(1))
            meta.AddMessage(2);
        if (meta.IsEndEvil)
            meta.AddMessage(3);
        if (meta.IsEndTheatre)
            meta.AddMessage(4);
        return meta.Messages.Count != previousCount;
    }

    private void OpenMail()
    {
        var messages = Meta.Instance.Messages;
        var changed = false;
        for (var i = 0; i < messages.Count; i++)
        {
            var message = messages[i];
            if (message.IsRead)
                continue;

            message.IsRead = true;
            messages[i] = message;
            changed = true;
        }

        if (changed)
            SaveManager.Save();

        _mailPage = 0;
        Show(Page.Mail, _mailBack);
    }

    private void ChangeMailPage(int direction)
    {
        _lastActionFrame = Time.frameCount;
        _mailPage = (_mailPage + direction + MailPageCount) % MailPageCount;
        DrawMail();
        _sfxSelect.Play();
    }

    private void DrawMail()
    {
        var messages = Meta.Instance.Messages;
        _mailTitle.text = MailPageCount > 1 ? $"Почта  {_mailPage + 1}/{MailPageCount}  ›"
            : messages.Count == 0 ? "Писем пока нет" : "Почта";

        for (var i = 0; i < _mailLabels.Length; i++)
        {
            var messageIndex = messages.Count - 1 - _mailPage * _mailLabels.Length - i;
            var label = _mailLabels[i];
            label.transform.parent.gameObject.SetActive(messageIndex >= 0);
            if (messageIndex < 0)
                continue;

            var index = messages[messageIndex].Index;
            label.text = index >= 0 && index < _letters.Length
                ? _letters[index]
                : "Письмо из другой версии игры.";
        }
    }

    private void ResetProgress(bool all)
    {
        var meta = Meta.Instance;
        meta.IsCompleteAdminTutorial |= Stats.Instance.HasAdminTutorialCompletion;
        Stats.Instance = Stats.GetDefault();
        Stats.Instance.IsInMenu = true;
        if (all)
        {
            Meta.Instance = Meta.GetDefault();
            Meta.Instance.Volume = meta.Volume;
            Meta.Instance.IsCompleteTutorial = meta.IsCompleteTutorial;
            Meta.Instance.IsCompleteAdminTutorial = meta.IsCompleteAdminTutorial;
        }
        else
        {
            meta.ResetAnalytics();
        }

        SaveManager.Save();
        Show(Page.Home, _mainButtons[0]);
    }

    private void LaunchServer()
    {
        _launching = true;
        if (_developerServer)
        {
            SwitchingLevel.SwitchingNotWorld("Developer Room", new Vector3(0, -8.519996f, 0));
            return;
        }

        Stats.Instance.IsInMenu = false;
        SaveManager.Save();
        Bootstrap.LoadGame();
    }
}
