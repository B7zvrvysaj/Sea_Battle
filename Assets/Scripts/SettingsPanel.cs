using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    public GameController controller;
    public Text[] values;
    public Button[] minus, plus;
    public Button saveButton, cancelButton, resetButton;
    public Text errorText;

    private GameSettings original;
    private GameSettings edited;
    private readonly CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");

    private void Awake()
    {
        for (int i = 0; i < 7; i++)
        {
            int index = i;
            minus[i].onClick.AddListener(() => Change(index, -1));
            plus[i].onClick.AddListener(() => Change(index, 1));
        }
        saveButton.onClick.AddListener(Save);
        cancelButton.onClick.AddListener(Cancel);
        resetButton.onClick.AddListener(ResetValues);
    }

    public void Open(GameSettings current)
    {
        original = JsonUtility.FromJson<GameSettings>(JsonUtility.ToJson(current));
        edited = JsonUtility.FromJson<GameSettings>(JsonUtility.ToJson(current));
        gameObject.SetActive(true);
        Refresh();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Cancel();
    }

    private void Change(int index, int direction)
    {
        switch (index)
        {
            case 0: edited.spawnDelay = Mathf.Clamp(edited.spawnDelay + direction * 0.5f, 0.5f, 4f); break;
            case 1: edited.gameSpeed = Mathf.Clamp(edited.gameSpeed + direction * 0.25f, 0.5f, 2f); break;
            case 2: edited.volleySize = Mathf.Clamp(edited.volleySize + direction, 1, 3); break;
            case 3: edited.roundSeconds = Mathf.Clamp(edited.roundSeconds + direction * 15, 30, 180); break;
            case 4: edited.shipSpeed = Mathf.Clamp(edited.shipSpeed + direction * 20f, 60f, 180f); break;
            case 5: edited.shotSpeed = Mathf.Clamp(edited.shotSpeed + direction * 40f, 280f, 680f); break;
            case 6: edited.playerSpeed = Mathf.Clamp(edited.playerSpeed + direction * 60f, 300f, 720f); break;
        }
        Refresh();
    }

    private void Refresh()
    {
        values[0].text = edited.spawnDelay.ToString("0.0", culture) + " с";
        values[1].text = edited.gameSpeed.ToString("0.0#", culture) + "×";
        values[2].text = edited.volleySize.ToString();
        values[3].text = edited.roundSeconds + " с";
        values[4].text = edited.shipSpeed.ToString("0", culture);
        values[5].text = edited.shotSpeed.ToString("0", culture);
        values[6].text = edited.playerSpeed.ToString("0", culture);
        errorText.text = "";
    }

    private void ResetValues()
    {
        edited = new GameSettings();
        Refresh();
    }

    private void Cancel()
    {
        controller.CloseSettings(original);
        gameObject.SetActive(false);
    }

    private void Save()
    {
        if (!edited.Save())
        {
            errorText.text = "Не удалось сохранить настройки";
            return;
        }
        controller.CloseSettings(edited);
        gameObject.SetActive(false);
    }
}
