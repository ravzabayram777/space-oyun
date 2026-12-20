using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public abstract class EnemyPrototype : MonoBehaviour
{
    [Header("Temel Düşman Ayarları")]
    [SerializeField] protected int maxHealth = 2;
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] private float destroyOffsetY = 1.5f;

    // Önbelleğe alınan referanslar
    protected Transform _cachedTransform;
    protected SpriteRenderer _spriteRenderer;
    private Camera _mainCamera;

    protected float _minX;
    protected float _maxX;
    private float _bottomBoundY;
    private int _currentHealth;
    private bool _isDefeated;

    protected virtual void Awake()
    {
        // Referansları Awake içinde önbelleğe alıyoruz
        _cachedTransform = transform;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _mainCamera = Camera.main;
        _currentHealth = maxHealth;
    }

    protected virtual void Start()
    {
        CalculateScreenBounds();
    }

    protected virtual void Update()
    {
        MoveEnemy();
        CheckOutOfBounds();
    }

    /// <summary>
    /// Prototype Pattern: Düşman şablonunu belirtilen konum ve açıyla klonlar.
    /// </summary>
    public virtual EnemyPrototype Clone(Vector3 spawnPosition, Quaternion spawnRotation)
    {
        return Instantiate(this, spawnPosition, spawnRotation);
    }

    protected abstract void MoveEnemy();

    public void TakeDamage(int damageAmount)
    {
        if (_isDefeated) return;

        _currentHealth -= damageAmount;

        if (_currentHealth <= 0)
        {
            DefeatEnemy();
        }
    }

    private void DefeatEnemy()
    {
        _isDefeated = true;

        // Observer Pattern: Düşmanın yok edildiğini tüm dinleyicilere bildir
        EnemyEventDispatcher.NotifyEnemyDefeated(this);

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDefeated) return;

        if (other.TryGetComponent<BulletPrototype>(out BulletPrototype bullet))
        {
            Destroy(bullet.gameObject);
            TakeDamage(1);
        }
    }

    private void CalculateScreenBounds()
    {
        if (_mainCamera == null) return;

        float zDistance = Mathf.Abs(_mainCamera.transform.position.z - _cachedTransform.position.z);
        Vector3 bottomLeft = _mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, zDistance));
        Vector3 bottomRight = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 0f, zDistance));

        float halfWidth = _spriteRenderer.bounds.extents.x;
        _minX = bottomLeft.x + halfWidth;
        _maxX = bottomRight.x - halfWidth;
        _bottomBoundY = bottomLeft.y - destroyOffsetY;
    }

    private void CheckOutOfBounds()
    {
        if (_cachedTransform.position.y <= _bottomBoundY)
        {
            Destroy(gameObject);
        }
    }
}