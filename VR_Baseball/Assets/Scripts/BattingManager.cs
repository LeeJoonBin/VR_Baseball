using System;
using System.Collections;
using UnityEngine;

public class BattingManager : Singleton<BattingManager>
{
    [Header("References")]
    [SerializeField] private SignalController _signal;
    [SerializeField] private PitchingMachine _machine;

    [Header("Settings")]
    [SerializeField] private int _totalBalls = 10;
    [SerializeField] private float _pitchSpeed;
    [SerializeField] private float _signalDelay = 0.6f;
    [SerializeField] private float _nextDelay;

    public int TotalBalls => _totalBalls;
    public int BallsLeft { get; private set; }
    public int Hits { get; private set; }
    public int Score { get; private set; }
    public float BestDistance { get; private set; }
    public float PitchSpeed => _pitchSpeed;
    public bool IsPlaying { get; private set; }

    public event Action OnStatsChanged;
    public event Action<HitResult> OnHitRecorded;
    public event Action<string> OnStatusChanged;
    public event Action<float> OnSpeedChanged;
    public event Action OnGameReset;

    private Coroutine _loopCoroutine;

    private void Start() => ResetGame();

    public void StartGame()
    {
        if (IsPlaying) return;

        ResetStats();
        IsPlaying = true;
        OnGameReset?.Invoke();
        OnStatusChanged?.Invoke("PLAYING");
        _loopCoroutine = StartCoroutine(GameLoop());
    }

    public void ResetGame()
    {
        if (_loopCoroutine != null)
        {
            StopCoroutine(_loopCoroutine);
            _loopCoroutine = null;
        }

        IsPlaying = false;
        _signal.SetAllOff();
        ResetStats();
        OnGameReset?.Invoke();
        OnStatusChanged?.Invoke("READY");
        OnSpeedChanged?.Invoke(_pitchSpeed);
    }

    public void SetSpeed(float speed)
    {
        _pitchSpeed = speed;
        OnSpeedChanged?.Invoke(_pitchSpeed);
    }

    private void ResetStats()
    {
        BallsLeft = _totalBalls;
        Hits = 0;
        Score = 0;
        BestDistance = 0f;
        OnStatsChanged?.Invoke();
    }

    private IEnumerator GameLoop()
    {
        int pitchTypeCount = Enum.GetValues(typeof(PitchType)).Length;

        while (BallsLeft > 0)
        {
            _signal.ShowRed();
            yield return new WaitForSeconds(_signalDelay);

            _signal.ShowYellow();
            yield return new WaitForSeconds(_signalDelay);

            _signal.ShowGreen();

            PitchType pitchType = (PitchType)UnityEngine.Random.Range(0, pitchTypeCount);
            Baseball ball = _machine.Pitch(_pitchSpeed, pitchType);

            BallsLeft--;
            OnStatsChanged?.Invoke();

            bool done = false;
            ball.OnResultDecided += (HitResult result) =>
            {
                RecordResult(result);
                done = true;
            };

            float waitTimer = 0f;
            while (!done && waitTimer < 6f)
            {
                waitTimer += Time.deltaTime;
                yield return null;
            }

            _signal.SetAllOff();
            yield return new WaitForSeconds(_nextDelay);
        }

        IsPlaying = false;
        _loopCoroutine = null;
        OnStatusChanged?.Invoke("FINISH");
    }

    private void RecordResult(HitResult result)
    {
        if (result.Grade == HitGrade.Single ||
            result.Grade == HitGrade.Double ||
            result.Grade == HitGrade.Triple ||
            result.Grade == HitGrade.HomeRun)
        {
            Hits++;
        }

        Score += result.Score;

        if (result.Distance > BestDistance)
        {
            BestDistance = result.Distance;
        }

        OnHitRecorded?.Invoke(result);
        OnStatsChanged?.Invoke();
    }
}
