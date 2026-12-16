using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public BattleView view;
    public SettingsPanel settingsPanel;
    public Text scoreText, sunkText, timeText, resultTitle, resultText, resumeText;
    public Button startButton, settingsButton, pauseButton, resumeButton, menuButton;
    public GameObject dialog;

    [Header("Боезапас")]
    [SerializeField, Min(0f)]
    [Tooltip("Сколько игровых секунд ждать после последней торпеды, если запас пуст. Применяется с начала раунда.")]
    private float refillDelay = SeaGame.DefaultRefillDelay;

    private enum State { Ready, Playing, Paused, Result, Settings }
    private State state;
    private SeaGame game;
    private GameSettings settings;
    private int lostPoints;
    private float showLossUntil;

    private void Start()
    {
        startButton.onClick.AddListener(StartRound);
        settingsButton.onClick.AddListener(OpenSettings);
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(ContinueRound);
        menuButton.onClick.AddListener(ShowMenu);
        CloseSettings(GameSettings.Load());
    }

    private void Update()
    {
        if (lostPoints > 0 && Time.unscaledTime >= showLossUntil)
        {
            lostPoints = 0;
            DrawScore();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (state == State.Playing)
                Pause();
            else if (state == State.Paused)
                ContinueRound();
            else if (state == State.Result)
                ShowMenu();
            return;
        }

        if (keyboard != null && keyboard.enterKey.wasPressedThisFrame && state != State.Playing)
        {
            if (state == State.Ready)
                StartRound();
            else if (state == State.Paused || state == State.Result)
                ContinueRound();
            return;
        }

        if (state != State.Playing)
            return;

        float move = 0f;
        bool fire = false;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed)
                move -= 1f;
            if (keyboard.dKey.isPressed)
                move += 1f;
            fire = keyboard.wKey.isPressed;
        }

        int previousPenalty = game.penaltyPoints;
        game.Step(Time.deltaTime, move, fire);
        if (game.penaltyPoints > previousPenalty)
        {
            lostPoints += game.penaltyPoints - previousPenalty;
            showLossUntil = Time.unscaledTime + 1.5f;
        }
        Draw();
        if (game.Finished)
            ShowState(State.Result);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!Application.isEditor && !hasFocus && state == State.Playing)
            Pause();
    }

    private void OpenSettings()
    {
        ShowState(State.Settings);
        settingsPanel.Open(settings);
    }

    public void CloseSettings(GameSettings settings)
    {
        this.settings = settings;
        settingsPanel.gameObject.SetActive(false);
        ShowMenu();
    }

    private void ShowMenu()
    {
        game = new SeaGame(settings);
        lostPoints = 0;
        ShowState(State.Ready);
        Draw();
    }

    private void StartRound()
    {
        game = new SeaGame(settings) { refillDelay = this.refillDelay };
        lostPoints = 0;
        ShowState(State.Playing);
        Draw();
    }

    private void Pause()
    {
        ShowState(State.Paused);
    }

    private void ContinueRound()
    {
        if (state == State.Result)
            StartRound();
        else
            ShowState(State.Playing);
    }

    private void ShowState(State next)
    {
        state = next;
        startButton.gameObject.SetActive(state == State.Ready);
        settingsButton.gameObject.SetActive(state == State.Ready);
        pauseButton.gameObject.SetActive(state == State.Playing);
        dialog.SetActive(state == State.Paused || state == State.Result);
        if (dialog.activeSelf)
        {
            resultTitle.text = game.Lost ? "Поражение" : "Время вышло";
            if (state == State.Paused)
                resultTitle.text = "Пауза";
            resumeText.text = state == State.Paused ? "Продолжить" : "Еще раз";
            resultText.text = $"Очки: {game.score}\nПотоплено: {game.sunk}     Пропущено: {game.missed}";
        }
    }

    private void DrawScore()
    {
        scoreText.text = $"Очки: {game.score}";
        if (lostPoints > 0)
            scoreText.text += $" (−{lostPoints})";
    }

    private void Draw()
    {
        view.Draw(game);
        DrawScore();
        sunkText.text = $"Потоплено: {game.sunk}          Торпеды: {game.ammo}/{SeaGame.MaxAmmo}";
        if (game.ammo == 0 && game.shots.Count == 0)
            sunkText.text += " (пополнение)";
        int seconds = Mathf.CeilToInt(game.remaining);
        timeText.text = $"Время: {seconds / 60:00}:{seconds % 60:00}";
    }
}
