using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField, Min(0f)] private float firstShotDelay = 1f;
    [SerializeField, Min(0.1f)] private float shotInterval = 2f;

    private Transform target;
    private float timeUntilShot;

    private void Awake()
    {
        timeUntilShot = firstShotDelay;
    }

    public void SetTarget(Transform player)
    {
        target = player;
    }

    private void LateUpdate()
    {
        if (target == null || bulletPrefab == null)
        {
            return;
        }

        timeUntilShot -= Time.deltaTime;
        if (timeUntilShot > 0f)
        {
            return;
        }

        timeUntilShot = shotInterval;

        // 발사하는 순간의 Player 위치를 사용한다.
        Vector3 spawnPosition = transform.position;
        EnemyBullet bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        bullet.SetDirection(target.position - spawnPosition);
    }
}
