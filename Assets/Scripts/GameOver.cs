using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] private Text message;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerShooting playerShooting;

    private bool isShown;
    private bool restartRequested;
    private float previousTimeScale;

    private void Awake()
    {
        message.enabled = false;
    }

    public void Show()
    {
        if (isShown)
        {
            return;
        }

        isShown = true;
        message.enabled = true;
        playerMovement.enabled = false;
        playerShooting.enabled = false;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (!isShown || restartRequested || keyboard == null || !keyboard.rKey.wasPressedThisFrame)
        {
            return;
        }

        // 씬을 다시 열어 목숨, 현재 점수, 적과 총알을 처음 상태로 되돌린다.
        restartRequested = true;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private void OnDestroy()
    {
        if (isShown)
        {
            Time.timeScale = previousTimeScale;
        }
    }
}
