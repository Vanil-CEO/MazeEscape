using System;

namespace MazeEscape
{
    public enum Phase { Menu, Playing, Paused, Lost, Won }
    public sealed class TimerController
    {
        public const float Limit = 300;
        public float Remaining { get; private set; } = Limit;
        public void Tick(float seconds) => Remaining = Math.Max(0, Remaining-seconds);
    }

    public sealed class PlayerHealth
    {
        public int Lives { get; private set; } = 3;
        public float Protection { get; private set; }
        public void Tick(float seconds) => Protection = Math.Max(0, Protection-seconds);
        public bool Hit()
        {
            if (Protection > 0 || Lives == 0) return false;
            Lives--;
            Protection = 1.35f;
            return true;
        }
    }

    public sealed class RunState
    {
        public TimerController Timer { get; } = new TimerController();
        public PlayerHealth Health { get; } = new PlayerHealth();
        public Phase Phase { get; private set; } = global::MazeEscape.Phase.Playing;
        public bool HasKey { get; private set; }
        public event Action KeyAcquired;
        public void Pause() { if (Phase == global::MazeEscape.Phase.Playing) Phase = global::MazeEscape.Phase.Paused; }
        public void Resume() { if (Phase == global::MazeEscape.Phase.Paused) Phase = global::MazeEscape.Phase.Playing; }
        public void Tick(float seconds)
        {
            if (Phase != global::MazeEscape.Phase.Playing) return;
            Timer.Tick(seconds);
            Health.Tick(seconds);
            if (Timer.Remaining <= 0) Phase = global::MazeEscape.Phase.Lost;
        }
        public bool Hit()
        {
            if (Phase != global::MazeEscape.Phase.Playing || !Health.Hit()) return false;
            if (Health.Lives == 0) Phase = global::MazeEscape.Phase.Lost;
            return true;
        }
        public void GetKey()
        {
            if (Phase != global::MazeEscape.Phase.Playing || HasKey) return;
            HasKey = true;
            KeyAcquired?.Invoke();
        }
        public bool OpenExit()
        {
            if (Phase != global::MazeEscape.Phase.Playing || !HasKey) return false;
            Phase = global::MazeEscape.Phase.Won;
            return true;
        }
        public int Stars => 1 + (Health.Lives >= 2 ? 1 : 0) + (Health.Lives == 3 && Timer.Remaining >= 120 ? 1 : 0);
    }
}