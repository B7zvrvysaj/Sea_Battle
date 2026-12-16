using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleView : MonoBehaviour
{
    [Header("Спрайты игры")]
    [Tooltip("Спрайт катера")]
    public Sprite boat;
    [Tooltip("Сторожевик")]
    public Sprite patrol;
    [Tooltip("Спрайт крейсера")]
    public Sprite cruiser;
    [Tooltip("Спрайт лайнера")]
    public Sprite liner;
    [Tooltip("Торпедный аппарат")]
    public Sprite launcher;
    [Tooltip("Спрайт торпеды")]
    public Sprite torpedo;

    [Header("Объекты сцены")]
    public Image player;
    public Image[] shipSlots;
    public Image shotTemplate;

    private static readonly Color32 FullHealth = new Color32(255, 255, 255, 255);
    private static readonly Color32 LostHealth = new Color32(27, 47, 74, 255);
    private readonly List<(Image view, TorpedoWake wake)> shots = new List<(Image, TorpedoWake)>();
    private ShipWake[] wakes;

    private void Awake()
    {
        wakes = new ShipWake[shipSlots.Length];
        for (int i = 0; i < shipSlots.Length; i++)
            wakes[i] = PixelWake.Attach<ShipWake>(shipSlots[i]);
    }

    public void Draw(SeaGame game)
    {
        player.sprite = launcher;
        player.rectTransform.anchoredPosition = new Vector2(game.playerX, -SeaGame.LaunchY);

        for (int i = 0; i < shipSlots.Length; i++)
        {
            Image view = shipSlots[i];
            bool visible = i < game.ships.Count;
            view.gameObject.SetActive(visible);
            if (!visible)
                continue;

            SeaGame.Ship ship = game.ships[i];
            RectTransform rect = view.rectTransform;
            view.sprite = ShipSprite(ship.type);
            rect.anchoredPosition = new Vector2(ship.x, -ship.y);
            rect.sizeDelta = new Vector2(SeaGame.Widths[ship.type], SeaGame.ShipHeight);

            // Спрайты смотрят влево. Отражаем корпус и след, сохраняя порядок делений здоровья.
            float scaleX = ship.speed > 0f ? -1f : 1f;
            rect.localScale = new Vector3(scaleX, 1f, 1f);
            wakes[i].Draw(SeaGame.Widths[ship.type], -ship.x * scaleX);

            int maxHealth = SeaGame.Health[ship.type];
            for (int segmentIndex = 0; segmentIndex < 4; segmentIndex++)
            {
                Image segment = rect.GetChild(segmentIndex).GetComponent<Image>();
                segment.gameObject.SetActive(segmentIndex < maxHealth);
                float segmentX = (segmentIndex - (maxHealth - 1) / 2f) * 24f;
                segment.rectTransform.anchoredPosition = new Vector2(segmentX * scaleX, 31f);
                segment.rectTransform.sizeDelta = new Vector2(20f, 5f);
                segment.color = segmentIndex < ship.health ? FullHealth : LostHealth;
            }
        }

        while (shots.Count < game.shots.Count)
        {
            Image view = Instantiate(shotTemplate, shotTemplate.transform.parent, false);
            shots.Add((view, PixelWake.Attach<TorpedoWake>(view)));
        }

        for (int i = 0; i < shots.Count; i++)
            shots[i].view.gameObject.SetActive(i < game.shots.Count);
        for (int i = 0; i < game.shots.Count; i++)
        {
            SeaGame.Shot shot = game.shots[i];
            var (view, wake) = shots[i];
            view.sprite = torpedo;
            view.rectTransform.anchoredPosition = new Vector2(shot.x, -shot.y);
            wake.Draw(SeaGame.LaunchY - shot.y - player.rectTransform.rect.height / 2f);
        }
    }

    private Sprite ShipSprite(int type)
    {
        switch (type)
        {
            case 0: return boat;
            case 1: return patrol;
            case 2: return cruiser;
            default: return liner;
        }
    }
}
