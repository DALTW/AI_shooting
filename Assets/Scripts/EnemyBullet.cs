using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 6f;

    private Rigidbody body;
    private Vector3 moveDirection = Vector3.down;
    private bool hitPlayer;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public void SetDirection(Vector3 direction)
    {
        // Player와 같은 XY 평면에서 이동하도록 방향을 정한다.
        direction.z = 0f;
        if (direction != Vector3.zero)
        {
            moveDirection = direction.normalized;
        }
    }

    private void FixedUpdate()
    {
        body.MovePosition(body.position + moveDirection * (speed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
        // Player와 접촉했을 때만 적 탄을 제거하고 메시지를 남긴다.
        if (hitPlayer || !other.TryGetComponent<PlayerMovement>(out _))
        {
            return;
        }

        hitPlayer = true;
        Debug.Log("Player HIt");
        if (other.TryGetComponent(out PlayerHealth health))
        {
            health.TakeHit();
        }

        Destroy(gameObject);
    }
}
