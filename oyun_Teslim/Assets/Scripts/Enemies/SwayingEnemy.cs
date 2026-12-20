using UnityEngine;

public class SwayingEnemy : EnemyPrototype
{
    [Header("Salınım (Zigzag) Ayarları")]
    [SerializeField] private float swayFrequency = 3f;
    [SerializeField] private float swayAmplitude = 1.6f;

    private float _spawnX;
    private float _elapsedTime;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 2;
        moveSpeed = 2.8f;
    }

    protected override void Start()
    {
        base.Start();
        _spawnX = _cachedTransform.position.x;
        _elapsedTime = 0f;
    }

    protected override void MoveEnemy()
    {
        _elapsedTime += Time.deltaTime;

        float nextY = _cachedTransform.position.y - (moveSpeed * Time.deltaTime);
        float rawX = _spawnX + Mathf.Sin(_elapsedTime * swayFrequency) * swayAmplitude;
        float clampedX = Mathf.Clamp(rawX, _minX, _maxX);

        _cachedTransform.position = new Vector3(clampedX, nextY, _cachedTransform.position.z);
    }
}