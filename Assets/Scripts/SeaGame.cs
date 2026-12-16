using System;
using System.Collections.Generic;

public class SeaGame
{
    public class Ship
    {
        public int type, health;
        public float x, y, speed;
    }

    public class Shot
    {
        public float x, y;
    }

    public const int MaxAmmo = 20;
    public const float DefaultRefillDelay = 6f;
    public const float ReloadTime = 0.45f;
    public const float ShipHeight = 42f;
    public static readonly int[] Widths = { 124, 160, 192, 226 };
    public static readonly int[] Health = { 1, 2, 3, 4 };
    public static readonly int[] Points = { 100, 250, 450, 700 };

    private const float Left = 40f;
    private const float Right = 1240f;
    private const float PlayerHalfWidth = 62f;
    private const float FieldTop = 60f;
    public const float LaunchY = 566f;
    private const float ShotHalfWidth = 5f;
    private const float ShotHalfHeight = 14f;
    private const float ShotSpacing = 32f;
    private const float MaxStep = 1f / 120f;
    private static readonly int[] LaneY = { 168, 254, 340, 426 };

    private readonly GameSettings settings;
    public float refillDelay = DefaultRefillDelay;
    private readonly Random random = new Random();
    private readonly Ship[] lanes = new Ship[LaneY.Length];
    private readonly int shipLimit;
    private readonly float handlingTime;
    private readonly int[] freeLanes = new int[LaneY.Length];
    private float spawnWait, refillTime;
    private int spawnAttempts;
    private bool firstShip = true;

    public readonly List<Ship> ships = new List<Ship>();
    public readonly List<Shot> shots = new List<Shot>();
    public float playerX = 640f, remaining, cooldown;
    public int score, sunk, ammo = MaxAmmo, missed, penaltyPoints;
    public bool Lost => score < 0;
    public bool Finished => Lost || remaining <= 0f;

    public SeaGame(GameSettings settings)
    {
        this.settings = settings;
        remaining = settings.roundSeconds;
        spawnWait = settings.spawnDelay;
        float crossingTime = 1280f / settings.shipSpeed;
        // Реакция, наведение, перезарядка и полёт торпеды.
        handlingTime = 0.6f + 640f / settings.playerSpeed + 3f * ReloadTime + 400f / settings.shotSpeed;
        shipLimit = Math.Max(1, Math.Min(3, (int)Math.Floor(crossingTime / handlingTime)));
    }

    private void MovePlayer(float x)
    {
        if (!Finished)
            playerX = Math.Max(PlayerHalfWidth, Math.Min(1280f - PlayerHalfWidth, x));
    }

    public void Fire()
    {
        if (Finished || cooldown > 0f || ammo == 0)
            return;

        int count = Math.Min(ammo, Math.Max(1, Math.Min(3, settings.volleySize)));
        float halfSpan = (count - 1) * ShotSpacing / 2f;
        float center = Math.Max(Left + halfSpan, Math.Min(Right - halfSpan, playerX));
        for (int i = 0; i < count; i++)
            shots.Add(new Shot { x = center - halfSpan + i * ShotSpacing, y = LaunchY });

        ammo -= count;
        cooldown = ReloadTime;
    }

    public void Step(float dt, float move, bool fire)
    {
        if (Finished)
            return;

        float time = Math.Min(remaining, dt * settings.gameSpeed);
        move = Math.Max(-1f, Math.Min(1f, move));

        while (time > 0f)
        {
            float step = Math.Min(MaxStep, time);
            MovePlayer(playerX + move * settings.playerSpeed * step);
            if (fire)
                Fire();

            UpdateShips(step);
            if (Lost)
                return;

            UpdateShots(step);
            cooldown = Math.Max(0f, cooldown - step);
            remaining = Math.Max(0f, remaining - step);
            if (remaining <= 0.00001f)
            {
                remaining = 0f;
                return;
            }

            UpdateAmmo(step);
            UpdateSpawn(step);
            time -= step;
        }
    }

