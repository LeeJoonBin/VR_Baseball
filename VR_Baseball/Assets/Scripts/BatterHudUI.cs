using UnityEngine;
using UnityEngine.UI;

public class BatterHudUI : MonoBehaviour
{
    [SerializeField] private Text _statusText;
    [SerializeField] private Text _ballsLeftText;
    [SerializeField] private Text _hitsText;
    [SerializeField] private Text _scoreText;

    [SerializeField] private Text _gradeText;
    [SerializeField] private Text _distanceText;
    [SerializeField] private Text _speedText;
    [SerializeField] private Text _angleText;
    [SerializeField] private Text _bestDistanceText;

    [SerializeField] private Image _btnSlowImage;
    [SerializeField] private Image _btnNormalImage;
    [SerializeField] private Image _btnFastImage;

    private readonly Color _activeSpeedColor = new Color(0.15f, 0.56f, 0.92f);
    private readonly Color _inactiveSpeedColor = new Color(0.16f, 0.24f, 0.36f);

    private void Start()
    {
        BattingManager gm = BattingManager.Instance;
        gm.OnStatsChanged += RefreshSessionStats;
        gm.OnHitRecorded += RefreshHitTelemetry;
        gm.OnStatusChanged += RefreshStatus;
        gm.OnSpeedChanged += RefreshSpeedButtons;
        gm.OnGameReset += ResetTelemetryUI;

        RefreshSessionStats();
        ResetTelemetryUI();
        RefreshSpeedButtons(gm.PitchSpeed);
    }

    private void OnDestroy()
    {
        if (BattingManager.Instance == null) return;

        BattingManager gm = BattingManager.Instance;
        gm.OnStatsChanged -= RefreshSessionStats;
        gm.OnHitRecorded -= RefreshHitTelemetry;
        gm.OnStatusChanged -= RefreshStatus;
        gm.OnSpeedChanged -= RefreshSpeedButtons;
        gm.OnGameReset -= ResetTelemetryUI;
    }

    private void RefreshSessionStats()
    {
        BattingManager gm = BattingManager.Instance;
        _ballsLeftText.text = $"{gm.BallsLeft} / {gm.TotalBalls}";
        _hitsText.text = gm.Hits.ToString();
        _scoreText.text = gm.Score.ToString("D4");
    }

    private void RefreshStatus(string status)
    {
        _statusText.text = status;
        if (status == "PLAYING") _statusText.color = new Color(0.35f, 0.86f, 1.0f);
        else if (status == "FINISH") _statusText.color = new Color(1.0f, 0.84f, 0.22f);
        else _statusText.color = new Color(0.28f, 0.95f, 0.56f);
    }

    private void RefreshHitTelemetry(HitResult result)
    {
        _gradeText.text = FormatGrade(result.Grade);
        _gradeText.color = GetGradeColor(result.Grade);
        _distanceText.text = $"{result.Distance:F1} m";
        _speedText.text = $"{result.Speed:F0} km/h";
        _angleText.text = $"{result.Angle:F1} deg";
        _bestDistanceText.text = $"{BattingManager.Instance.BestDistance:F1} m";
    }

    private void ResetTelemetryUI()
    {
        _gradeText.text = "-- READY TO BAT --";
        _gradeText.color = Color.white;
        _distanceText.text = "0.0 m";
        _speedText.text = "0 km/h";
        _angleText.text = "0.0 deg";
        _bestDistanceText.text = "0.0 m";
    }

    private void RefreshSpeedButtons(float speed)
    {
        _btnSlowImage.color = Mathf.Approximately(speed, 80f) ? _activeSpeedColor : _inactiveSpeedColor;
        _btnNormalImage.color = Mathf.Approximately(speed, 100f) ? _activeSpeedColor : _inactiveSpeedColor;
        _btnFastImage.color = Mathf.Approximately(speed, 120f) ? _activeSpeedColor : _inactiveSpeedColor;
    }

    private static string FormatGrade(HitGrade grade)
    {
        switch (grade)
        {
            case HitGrade.HomeRun: return "HOME RUN!!";
            case HitGrade.Triple:  return "TRIPLE!";
            case HitGrade.Double:  return "DOUBLE!";
            case HitGrade.Single:  return "SINGLE HIT!";
            case HitGrade.Out:     return "OUT";
            case HitGrade.Foul:    return "FOUL";
            default:               return "MISS";
        }
    }

    private static Color GetGradeColor(HitGrade grade)
    {
        switch (grade)
        {
            case HitGrade.HomeRun: return new Color(1.0f, 0.85f, 0.15f);
            case HitGrade.Triple:  return new Color(1.0f, 0.58f, 0.15f);
            case HitGrade.Double:  return new Color(0.25f, 0.88f, 1.0f);
            case HitGrade.Single:  return new Color(0.32f, 0.98f, 0.52f);
            case HitGrade.Foul:    return new Color(0.95f, 0.85f, 0.45f);
            default:               return new Color(0.85f, 0.35f, 0.35f);
        }
    }
}
