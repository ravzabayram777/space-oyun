using UnityEngine;

public class PlayerWeaponController : MonoBehaviour, IEnemyObserver
{
    [Header("Mermi Prototipleri (Prefab)")]
    [SerializeField] private BulletPrototype bulletType01Prototype; // 0-1 düşman
    [SerializeField] private BulletPrototype bulletType02Prototype; // 2-4 düşman
    [SerializeField] private BulletPrototype bulletType03Prototype; // 5+ düşman

    [Header("Ateş Noktası ve İlerleme")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private int enemiesDefeated;

    // Önbelleğe alınan referans
    private Transform _cachedTransform;

    public int EnemiesDefeated => enemiesDefeated;

    private void Awake()
    {
        _cachedTransform = transform;
    }

    private void OnEnable()
    {
        EnemyEventDispatcher.RegisterObserver(this);
    }

    private void OnDisable()
    {
        EnemyEventDispatcher.UnregisterObserver(this);
    }

    private void Start()
    {
        if (firePoint == null)
        {
            firePoint = _cachedTransform;
        }
    }

    public void OnEnemyDefeated(EnemyPrototype defeatedEnemy)
    {
        RegisterEnemyKill();
    }

    public void FireActivePrototype()
    {
        BulletPrototype selectedPrototype = GetPrototypeForCurrentKills();
        if (selectedPrototype == null) return;

        selectedPrototype.Clone(firePoint.position, Quaternion.identity);
    }

    private BulletPrototype GetPrototypeForCurrentKills()
    {
        if (enemiesDefeated >= 5 && bulletType03Prototype != null)
        {
            return bulletType03Prototype;
        }

        if (enemiesDefeated >= 2 && bulletType02Prototype != null)
        {
            return bulletType02Prototype;
        }

        return bulletType01Prototype;
    }

    public void RegisterEnemyKill()
    {
        enemiesDefeated++;
    }
}