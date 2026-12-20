using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class BulletPrototype : MonoBehaviour
{
    [Header("Temel Mermi Ayarları")]
    [SerializeField] protected float moveSpeed = 10f;
    [SerializeField] private float destroyOffsetY = 1f;

    // Önbelleğe alınan referanslar
    protected Transform _cachedTransform;
    protected SpriteRenderer _spriteRenderer;
    private Camera _mainCamera;

    private float _topBoundY;

    protected virtual void Awake()
    {
        // Referansları Awake içinde önbelleğe alıyoruz
        _cachedTransform = transform;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _mainCamera = Camera.main;
    }

    protected virtual void Start()
    {
        CalculateTopScreenBound();
    }

    private void Update()
    {
        MoveBullet();
        CheckOutOfBounds();
    }

    /// <summary>
    /// Prototype Pattern: Mevcut mermi şablonunu belirtilen konum ve açıyla klonlar.
    /// </summary>
    public virtual BulletPrototype Clone(Vector3 spawnPosition, Quaternion spawnRotation)
    {
        BulletPrototype clonedInstance = Instantiate(this, spawnPosition, spawnRotation);
        return clonedInstance;
    }

    protected abstract void MoveBullet();

    private void CalculateTopScreenBound()
    {
        if (_mainCamera == null) return;

        float zDistance = Mathf.Abs(_mainCamera.transform.position.z - _cachedTransform.position.z);
        Vector3 topRight = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, zDistance));
        _topBoundY = topRight.y + destroyOffsetY;
    }

    private void CheckOutOfBounds()
    {
        if (_cachedTransform.position.y >= _topBoundY)
        {
            Destroy(gameObject);
        }
    }
}