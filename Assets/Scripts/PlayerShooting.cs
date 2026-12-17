using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField, Min(0f)] private float spawnOffset = 0.7f;
    [SerializeField, Range(1f, 89f)] private float spreadAngle = 20f;
    [SerializeField, Min(0.01f)] private float fireinterval = 0.1f;

    private double nextFireTime;

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || bulletPrefab == null)
        {
            return;
        }

        // 이번 프레임의 이동이 끝난 Player 위치를 기준으로 발사 지점을 정한다.
        Vector3 spawnPosition = transform.position + Vector3.up * spawnOffset;

        double now = Time.timeAsDouble;
        bool justPressed = mouse.leftButton.wasPressedThisFrame;
        if (justPressed || (mouse.leftButton.isPressed && now >= nextFireTime))
        {
            Fire(spawnPosition, 0f);

            // 처음에는 바로 쏘고, 이후에는 정해진 간격을 유지한다.
            double shotTime = justPressed ? now : nextFireTime;
            nextFireTime = shotTime + fireinterval;
            if (nextFireTime <= now)
            {
                // 프레임이 늦어졌으면 밀린 총알을 한꺼번에 쏘지 않는다.
                nextFireTime = now + fireinterval;
            }
        }

        if (mouse.rightButton.wasPressedThisFrame)
        {
            Fire(spawnPosition, spreadAngle);
            Fire(spawnPosition, 0f);
            Fire(spawnPosition, -spreadAngle);
        }
    }

    private void Fire(Vector3 spawnPosition, float angle)
    {
        // 화면을 향하는 Z축을 기준으로 총알 방향을 돌린다.
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        Instantiate(bulletPrefab, spawnPosition, rotation);
    }
}
