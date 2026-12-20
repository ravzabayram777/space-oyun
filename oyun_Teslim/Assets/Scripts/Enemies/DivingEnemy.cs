using UnityEngine;

public class DivingEnemy : EnemyPrototype
{
    [Header("Hızlı Dalış Ayarları")]
    [SerializeField] private float hoverDuration = 0.85f;
    [SerializeField] private float diveSpeedMultiplier = 3.2f;

    private float _stateTimer;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 1;
        moveSpeed = 2.4f;
    }

    protected override void Start()
    {
        base.Start();
        _stateTimer = 0f;
    }

    protected override void MoveEnemy()
    {
        _stateTimer += Time.deltaTime;

        float activeSpeed = (_stateTimer >= hoverDuration)
            ? moveSpeed * diveSpeedMultiplier
            : moveSpeed * 0.6f;

        _cachedTransform.Translate(Vector3.down * (activeSpeed * Time.deltaTime), Space.World);
    }
}