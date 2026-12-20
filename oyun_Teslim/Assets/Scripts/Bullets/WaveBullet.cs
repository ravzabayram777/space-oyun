using UnityEngine;

public class WaveBullet : BulletPrototype
{
    [Header("Dalga Hareket Ayarları")]
    [SerializeField] private float waveFrequency = 12f;
    [SerializeField] private float waveAmplitude = 1.2f;

    private float _startX;
    private float _elapsedTime;

    protected override void Awake()
    {
        base.Awake();
        moveSpeed = 13f;
    }

    protected override void Start()
    {
        base.Start();
        _startX = _cachedTransform.position.x;
        _elapsedTime = 0f;
    }

    protected override void MoveBullet()
    {
        _elapsedTime += Time.deltaTime;

        float nextY = _cachedTransform.position.y + (moveSpeed * Time.deltaTime);
        float nextX = _startX + Mathf.Sin(_elapsedTime * waveFrequency) * waveAmplitude;

        _cachedTransform.position = new Vector3(nextX, nextY, _cachedTransform.position.z);
    }
}