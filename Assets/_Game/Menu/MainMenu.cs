
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using YG;

[RequireComponent(typeof(UIDocument))]
public sealed class MainMenu : MonoBehaviour
{
    private enum Page
    {
        Home,
        Servers,
        Quests,
        Mail,
        Settings,
        ResetRun,
        ResetAll
    }

    private static readonly (string Title, string Text)[] Letters =
    {
        ("Поговори с торговцем", "Хочешь найти секретный квест? Поговори с торговцем, а потом отправляйся на заброшенный спавн. Удачи!"),
        ("После бана", "Не расстраивайся из-за бана. Это ещё не конец: впереди ещё несколько концовок. Я в тебя верю!"),
        ("Ещё один шанс", "Бан ещё не конец. Попробуй пройти игру другим путём и не забудь согласиться с котом."),
        ("Финишная прямая", "Не ожидал, что ты зайдёшь так далеко. Пройди игру ещё раз, чтобы увидеть, чем всё закончится."),
        ("Сервер снова работает", "Я починил сервер разработчика. Теперь к нему можно подключиться через меню серверов.")
    };

    [SerializeField] private StyleSheet _styleSheet;
    [SerializeField] private Sprite _landscape;
    [SerializeField] private AudioSource _sfxSelect;
    [SerializeField] private AudioSource _sfxClick;

    private readonly List<Button> _buttons = new();
    private UIDocument _document;
    private VisualElement _layout;
    private ScrollView _scroll;
    private Page _page;
    private Button _selected;
    private int _lastActionFrame = -1;
    private bool _launching;

    private bool CanInteract => isActiveAndEnabled && !_launching && _lastActionFrame != Time.frameCount
        && !YG2.isPauseGame && !YG2.nowAdsShow;

    private IEnumerator Start()
    {
        if (!YG2.isSDKEnabled)
            yield return new WaitUntil(() => YG2.isSDKEnabled);

        Stats.Instance ??= Stats.GetDefault();
        Meta.Instance ??= Meta.GetDefault();
        var wasInMenu = Stats.Instance.IsInMenu;
        Stats.Instance.IsInMenu = true;
        if (UpdateLetters() || !wasInMenu)
            SaveManager.Save();

        _document = GetComponent<UIDocument>();
        var root = _document.rootVisualElement;
        root.styleSheets.Add(_styleSheet);
        root.RegisterCallback<NavigationMoveEvent>(evt => evt.StopImmediatePropagation(), TrickleDown.TrickleDown);
        root.RegisterCallback<NavigationSubmitEvent>(evt => evt.StopImmediatePropagation(), TrickleDown.TrickleDown);
        root.RegisterCallback<GeometryChangedEvent>(evt => SetCompact(evt.newRect.width));
        Show(Page.Home);
        YG2.InterstitialAdvShow();
    }

    private void Update()
    {
        var input = InputManager.Instance;
        if (!input || _selected == null || !CanInteract)
            return;

        if (input.IsCancelDown && _page != Page.Home)
        {
            _sfxClick.Play();
            GoBack();
            return;
        }

        if (input.VerticalDown && input.Vertical != 0)
            MoveSelection(input.Vertical > 0 ? -1 : 1);
        else if (input.HorizontalDown && input.Horizontal != 0)
            MoveSelection(input.Horizontal > 0 ? 1 : -1);

        if (input.IsSubmitDown && _selected != null)
            Activate(_selected);
    }

    private void Show(Page page, string focus = null)
    {
        _page = page;
        _lastActionFrame = Time.frameCount;
        _buttons.Clear();
        _selected = null;

        var root = _document.rootVisualElement;
        root.Clear();
        _layout = Element(root, "menu");
        SetCompact(root.resolvedStyle.width);

        if (page == Page.Home)
        {
            BuildHome();
        }
        else
        {
            var panel = Element(_layout, "menu-panel");
            var header = Element(panel, "menu-header");
            var back = AddButton(header, "back", "‹ Назад", GoBack, "menu-back");
            Label(header, page switch
            {
                Page.Servers => "Серверы",
                Page.Quests => "Квесты",
                Page.Mail => "Почта",
                Page.Settings => "Настройки",
                Page.ResetRun => "Удалить сохранение?",
                Page.ResetAll => "Сбросить весь прогресс?",
                _ => string.Empty
            }, "menu-heading");

            _scroll = new ScrollView
            {
                name = "page-content",
                horizontalScrollerVisibility = ScrollerVisibility.Hidden
            };
            _scroll.AddToClassList("menu-page-content");
            panel.Add(_scroll);

            _buttons.Remove(back);
            switch (page)
            {
                case Page.Servers:
                    BuildServers();
                    break;
                case Page.Quests:
                    BuildQuests();
                    break;
                case Page.Mail:
                    BuildMail();
                    break;
                case Page.Settings:
                    BuildSettings();
                    break;
                case Page.ResetRun:
                case Page.ResetAll:
                    BuildReset(page == Page.ResetAll);
                    break;
            }
            _buttons.Add(back);
        }

        var requested = focus == null ? null : _buttons.Find(button => button.name == focus);
        Select(requested ?? _buttons[0]);
    }

