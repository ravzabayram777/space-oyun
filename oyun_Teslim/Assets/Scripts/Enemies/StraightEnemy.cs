using UnityEngine;

public class StraightEnemy : EnemyPrototype
{
    protected override void Awake()
    {
        base.Awake();
        maxHealth = 3;
        moveSpeed = 2.2f;
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void MoveEnemy()
    {
        _cachedTransform.Translate(Vector3.down * (moveSpeed * Time.deltaTime), Space.World);
    }
}