using UnityEngine;

public class Timer : MonoBehaviour
{
    private static float startedAt;
    private static float finishedTime;
    private static bool running;
    private bool finished;
    private float? disconnectedAt;

    public static float elapsedTime => running ? Time.time - startedAt : finishedTime;
    public static int numberDroneDied { get; private set; }
    private float disconnectedTime;
    public float elapsedTimeNetwork => disconnectedTime + (disconnectedAt.HasValue ? Time.time - disconnectedAt.Value : 0f);
    public bool IsRunning => running;

    private void Awake() => Restart();

    public void Restart()
    {
        running = false;
        finished = false;
        finishedTime = 0f;
        disconnectedAt = null;
        disconnectedTime = 0f;
        numberDroneDied = 0;
    }

    public void StartTimer()
    {
        if (running || finished) return;
        startedAt = Time.time;
        running = true;
        SwarmTrajectoryRecorder.MarkTrialStart("Run");
    }

    public void StopTimer()
    {
        if (!running) return;
        StopTimerNetwork();
        finishedTime = elapsedTime;
        running = false;
        finished = true;
        SwarmTrajectoryRecorder.MarkTrialStop("Run");
    }

    public void DroneDiedCallback() => numberDroneDied++;

    public void StartTimerNetwork()
    {
        if (running && !disconnectedAt.HasValue)
            disconnectedAt = Time.time;
    }

    public void StopTimerNetwork()
    {
        if (!disconnectedAt.HasValue) return;
        disconnectedTime += Time.time - disconnectedAt.Value;
        disconnectedAt = null;
    }

    public static bool isValidTime() =>
        !LevelConfiguration._TimeSensitive || elapsedTime <= LevelConfiguration._TimeToComplete;
}