    private void BuildHome()
    {
        var home = Element(_layout, "menu-home");
        var hero = Element(home, "menu-hero");
        var art = Element(hero, "menu-art");
        art.style.backgroundImage = new StyleBackground(_landscape);
        var title = Element(hero, "menu-title-block");
        Label(title, "АНДЕРТЕЙЛ В МАЙНКРАФТЕ", "menu-kicker");
        Label(title, "Нубик против\nХеробрина", "menu-title");

        _scroll = null;
        var actions = Element(home, "menu-actions");
        var hasSave = SaveManager.IsSave();
        Label(actions, hasSave ? "Сохранение найдено" : "Начните историю с битвы с Админом", "menu-status");
        AddButton(actions, "play", hasSave ? "Продолжить" : "Новая игра", LaunchGame, "menu-primary");
        AddButton(actions, "servers", "Серверы", () => Show(Page.Servers));
        AddButton(actions, "quests", "Квесты", () => Show(Page.Quests));
        var unread = Meta.Instance.Messages.Count(message => !message.IsRead);
        AddButton(actions, "mail", unread == 0 ? "Почта" : $"Почта · {unread} новых", OpenMail);
        AddButton(actions, "settings", "Настройки", () => Show(Page.Settings));
        AddButton(actions, "other-games", "Другие игры ↗",
            () => Application.OpenURL("https://yandex.ru/games/developer/60379"), "menu-secondary");
    }

    private void BuildServers()
    {
        var main = Card(_scroll, "KystikCraft", "Основная история");
        AddButton(main, "connect-main", SaveManager.IsSave() ? "Продолжить" : "Подключиться",
            LaunchGame, "menu-primary");

        var developerUnlocked = Meta.Instance.IsEndTheatre;
        var developer = Card(_scroll, "Сервер разработчика",
            developerUnlocked ? null : "Откроется после завершения театра.");
        if (developerUnlocked)
            AddButton(developer, "connect-developer", "Подключиться", LaunchDeveloperRoom);

        if (SaveManager.IsSave())
            AddButton(_scroll, "reset-run", "Удалить сохранение",
                () => Show(Page.ResetRun, "back"), "menu-danger-outline");
    }

    private void BuildQuests()
    {
        var meta = Meta.Instance;
        AddQuest("Основная история", meta.IsEndPacifist || meta.IsEndGenocide);
        AddQuest("Заброшенный спавн", meta.IsEndOldSpawn);
        AddQuest("Секрет разработчика", meta.IsEndEvil);
        AddQuest("Театр", meta.IsEndTheatre);
    }

    private void AddQuest(string title, bool complete)
    {
        var row = Element(_scroll, "menu-quest");
        Label(row, title, "menu-quest-title");
        Label(row, complete ? "Пройдено" : "Впереди", complete ? "menu-complete" : "menu-muted");
    }

    private void BuildMail()
    {
        var messages = Meta.Instance.Messages;
        if (messages.Count == 0)
        {
            Card(_scroll, "Писем пока нет", "Новые письма появляются по мере прохождения игры.");
            return;
        }

        for (var i = messages.Count - 1; i >= 0; i--)
        {
            var index = messages[i].Index;
            var (title, text) = index >= 0 && index < Letters.Length
                ? Letters[index]
                : ("Письмо из другой версии", "Текст этого письма недоступен.");
            Card(_scroll, title, text);
        }
    }

    private void BuildSettings()
    {
        var sound = Card(_scroll, "Громкость", null);
        var row = Element(sound, "menu-sound");
        AddButton(row, "volume-down", "−", () => ChangeVolume(-5), "menu-step").tooltip = "Тише";
        Label(row, VolumeText(), "menu-volume").name = "volume-value";
        AddButton(row, "volume-up", "+", () => ChangeVolume(5), "menu-step").tooltip = "Громче";

        AddButton(_scroll, "reset-all", "Сбросить весь прогресс",
            () => Show(Page.ResetAll, "back"), "menu-danger-outline");
    }

