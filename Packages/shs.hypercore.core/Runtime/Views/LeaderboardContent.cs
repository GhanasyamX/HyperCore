using TMPro;
using UnityEngine;

public class LeaderboardContent : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI positionText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;

    public void SetContent(int position, string playerName, long score)
    {
        if (positionText != null)
        {
            positionText.text = position.ToString();
        }

        if (nameText != null)
        {
            nameText.text = playerName;
        }

        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }
}