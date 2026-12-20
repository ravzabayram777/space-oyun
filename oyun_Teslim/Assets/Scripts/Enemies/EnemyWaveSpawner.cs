using UnityEngine;

public class EnemyWaveSpawner : MonoBehaviour
{
    [Header("Düşman Prototipleri (Prefab)")]
    [SerializeField] private EnemyPrototype[] enemyPrototypes;

    [Header("Game Loop Üretim Temposu")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int enemiesPerWave = 3;
    [SerializeField] private float topSpawnOffsetY = 0.8f;
    [SerializeField] private float horizontalPadding = 1.2f;

    // Önbelleğe alınan referanslar
    private Transform _cachedTransform;
    private Camera _mainCamera;

    private float _spawnTimer;
    private float _minSpawnX;
    private float _maxSpawnX;
    private float _spawnY;

    private void Awake()
    {
        _cachedTransform = transform;
        _mainCamera = Camera.main;
    }

    private void Start()
    {
        CalculateTopSpawnBounds();

        // Oyun başlar başlamaz ilk üçlü grubu hemen gönder
        _spawnTimer = spawnInterval;
    }

    private void Update()
    {
        if (enemyPrototypes == null || enemyPrototypes.Length == 0) return;

        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= spawnInterval)
        {
            _spawnTimer = 0f;
            SpawnRandomTrioWave();
        }
    }

    private void CalculateTopSpawnBounds()
    {
        if (_mainCamera == null) return;

        float zDistance = Mathf.Abs(_mainCamera.transform.position.z - _cachedTransform.position.z);
        Vector3 topLeft = _mainCamera.ViewportToWorldPoint(new Vector3(0f, 1f, zDistance));
        Vector3 topRight = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, zDistance));

        _minSpawnX = topLeft.x + horizontalPadding;
        _maxSpawnX = topRight.x - horizontalPadding;
        _spawnY = topLeft.y + topSpawnOffsetY;
    }

    private void SpawnRandomTrioWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            int randomIndex = Random.Range(0, enemyPrototypes.Length);
            EnemyPrototype chosenPrototype = enemyPrototypes[randomIndex];
            if (chosenPrototype == null) continue;

            // Ekran genişliğini grup sayısına bölerek düşmanların üst üste binmesini önle
            float normalizedSlot = (enemiesPerWave == 1)
                ? 0.5f
                : (float)i / (enemiesPerWave - 1);

            float slotX = Mathf.Lerp(_minSpawnX, _maxSpawnX, normalizedSlot);
            float randomVerticalJitter = Random.Range(0f, 0.7f);

            Vector3 spawnPosition = new Vector3(slotX, _spawnY + randomVerticalJitter, 0f);
            chosenPrototype.Clone(spawnPosition, Quaternion.identity);
        }
    }
}