    private void UpdateShips(float dt)
    {
        for (int lane = 0; lane < lanes.Length; lane++)
        {
            Ship ship = lanes[lane];
            if (ship == null)
                continue;

            ship.x += ship.speed * dt;
            float half = Widths[ship.type] / 2f;
            if ((ship.speed < 0f && ship.x + half < 0f) ||
                (ship.speed > 0f && ship.x - half > 1280f))
            {
                int penalty = 50 * Health[ship.type];
                penaltyPoints += penalty;
                score -= penalty;
                missed++;
                RemoveShip(lane);
                if (Lost)
                    return;
            }
        }
    }

    private void UpdateShots(float dt)
    {
        for (int i = shots.Count - 1; i >= 0; i--)
        {
            Shot shot = shots[i];
            float previousY = shot.y;
            shot.y -= settings.shotSpeed * dt;

            bool hit = false;
            for (int lane = lanes.Length - 1; lane >= 0; lane--)
            {
                Ship ship = lanes[lane];
                if (ship == null || Math.Abs(shot.x - ship.x) > Widths[ship.type] / 2f + ShotHalfWidth
                    || shot.y - ShotHalfHeight > ship.y + ShipHeight / 2f
                    || previousY + ShotHalfHeight < ship.y - ShipHeight / 2f)
                    continue;

                hit = true;
                if (--ship.health == 0)
                {
                    score += Points[ship.type];
                    sunk++;
                    ammo = Math.Min(MaxAmmo, ammo + Health[ship.type]);
                    refillTime = 0f;
                    RemoveShip(lane);
                }

                break;
            }

            if (hit || shot.y + ShotHalfHeight < FieldTop)
                shots.RemoveAt(i);
        }
    }

    private void UpdateAmmo(float dt)
    {
        if (ammo > 0 || shots.Count > 0)
        {
            refillTime = 0f;
            return;
        }

        if (refillTime <= 0f)
            refillTime = refillDelay;

        refillTime = Math.Max(0f, refillTime - dt);
        if (refillTime == 0f)
            ammo = 4;
    }

    private void UpdateSpawn(float dt)
    {
        spawnWait -= dt;
        if (spawnWait > 0f || remaining < handlingTime)
            return;

        int healthOnField = 0;
        foreach (Ship ship in ships)
            healthOnField += ship.health;

        if (ships.Count >= shipLimit || healthOnField >= 6)
        {
            spawnWait = 0.5f;
            return;
        }

        if (!firstShip)
        {
            spawnAttempts++;
            float progress = 1f - remaining / settings.roundSeconds;
            if (spawnAttempts < 6 && random.NextDouble() >= 0.2f + 0.6f * progress)
            {
                spawnWait = 0.5f;
                return;
            }
        }

        int freeCount = 0;
        for (int lane = 0; lane < lanes.Length; lane++)
            if (lanes[lane] == null)
                freeLanes[freeCount++] = lane;

        int type = firstShip ? 0 : random.Next(Math.Min(Health.Length, 6 - healthOnField));
        Spawn(freeLanes[random.Next(freeCount)], type);
        firstShip = false;
        spawnAttempts = 0;
        spawnWait = Math.Max(settings.spawnDelay, 1.3f + (Health[type] - 1) * ReloadTime);
    }

    private void Spawn(int lane, int type)
    {
        Ship ship = new Ship
        {
            type = type,
            health = Health[type],
            x = lane % 2 == 0 ? -Widths[type] / 2f : 1280f + Widths[type] / 2f,
            y = LaneY[lane],
            speed = settings.shipSpeed * (lane % 2 == 0 ? 1f : -1f)
        };
        lanes[lane] = ship;
        ships.Add(ship);
    }

    private void RemoveShip(int lane)
    {
        ships.Remove(lanes[lane]);
        lanes[lane] = null;
        if (!Lost && ships.Count == 0)
            spawnWait = Math.Min(spawnWait, settings.spawnDelay);
    }
}
