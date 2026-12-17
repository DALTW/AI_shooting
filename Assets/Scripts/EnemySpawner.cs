using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private GameScore gameScore;
    [SerializeField, Min(0.1f)] private float spawnInterval = 2f;
    [SerializeField, Range(0.5f, 1f)] private float spawnHeight = 0.94f;
    [SerializeField, Range(0f, 0.45f)] private float sideMargin = 0.1f;

    private float elapsedTime;

    private void Update()
    {
        if (enemyPrefab == null || player == null || gameCamera == null)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        if (elapsedTime < spawnInterval)
        {
            return;
        }

        elapsedTime = 0f;
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        Vector3 playerPosition = player.position;
        float screenX = Random.Range(sideMargin, 1f - sideMargin);

        // 화면 위쪽의 한 점을 Player와 같은 XY 평면 위의 좌표로 바꾼다.
        Ray spawnRay = gameCamera.ViewportPointToRay(new Vector3(screenX, spawnHeight, 0f));
        Plane movementPlane = new Plane(Vector3.forward, playerPosition);
        if (movementPlane.Raycast(spawnRay, out float distance))
        {
            Enemy enemy = Instantiate(enemyPrefab, spawnRay.GetPoint(distance), Quaternion.identity);
            enemy.Initialize(playerPosition, gameScore);
            if (enemy.TryGetComponent(out EnemyShooting shooting))
            {
                shooting.SetTarget(player);
            }
        }
    }
}
