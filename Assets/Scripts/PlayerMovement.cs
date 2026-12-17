using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Transform playerVisual;
    [SerializeField, Range(0f, 45f)] private float tiltAngle = 20f;
    [SerializeField, Min(1f)] private float tiltSpeed = 180f;

    private Camera gameCamera;
    private BoxCollider playerCollider;
    private Quaternion restingVisualRotation;

    private void Start()
    {
        gameCamera = Camera.main;
        playerCollider = GetComponent<BoxCollider>();
        if (playerVisual != null)
        {
            restingVisualRotation = playerVisual.localRotation;
        }
    }

    private void Update()
    {
        Vector3 currentPosition = transform.position;
        Vector3 nextPosition = currentPosition + ReadDirection() * speed * Time.deltaTime;
        Vector3 clampedPosition = ClampToScreen(nextPosition);
        transform.position = clampedPosition;
        UpdateVisualTilt(clampedPosition.x - currentPosition.x);
    }

    private void UpdateVisualTilt(float horizontalMovement)
    {
        if (playerVisual == null)
        {
            return;
        }

        // 실제 좌우 이동에 맞춰 외형만 기울이고, 멈추면 처음 자세로 돌아온다.
        float angle = Mathf.Approximately(horizontalMovement, 0f)
            ? 0f
            : -Mathf.Sign(horizontalMovement) * tiltAngle;
        // 기체의 로컬 앞뒤 축을 중심으로 돌려 날개가 기울도록 한다.
        Quaternion localBank = Quaternion.AngleAxis(angle, Vector3.forward);
        Quaternion targetRotation = restingVisualRotation * localBank;
        playerVisual.localRotation = Quaternion.RotateTowards(
            playerVisual.localRotation, targetRotation, tiltSpeed * Time.deltaTime);
    }

    private Vector3 ReadDirection()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return Vector3.zero;
        }

        // 서로 반대인 키를 함께 누르면 해당 방향의 입력은 상쇄된다.
        float horizontal = (keyboard.dKey.isPressed ? 1f : 0f)
            - (keyboard.aKey.isPressed ? 1f : 0f);
        float vertical = (keyboard.wKey.isPressed ? 1f : 0f)
            - (keyboard.sKey.isPressed ? 1f : 0f);

        // 대각선도 같은 속도로 움직이며, Z 위치는 유지한다.
        return new Vector3(horizontal, vertical, 0f).normalized;
    }

    private Vector3 ClampToScreen(Vector3 position)
    {
        if (gameCamera == null || playerCollider == null)
        {
            return position;
        }

        float depth = gameCamera.WorldToViewportPoint(position).z;
        Vector3 bottomLeft = gameCamera.ViewportToWorldPoint(new Vector3(0f, 0f, depth));
        Vector3 topRight = gameCamera.ViewportToWorldPoint(new Vector3(1f, 1f, depth));
        Vector3 screenCenter = (bottomLeft + topRight) * 0.5f;

        // 외형이 바뀌어도 Player의 충돌 영역을 기준으로 화면 경계를 계산한다.
        Bounds playerBounds = playerCollider.bounds;
        Vector3 centerOffset = playerBounds.center - transform.position;
        Vector3 nextCenter = position + centerOffset;
        float allowedX = Mathf.Max(0f, topRight.x - screenCenter.x - playerBounds.extents.x);
        float allowedY = Mathf.Max(0f, topRight.y - screenCenter.y - playerBounds.extents.y);
        position.x = Mathf.Clamp(nextCenter.x, screenCenter.x - allowedX, screenCenter.x + allowedX) - centerOffset.x;
        position.y = Mathf.Clamp(nextCenter.y, screenCenter.y - allowedY, screenCenter.y + allowedY) - centerOffset.y;
        return position;
    }
}
