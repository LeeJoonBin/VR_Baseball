using System;
using System.Collections;
using UnityEngine;

public class Baseball : MonoBehaviour
{
    [SerializeField] private float _missZThreshold = -2.5f;
    [SerializeField] private float _returnSeconds;
    [SerializeField] private float _airDrag = 0.68f;

    public event Action<HitResult> OnResultDecided;

    private Rigidbody _rb;
    private TrailRenderer _trail;
    
    private bool _isResultDecided;
    private Vector3 _movement;
    
    private void Awake() => CacheComponents();
    
    private void Update()
    {
        if (!_isResultDecided && transform.position.z < _missZThreshold)
        {
            _isResultDecided = true;
            HitResult missResult = new HitResult
            {
                Grade = HitGrade.Miss, 
                Speed = 0f,
                Angle = 0f,
                Distance = 0f,
                Score = 0
            };
            OnResultDecided?.Invoke(missResult);
            StartCoroutine(ReturnToPool(1f));
        }
    }

    private void FixedUpdate()
    {
        if (!_isResultDecided && _movement != Vector3.zero)
        {
            _rb.AddForce(_movement, ForceMode.Acceleration);
        }
    }

    public void OnHitByBat(Vector3 launchVelocity)
    {
        if (_isResultDecided) return;
        _isResultDecided = true;

        _rb.linearVelocity = launchVelocity;
        _trail.emitting = true;

        HitResult result = CalculateHitResult(launchVelocity);
        OnResultDecided?.Invoke(result);
        StartCoroutine(ReturnToPool(_returnSeconds));
    }

    private IEnumerator ReturnToPool(float delay)
    {
        yield return new WaitForSeconds(delay);

        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _trail.emitting = false;
        _trail.Clear();
        _movement = Vector3.zero;
        OnResultDecided = null;

        BallPool.Instance.Release(this);
    }
    
    public void Launch(Vector3 initialVelocity, Vector3 movement)
    {
        StopAllCoroutines();
        _isResultDecided = false;
        _movement = movement;
        _rb.linearVelocity = initialVelocity;
        _rb.angularVelocity = Vector3.zero;
        _trail.Clear();
        _trail.emitting = true;
    }

    private HitResult CalculateHitResult(Vector3 velocity)
    {
        float speedMs = velocity.magnitude;
        float speed = speedMs * 3.6f;

        float horSpeed = new Vector2(velocity.x, velocity.z).magnitude;
        float angle = Mathf.Atan2(velocity.y, horSpeed) * Mathf.Rad2Deg;
        float horAngle = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;

        if (velocity.z <= 0f || Mathf.Abs(horAngle) > 45f)
        {
            return new HitResult
            {
                Grade = HitGrade.Foul,
                Speed = speed,
                Angle = angle,
                Distance = 0f,
                Score = 0
            };
        }

        float g = Mathf.Abs(Physics.gravity.y);
        float y0 = Mathf.Max(transform.position.y, 0.5f);
        float vy = velocity.y;
        float flightTime = (vy + Mathf.Sqrt(vy * vy + 2f * g * y0)) / g;
        float rollFactor = Mathf.Clamp01(1f - angle / 60f);
        float estimatedDistance = Mathf.Max(0f, horSpeed * flightTime * _airDrag + horSpeed * 0.6f * rollFactor);

        HitGrade grade;
        int score;
        if (speed < 45f || angle > 60f || angle < -15f)
        {
            grade = HitGrade.Out;
            score = 0;
        }
        else if (speed >= 95f && angle >= 15f && angle <= 45f)
        {
            grade = HitGrade.HomeRun;
            score = 500;
        }
        else if (speed >= 80f && angle >= 10f && angle <= 50f)
        {
            grade = HitGrade.Triple;
            score = 300;
        }
        else if (speed >= 65f && angle >= 0f && angle <= 55f)
        {
            grade = HitGrade.Double;
            score = 200;
        }
        else
        {
            grade = HitGrade.Single;
            score = 100;
        }

        return new HitResult
        {
            Grade = grade,
            Speed = speed,
            Angle = angle,
            Distance = estimatedDistance,
            Score = score
        };
    }

    private void CacheComponents()
    {
        _rb = GetComponent<Rigidbody>();
        _trail = GetComponent<TrailRenderer>();
    }
}
