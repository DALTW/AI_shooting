using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class DestroyOutsideGameView : MonoBehaviour
{
    private readonly Plane[] cameraPlanes = new Plane[6];
    private Camera gameCamera;
    private MeshRenderer objectRenderer;

    private void Start()
    {
        gameCamera = Camera.main;
        objectRenderer = GetComponent<MeshRenderer>();
    }

    private void LateUpdate()
    {
        if (gameCamera == null)
        {
            return;
        }

        // 이동이 끝난 뒤 게임 카메라 밖으로 몸체 전체가 나갔는지 확인한다.
        GeometryUtility.CalculateFrustumPlanes(gameCamera, cameraPlanes);
        if (!GeometryUtility.TestPlanesAABB(cameraPlanes, objectRenderer.bounds))
        {
            Destroy(gameObject);
        }
    }
}
