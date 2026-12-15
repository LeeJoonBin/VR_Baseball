using UnityEngine;

public class PitchingMachine : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _targetZone;
    
    [Header("Settings")]
    [SerializeField] private float _x;
    [SerializeField] private float _y;
    [SerializeField] private float _spinSpeed;
    [SerializeField] private PitchData[] _pitchDatas;
    
    private bool _isSpinning;
    
    public Baseball Pitch(float speed, PitchType pitchType)
    {
        PitchData data = _pitchDatas[(int)pitchType];
        Vector3 startPosition = _spawnPoint.position;
        Vector3 targetPosition = _targetZone.position + new Vector3(Random.Range(-_x, _x), Random.Range(-_y, _y), 0);
        float finalSpeed = speed * data.Speed;
        
        Vector3 launchVelocity = CalculateVelocity(startPosition, targetPosition, finalSpeed, data.Movement);
        Baseball baseball = BallPool.Instance.Get(startPosition, _spawnPoint.rotation);
        baseball.Launch(launchVelocity, data.Movement);
        return baseball;
    }

    private Vector3 CalculateVelocity(Vector3 startPosition, Vector3 targetPosition, float speed, Vector3 movement)
    {
        float horSpeed = speed / 3.6f;
        Vector3 displacement = targetPosition - startPosition;
        float horDistance = new Vector3(displacement.x, 0f, displacement.z).magnitude;
        float flightTime = horDistance / horSpeed;
        
        Vector3 totalAccel = Physics.gravity + movement;
        return (displacement - 0.5f * totalAccel * flightTime * flightTime) / flightTime;
    }
}
