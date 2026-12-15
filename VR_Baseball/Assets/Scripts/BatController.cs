using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
public class BatController : MonoBehaviour
{
    [Header("Points")]
    [SerializeField] private Transform _start;
    [SerializeField] private Transform _sweet;
    [SerializeField] private Transform _end;

    [Header("Settings")]
    [SerializeField] private LayerMask _ballLayer = ~0;
    [SerializeField] private float _power = 2f;

    private CapsuleCollider _capsule;
    private float _dt;

    private Vector3 _prevStart;
    private Vector3 _prevEnd;
    private Vector3 _prevSweet;

    private Vector3 _curStart;
    private Vector3 _curEnd;
    private Vector3 _curSweet;
    private Vector3 _velocity;

    private void Awake() => _capsule = GetComponent<CapsuleCollider>();

    private void Start()
    {
        _dt = Time.fixedDeltaTime;
        _prevStart = _start.position;
        _prevEnd = _end.position;
        _prevSweet = _sweet.position;
    }

    private void FixedUpdate() => Swing();

    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint contact = collision.GetContact(0);
        TryHit(collision.collider, contact.point, -contact.normal);
    }

    private static void CalcVelocity(
        float dt,
        Transform start,
        Transform end,
        Transform sweet,
        Vector3 prevSweet,
        out Vector3 curStart,
        out Vector3 curEnd,
        out Vector3 curSweet,
        out Vector3 velocity)
    {
        curStart = start.position;
        curEnd = end.position;
        curSweet = sweet.position;
        velocity = (curSweet - prevSweet) / dt;
    }

    private void Swing()
    {
        CalcVelocity(
            _dt, _start, _end, _sweet, _prevSweet,
            out _curStart, out _curEnd, out _curSweet, out _velocity);

        CheckHit();

        _prevStart = _curStart;
        _prevEnd = _curEnd;
        _prevSweet = _curSweet;
    }

    private void CheckHit()
    {
        Vector3 prevMid = (_prevStart + _prevEnd) * 0.5f;
        Vector3 curMid = (_curStart + _curEnd) * 0.5f;
        Vector3 dir = (curMid - prevMid).normalized;
        float dist = Vector3.Distance(prevMid, curMid);
        int mask = _ballLayer.value;

        if (dist > 0f)
        {
            RaycastHit[] hits = Physics.CapsuleCastAll(_prevStart, _prevEnd, _capsule.radius, dir, dist, mask);
            foreach (RaycastHit hit in hits)
            {
                if (TryHit(hit.collider, hit.point, dir)) return;
            }
        }

        Collider[] overlaps = Physics.OverlapCapsule(_curStart, _curEnd, _capsule.radius, mask);
        foreach (Collider col in overlaps)
        {
            if (TryHit(col, col.transform.position, dir)) return;
        }
    }

    private bool TryHit(Collider col, Vector3 hitPos, Vector3 fallbackDir)
    {
        if (!col.TryGetComponent<Baseball>(out Baseball ball)) return false;

        Vector3 launchVelocity = _velocity.sqrMagnitude > 1f
            ? _velocity * _power
            : fallbackDir.normalized * 8f;

        StartCoroutine(IgnoreTemp(col));
        ball.OnHitByBat(launchVelocity);
        return true;
    }

    private IEnumerator IgnoreTemp(Collider ballCol)
    {
        Physics.IgnoreCollision(_capsule, ballCol, true);
        yield return new WaitForSeconds(0.2f);
        if (ballCol != null) Physics.IgnoreCollision(_capsule, ballCol, false);
    }
}
