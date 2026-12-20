using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PlayerWeaponController))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float bottomMargin = 1f;

    [Header("Durum Görselleri ve Süreleri")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite firingSprite;
    [SerializeField] private float firingStateDuration = 0.25f;

    // Önbelleğe alınan referanslar
    private Transform _cachedTransform;
    private SpriteRenderer _spriteRenderer;
    private PlayerWeaponController _weaponController;
    private Camera _mainCamera;

    private float _minX;
    private float _maxX;

    // State Machine ve Durumlar
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerNormalState NormalState { get; private set; }
    public PlayerFiringState FiringState { get; private set; }

    public Sprite NormalSprite => normalSprite;
    public Sprite FiringSprite => firingSprite;
    public float FiringStateDuration => firingStateDuration;
    public bool IsFiringRequested { get; private set; }

    private void Awake()
    {
        _cachedTransform = transform;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _weaponController = GetComponent<PlayerWeaponController>();
        _mainCamera = Camera.main;

        StateMachine = new PlayerStateMachine();
        NormalState = new PlayerNormalState(this);
        FiringState = new PlayerFiringState(this);
    }

    private void Start()
    {
        CalculateScreenBounds();
        StateMachine.Initialize(NormalState);
    }

    private void Update()
    {
        StateMachine.CurrentState?.Update();
    }

    private void CalculateScreenBounds()
    {
        float zDistance = Mathf.Abs(_mainCamera.transform.position.z - _cachedTransform.position.z);
        Vector3 bottomLeft = _mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, zDistance));
        Vector3 bottomRight = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 0f, zDistance));

        float halfWidth = _spriteRenderer.bounds.extents.x;
        _minX = bottomLeft.x + halfWidth;
        _maxX = bottomRight.x - halfWidth;

        Vector3 initialPosition = _cachedTransform.position;
        initialPosition.y = bottomLeft.y + bottomMargin;
        _cachedTransform.position = initialPosition;
    }

    public void Move(float direction)
    {
        Vector3 currentPosition = _cachedTransform.position;
        currentPosition.x += direction * moveSpeed * Time.deltaTime;
        currentPosition.x = Mathf.Clamp(currentPosition.x, _minX, _maxX);
        _cachedTransform.position = currentPosition;
    }

    public void RequestFire()
    {
        IsFiringRequested = true;
    }

    public void ConsumeFireRequest()
    {
        IsFiringRequested = false;
    }

    public void TriggerWeaponFire()
    {
        _weaponController.FireActivePrototype();
    }

    public void SetSprite(Sprite targetSprite)
    {
        if (targetSprite != null)
        {
            _spriteRenderer.sprite = targetSprite;
        }
    }
}