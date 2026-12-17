using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 12f;
    [SerializeField, Min(0.1f)] private float lifetime = 3f;

    private Rigidbody body;
    private bool consumed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public bool TryConsume()
    {
        // 실제 삭제 전에도 같은 총알이 다른 적에게 다시 맞지 않게 한다.
        if (consumed)
        {
            return false;
        }

        consumed = true;
        Destroy(gameObject);
        return true;
    }

    private void Start()
    {
        // 화면 밖으로 지나간 총알이 씬에 쌓이지 않도록 정리한다.
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        // 물리 계산 주기에 맞춰 발사 방향으로 이동한다.
        body.MovePosition(body.position + transform.up * (speed * Time.fixedDeltaTime));
    }
}
