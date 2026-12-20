using UnityEngine;

public class StraightBullet : BulletPrototype
{
    protected override void MoveBullet()
    {
        _cachedTransform.Translate(Vector3.up * (moveSpeed * Time.deltaTime), Space.World);
    }
}