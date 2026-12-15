using UnityEngine;
using TMPro;

public class VictoryScore : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        scoreText.text = "Estrelas coletadas: " + GameManager.score;
    }
}
