using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 3f;
    [SerializeField, Min(0.1f)] private float lifetime = 15f;

    private Vector3 moveDirection = Vector3.down;
    private Rigidbody body;
    private GameScore gameScore;
    private bool hitHandled;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public void Initialize(Vector3 playerPosition, GameScore gameScore)
    {
        this.gameScore = gameScore;

        // 생성 시점의 Player 위치만 사용하고, Z 방향으로는 이동하지 않는다.
        if (Random.Range(0, 2) == 0)
        {
            return;
        }

        Vector3 toPlayer = playerPosition - transform.position;
        toPlayer.z = 0f;
        if (toPlayer != Vector3.zero)
        {
            moveDirection = toPlayer.normalized;
        }
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        body.MovePosition(body.position + moveDirection * (speed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hitHandled)
        {
            return;
        }

        if (other.TryGetComponent(out Bullet bullet))
        {
            if (!bullet.TryConsume())
            {
                return;
            }

            if (gameScore != null)
            {
                gameScore.AddEnemyPoints();
            }
        }
        else if (other.TryGetComponent<PlayerMovement>(out _))
        {
            Debug.Log("Player Hit");
            if (other.TryGetComponent(out PlayerHealth health))
            {
                health.TakeHit();
            }
        }
        else
        {
            return;
        }

        // 같은 물리 계산에서 여러 물체가 닿아도 제거는 한 번만 처리한다.
        hitHandled = true;
        Destroy(gameObject);
    }
}
