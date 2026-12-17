using UnityEngine;
using UnityEngine.UI;

public class GameScore : MonoBehaviour
{
    private const string HighScoreKey = "AIShooting.HighScore";

    [SerializeField] private Text scoreText;
    [SerializeField, Min(1)] private int pointsPerEnemy = 1;

    private int currentScore;
    private int highScore;
    private Font displayFont;

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (scoreText != null)
        {
            // 시스템에 설치된 한글 글꼴을 사용해 점수 문구를 표시한다.
            string[] fontNames = { "Malgun Gothic", "Noto Sans KR", "Apple SD Gothic Neo", "Noto Sans CJK KR" };
            displayFont = Font.CreateDynamicFontFromOSFont(fontNames, scoreText.fontSize);
            if (displayFont != null && displayFont.HasCharacter('현'))
            {
                scoreText.font = displayFont;
            }

            // 기존 점수 영역의 높이보다 두 줄이 길어도 잘리지 않도록 한다.
            scoreText.verticalOverflow = VerticalWrapMode.Overflow;
        }

        UpdateScoreText();
    }

    public void AddEnemyPoints()
    {
        currentScore += pointsPerEnemy;
        if (currentScore > highScore)
        {
            // 최고 점수를 갱신한 순간에 저장해 다음 실행에서도 불러올 수 있게 한다.
            highScore = currentScore;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"현재 점수 : {currentScore}\n최고 점수 : {highScore}";
        }
    }

    private void OnDestroy()
    {
        Destroy(displayFont);
    }
}
