using UnityEngine;

public class AngledFastBullet : BulletPrototype
{
    [Header("Açılı Hareket Ayarları")]
    [SerializeField] private float launchAngleDegrees = 15f;
    [SerializeField] private bool alternateSideEachShot = true;

    private static int _shotCounter;
    private Vector3 _moveDirection;

    protected override void Awake()
    {
        base.Awake();
        moveSpeed = 15f;
    }

    protected override void Start()
    {
        base.Start();

        float finalAngle = launchAngleDegrees;
        if (alternateSideEachShot)
        {
            _shotCounter++;
            finalAngle = (_shotCounter % 2 == 0) ? launchAngleDegrees : -launchAngleDegrees;
        }

        float radians = finalAngle * Mathf.Deg2Rad;
        _moveDirection = new Vector3(Mathf.Sin(radians), Mathf.Cos(radians), 0f).normalized;

        // Mermi görselini gidiş açısına doğru döndür
        _cachedTransform.rotation = Quaternion.Euler(0f, 0f, -finalAngle);
    }

    protected override void MoveBullet()
    {
        _cachedTransform.Translate(_moveDirection * (moveSpeed * Time.deltaTime), Space.World);
    }
}