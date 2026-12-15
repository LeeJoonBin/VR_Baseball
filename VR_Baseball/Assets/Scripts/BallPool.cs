using System.Collections.Generic;
using UnityEngine;

public class BallPool : Singleton<BallPool>
{
    [SerializeField] private Baseball _ballPrefab;
    [SerializeField] private int _ballCount = 20;
    
    private readonly Queue<Baseball> _pool = new Queue<Baseball>();

    protected override void Awake()
    {
        base.Awake();
        CreatePool();
    }
    
    public Baseball Get(Vector3 position, Quaternion rotation)
    {
        Baseball ball = _pool.Dequeue();
        ball.transform.SetPositionAndRotation(position, rotation);
        ball.gameObject.SetActive(true);
        return ball;
    }

    public void Release(Baseball ball)
    {
        ball.gameObject.SetActive(false);
        _pool.Enqueue(ball);
    }

    private void CreatePool()
    {
        for (int i = 0; i < _ballCount; i++)
        {
            Baseball ball = Instantiate(_ballPrefab, transform);
            ball.gameObject.SetActive(false);
            _pool.Enqueue(ball);
        }
    }
}