    private void BuildReset(bool all)
    {
        Card(_scroll, "Действие нельзя отменить", all
            ? "Будут удалены сохранение, концовки, письма и доступ к серверу разработчика. Громкость сохранится."
            : "Текущая игра начнётся заново. Пройденные концовки, письма и доступ к серверу разработчика сохранятся.");
        AddButton(_scroll, "confirm-reset", all ? "Да, сбросить всё" : "Да, удалить сохранение",
            () => ResetProgress(all), "menu-danger");
        AddButton(_scroll, "cancel-reset", "Отмена", GoBack, "menu-secondary");
    }

    private void GoBack()
    {
        switch (_page)
        {
            case Page.Servers:
                Show(Page.Home, "servers");
                break;
            case Page.Quests:
                Show(Page.Home, "quests");
                break;
            case Page.Mail:
                Show(Page.Home, "mail");
                break;
            case Page.Settings:
                Show(Page.Home, "settings");
                break;
            case Page.ResetRun:
                Show(Page.Servers, "reset-run");
                break;
            case Page.ResetAll:
                Show(Page.Settings, "reset-all");
                break;
        }
    }

    private void ResetProgress(bool all)
    {
        Stats.Instance = Stats.GetDefault();
        Stats.Instance.IsInMenu = true;
        if (all)
        {
            var volume = Meta.Instance.Volume;
            Meta.Instance = Meta.GetDefault();
            Meta.Instance.Volume = volume;
        }
        else
        {
            Meta.Instance.ResetAnalytics();
        }

        SaveManager.Save();
        Show(Page.Home, "play");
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
        Show(Page.Mail);
    }

    private void ChangeVolume(int delta)
    {
        var previousVolume = Meta.Instance.Volume;
        VolumeSlider.SetVolume(previousVolume + delta);
        if (Meta.Instance.Volume == previousVolume)
            return;

        SaveManager.Save();
        _document.rootVisualElement.Q<Label>("volume-value").text = VolumeText();
    }

    private static string VolumeText() => $"{Mathf.RoundToInt(Meta.Instance.Volume)}%";

    private void LaunchGame()
    {
        _launching = true;
        Stats.Instance.IsInMenu = false;
        SaveManager.Save();
        Bootstrap.LoadGame();
    }

    private void LaunchDeveloperRoom()
    {
        _launching = true;
        SwitchingLevel.SwitchingNotWorld("Developer Room", new Vector3(0, -8.519996f, 0));
    }

    private void SetCompact(float width)
    {
        _layout?.EnableInClassList("menu-compact", width > 0 && width < 780);
    }

    private void MoveSelection(int direction)
    {
        if (_buttons.Count == 1 && _scroll != null && _page is Page.Mail or Page.Quests)
        {
            var slider = _scroll.verticalScroller;
            slider.value += direction * 92f;
            return;
        }

        var index = (_buttons.IndexOf(_selected) + direction + _buttons.Count) % _buttons.Count;
        var next = _buttons[index];
        if (next != _selected)
        {
            _sfxSelect.Play();
            Select(next);
            if (_scroll != null && _scroll.Contains(next))
                _scroll.ScrollTo(next);
        }
    }

    private void Select(Button button)
    {
        if (_selected != null)
            _selected.RemoveFromClassList("menu-selected");
        _selected = button;
        _selected.AddToClassList("menu-selected");
        _selected.Focus();
    }

    private void Activate(Button button)
    {
        if (!CanInteract || !_buttons.Contains(button))
            return;

        _lastActionFrame = Time.frameCount;
        Select(button);
        _sfxClick.Play();
        ((Action)button.userData).Invoke();
    }

    private Button AddButton(VisualElement parent, string name, string text, Action action, string style = null)
    {
        var button = new Button { name = name, text = text, userData = action };
        button.AddToClassList("menu-button");
        if (style != null)
            button.AddToClassList(style);
        button.clicked += () => Activate(button);
        button.RegisterCallback<FocusInEvent>(_ =>
        {
            if (_buttons.Contains(button) && _selected != button)
                Select(button);
        });
        parent.Add(button);
        _buttons.Add(button);
        return button;
    }

    private static VisualElement Card(VisualElement parent, string title, string text)
    {
        var card = Element(parent, "menu-card");
        Label(card, title, "menu-card-title");
        if (!string.IsNullOrEmpty(text))
            Label(card, text, "menu-body");
        return card;
    }

    private static VisualElement Element(VisualElement parent, string style)
    {
        var element = new VisualElement();
        element.AddToClassList(style);
        parent.Add(element);
        return element;
    }

    private static Label Label(VisualElement parent, string text, string style)
    {
        var label = new Label(text);
        label.AddToClassList(style);
        parent.Add(label);
        return label;
    }
}
