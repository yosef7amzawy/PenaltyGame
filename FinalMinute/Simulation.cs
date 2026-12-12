using System;
namespace FinalMinute;

public enum Phase { Ready, Flight, Result, Finished }
public enum Outcome { None, Goal, Bonus, Saved, Miss }
public enum Difficulty { Rookie, Pro, Elite }

// All movement is based on seconds, not on the number of frames.
public sealed class Simulation
{
    public const int MaxShots = 5;
    public const float Left = 440, Right = 1160, Bottom = 315, Top = 655;
    public Phase Phase { get; private set; } = Phase.Ready;
    public Outcome Outcome { get; private set; } = Outcome.None;
    public Difficulty Difficulty { get; private set; } = Difficulty.Pro;
    public int Attempts { get; private set; }
    public int Goals { get; private set; }
    public int Points { get; private set; }
    public float AimX = 800, AimY = 485;
    public float Power = .25f, Wind;
    public float BallX = 800, BallY = 105, BallScale = 1, BallRotation;
    public float KeeperX = 800, KeeperY = 350, KeeperLean;
    public float Time, FlightProgress;
    public bool Charging, Night = true, Paused;
    public readonly Outcome[] History = new Outcome[MaxShots];
    private readonly Random random;
    private float targetX, targetY, flightDuration, reaction, keeperDestination, resultTimer;
    private bool resultPending;
    public Simulation(int seed = -1) { random = seed < 0 ? new Random() : new Random(seed); NewWind(); }
    private void NewWind() => Wind = (float)(random.NextDouble() * 4 - 2);
    public void MoveAim(float dx, float dy, float dt)
    {
        if (Phase != Phase.Ready || Paused) return;
        AimX = Math.Clamp(AimX + dx * 350 * dt, 370, 1230);
        AimY = Math.Clamp(AimY + dy * 250 * dt, 275, 710);
    }
    public void BeginCharge() { if (Phase == Phase.Ready && !Paused) Charging = true; }
    public void TogglePause()
    {
        Paused = !Paused;
        // Cancel a charge when pausing so releasing Space while paused cannot leave it stuck.
        if (Paused) CancelCharge();
    }
    public void CancelCharge() { if (Charging) { Charging = false; Power = .25f; } }
    public void ReleaseShot()
    {
        if (Phase != Phase.Ready || !Charging || Paused) return;
        Charging = false;
        // Aim is the desired impact location; power adds elevation and wind bends the shot.
        targetX = AimX + Wind * 13f; targetY = AimY + (Power - .55f) * 80f;
        flightDuration = 1.45f - Power * .62f;
        reaction = Difficulty switch { Difficulty.Rookie => .48f, Difficulty.Pro => .32f, _ => .20f };
        float error = Difficulty switch { Difficulty.Rookie => 180, Difficulty.Pro => 115, _ => 65 };
        keeperDestination = Math.Clamp(targetX + ((float)random.NextDouble() * 2 - 1) * error, Left + 45, Right - 45);
        FlightProgress = 0; Outcome = Outcome.None; resultPending = false; Phase = Phase.Flight;
    }
    public void Update(float dt)
    {
        if (Paused) return;
        dt = Math.Clamp(dt, 0, .05f); Time += dt;
        if (Phase == Phase.Ready)
        {
            if (Charging) Power = Math.Min(1, Power + dt * .52f);
            KeeperX = 800 + 170 * (float)Math.Sin(Time * 1.15f);
            KeeperY = 350; KeeperLean = (float)Math.Sin(Time * 1.15f) * 4;
        }
        else if (Phase == Phase.Flight)
        {
            FlightProgress = Math.Min(1, FlightProgress + dt / flightDuration);
            float t = FlightProgress, smooth = t * t * (3 - 2 * t);
            // A quadratic Bezier gives a curved shot; the ball shrinks to simulate depth.
            float controlX = 800 + (targetX - 800) * .38f + Wind * 35;
            BallX = (1-t)*(1-t)*800 + 2*(1-t)*t*controlX + t*t*targetX;
            BallY = (1-t)*(1-t)*105 + 2*(1-t)*t*420 + t*t*targetY;
            BallScale = 1 - .54f * smooth; BallRotation += dt * (220 + Power * 400);
            if (t * flightDuration > reaction)
            {
                float speed = Difficulty switch { Difficulty.Rookie => 245, Difficulty.Pro => 350, _ => 460 };
                KeeperX = MoveTowards(KeeperX, keeperDestination, speed * dt);
                KeeperLean = Math.Clamp((keeperDestination - KeeperX) * -.13f, -28, 28);
                KeeperY = 350 + 60 * (float)Math.Sin(Math.PI * t);
            }
            if (t >= 1) Resolve();
        }
        else if (Phase == Phase.Result)
        {
            resultTimer += dt;
            if (resultTimer > 2.5f) NextShot();
        }
    }
    private static float MoveTowards(float current, float target, float step) => current + Math.Clamp(target-current, -step, step);
    public static Outcome Judge(float x, float y, float keeperX, float keeperY)
    {
        // Keeper collision is checked only for shots inside the goal mouth.
        if (x < Left + 14 || x > Right - 14 || y < Bottom + 12 || y > Top - 12) return Outcome.Miss;
        if (Math.Abs(x - keeperX) < 65 && y > keeperY - 45 && y < keeperY + 145) return Outcome.Saved;
        // The scoring region matches the visible circular target instead of an invisible square.
        float leftDx = x - (Left + 75), rightDx = x - (Right - 75), dy = y - (Top - 65);
        if (leftDx * leftDx + dy * dy <= 49 * 49 || rightDx * rightDx + dy * dy <= 49 * 49) return Outcome.Bonus;
        return Outcome.Goal;
    }
    private void Resolve()
    {
        if (resultPending) return; resultPending = true;
        Outcome = Judge(targetX, targetY, KeeperX, KeeperY); History[Attempts] = Outcome; Attempts++;
        if (Outcome == Outcome.Goal || Outcome == Outcome.Bonus) { Goals++; Points += Outcome == Outcome.Bonus ? 2 : 1; }
        resultTimer = 0; Phase = Phase.Result;
    }
    public void NextShot()
    {
        if (Phase != Phase.Result) return;
        if (Attempts >= MaxShots) { Phase = Phase.Finished; return; }
        BallX=800; BallY=105; BallScale=1; BallRotation=0; Power=.25f; AimX=800; AimY=485;
        Outcome=Outcome.None; Phase=Phase.Ready; NewWind();
    }
    public void Restart()
    {
        Attempts=Goals=Points=0; Array.Clear(History,0,History.Length); Phase=Phase.Ready; Outcome=Outcome.None;
        BallX=800; BallY=105; BallScale=1; BallRotation=0; AimX=800; AimY=485; Power=.25f;
        Charging=false; Paused=false; NewWind();
    }
    public void CycleDifficulty() { if (Phase == Phase.Ready && !Charging) Difficulty = (Difficulty)(((int)Difficulty + 1) % 3); }
}
