using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int lifes = 3;
    [SerializeField, Min(0.1f)] private float invulnerabilityDuration = 2f;
    [SerializeField, Min(0.05f)] private float blinkInterval = 0.25f;
    [SerializeField] private Text lifeText;
    [SerializeField] private GameOver gameOver;

    private Renderer[] playerRenderers;
    private float invulnerableUntil;

    private void Awake()
    {
        // 처음부터 보이는 Player 장식과 모델만 깜빡임 대상으로 삼는다.
        playerRenderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(),
            renderer => renderer.enabled && !renderer.forceRenderingOff);
        UpdateLifeText();
    }

    public void TakeHit()
    {
        if (lifes <= 0 || Time.time < invulnerableUntil)
        {
            return;
        }

        lifes--;
        UpdateLifeText();

        if (lifes == 0)
        {
            SetModelVisible(true);
            gameOver.Show();
            return;
        }

        invulnerableUntil = Time.time + invulnerabilityDuration;
        SetModelVisible(false);
    }

    private void Update()
    {
        if (invulnerableUntil == 0f)
        {
            return;
        }

        float remainingTime = invulnerableUntil - Time.time;
        if (remainingTime <= 0f)
        {
            invulnerableUntil = 0f;
            SetModelVisible(true);
            return;
        }

        // 충돌 범위는 유지하고, 몸체만 번갈아 표시한다.
        float elapsedTime = invulnerabilityDuration - remainingTime;
        int blinkStep = Mathf.FloorToInt(elapsedTime / blinkInterval);
        SetModelVisible(blinkStep % 2 != 0);
    }

    private void SetModelVisible(bool visible)
    {
        foreach (Renderer playerRenderer in playerRenderers)
        {
            playerRenderer.forceRenderingOff = !visible;
        }
    }

    private void UpdateLifeText()
    {
        lifeText.text = $"LIFE : {lifes}";
    }
}
